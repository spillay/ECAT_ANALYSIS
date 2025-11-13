using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.SITA.Core.Services.Integration.CSD;
using Nop.Plugin.SITA.EvaluationPortal.Models;
using Nop.Plugin.SITA.EvaluationPortal.Services;
using Nop.Plugin.SITA.EvaluationPortal.Services.CSD;
using Nop.Plugin.SITA.EvaluationPortal.Services.Mail;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Web.Framework.Infrastructure;

namespace Nop.Plugin.SITA.EvaluationPortal.Infrastructure
{
    public class NopStartup : INopStartup
    {
        public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Register EmailSettings from appsettings.json
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));

            // Register the bid pre-evaluation service
            services.AddScoped<IBidPreEvaluationService, BidPreEvaluationService>();

            // Register the evaluation message service
            services.AddScoped<IEvaluationMessageService, EvaluationMessageService>();

            // Register the bid evaluation service
            services.AddScoped<IBidEvaluationService, BidEvaluationService>();

            // Register the RFQ evaluation service
            services.AddScoped<IRFQEvaluationService, RFQEvaluationService>();

            // Register the evaluation report PDF service
            services.AddScoped<IEvaluationReportPdfService, EvaluationReportPdfService>();
            services.AddScoped<IScreeningReportPdfService, ScreeningReportPdfService>();
            services.AddScoped<IEvaluationReportExcelService, EvaluationReportExcelService>();
            services.AddScoped<IScreeningReportExcelService, ScreeningReportExcelService>();
            services.AddScoped<IEvaluationReportCsvService, EvaluationReportCsvService>();

            services.AddScoped<ILogoService, LogoService>();
            services.AddScoped<IRfqCancellationPdfService, RfqCancellationPdfService>();
            services.AddScoped<IRFQCancellationEmailService, RFQCancellationEmailService>();
            services.AddScoped<ICustomEmailService, CustomEmailService>();
            services.AddScoped<ICustomDataService, CustomDataService>();


            services.AddScoped<ISupplierEvaluationService, SupplierEvaluationService>();

            // Register new wizard services
            services.AddScoped<IEvaluationStepCompletionService, EvaluationStepCompletionService>();
            services.AddScoped<IEvaluationWizardService, EvaluationWizardService>();

            // Register table builder service
            services.AddScoped<ISitaTableBuilderService, SitaTableBuilderService>();

            // Register CSD integration service from SITA.Core
            services.AddHttpClient<CsdIntegrationService>();
            services.AddScoped<ICsdIntegrationService, CsdIntegrationService>();
        }

        public void Configure(IApplicationBuilder application)
        {
            // No middleware to configure
        }

        public int Order => 1;
    }
}