using Acds.RevPayClient.WebCore.Infrastructures;

namespace Acds.RevPayClient.WebCore.SignalR;

public class SignalReportingService : BackgroundService
{
    private readonly NetworkSignalReporter _reporter;
    public SignalReportingService( NetworkSignalReporter reporter)
    {
        _reporter = reporter;
       // _httpContextAccessor = httpContextAccessor;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            await _reporter.StartReportingAsync();
        }
    }
}
