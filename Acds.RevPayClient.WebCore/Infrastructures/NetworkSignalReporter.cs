using Acds.Core.Applications.Services;
using Acds.Core.NetworkUtil;
using Acds.RevPayClient.WebCore.SignalR;
using Azure.Core;

namespace Acds.RevPayClient.WebCore.Infrastructures
{
    public class NetworkSignalReporter
    {
        private readonly IServiceProvider _provider;
        private readonly IConnectivityChecker _checker;
        private readonly HttpClient _httpClient; 
      //  private readonly IApplicationServices _appServices;

        public NetworkSignalReporter(IServiceProvider provider,  IConnectivityChecker checker, HttpClient httpClient)
        {
            _provider = provider;
            _checker = checker;
            _httpClient = httpClient;
           // _appServices = appServices;
        }
        public async Task StartReportingAsync()
        {
            using var scope = _provider.CreateScope();
           var  _appServices = scope.ServiceProvider.GetRequiredService<IApplicationServices>();
            while (true)
            {
                 var report = new SignalReport
                {
                    LocalIp = _checker.GetLocalIp(),
                    Signal = _checker.GetSignalStrength(),
                    InternetAvailable = await _checker.IsInternetAvailableAsync(),
                    Timestamp = DateTime.UtcNow
                };

                try
                {
                    var baseUrl = _appServices.GetDefaultApplication().BaseUrl ;
                    var response = await _httpClient.PostAsJsonAsync(baseUrl + "api/network/report", report);
                    response.EnsureSuccessStatusCode();
                    Console.WriteLine("Report sent: " + report.Signal.Strength);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Failed to send report: " + ex.Message);
                }

                await Task.Delay(TimeSpan.FromSeconds(15)); // 15s interval
            }
        }
        public async Task ReportSignalAsync()
        {
            var result = new
            {
                LocalIp = _checker.GetLocalIp(),
                Signal = _checker.GetSignalStrength(),
                InternetAvailable = await _checker.IsInternetAvailableAsync(),
                Timestamp = DateTime.UtcNow
            };

            await _httpClient.PostAsJsonAsync("/api/network/report", result);
        }
    }
}
