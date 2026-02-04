

using Acds.RevPayClient.Domain.BusinessObjects.Sweeps;
using Acds.RevPayClient.Services.Accounts;
using Acds.RevPayClient.Services.BillManagement;
using Acds.RevPayClient.Services.Branches;
using Acds.RevPayClient.Services.CbaTransactions;
using Acds.RevPayClient.Services.EbsRcm;
using Acds.RevPayClient.Services.Reports;
using Acds.RevPayClient.Services.Sweeps;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Acds.RevPayClient.Services
{
    /// <summary>
    /// Encapsulates services provided by Data Access Layer
    /// </summary>
    public static class ServiceCollectionExtensions
    {

        public static IServiceCollection ConfigureRevPayClientServices ( this IServiceCollection services, IConfiguration config )
        {
            //IQoreClient

            services.AddScoped<IBillMgmtService, BillMgmtService>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IBranchService, BranchService>();
            services.AddScoped<IReportMgmtService, ReportMgmtService>();
            services.AddScoped<IEbsRcmIntServices, EbsRcmIntServices>();
            services.AddScoped<IAccountService, AccountService>();

            //
            //SweepSettings
            //
            var sSettings = new SweepSettings();

            config.GetSection("SweepSettings").Bind(sSettings);
            services.Configure<SweepSettings>(x => x = sSettings);
            services.AddSingleton<SweepSettings>(sSettings);
            services.AddScoped<ISweepService, SweepService>();

            return services;
        }

    }
}