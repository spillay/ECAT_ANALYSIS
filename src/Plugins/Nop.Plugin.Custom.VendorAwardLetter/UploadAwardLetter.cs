using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac;
using Nop.Plugin.Custom.VendorAwardLetter.Components;
using Nop.Services.Cms;
using Nop.Services.Plugins;
using Nop.Data.Migrations;
using Nop.Services.Localization;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.VendorAwardLetter.Services;

namespace Nop.Plugin.Custom.VendorAwardLetter
{
    public class UploadAwardLetter : BasePlugin //, IWidgetPlugin
    {
        private readonly IMigrationManager _migrationManager;

        public UploadAwardLetter(IMigrationManager migrationManager)
        {
            _migrationManager = migrationManager;
        }

        public bool HideInWidgetList => false;

        public Type GetWidgetViewComponent(string widgetZone)
        {
            return typeof(UploadAwardLetterViewComponent);
        }

        /*public Task<IList<string>> GetWidgetZonesAsync()
        {
            return Task.FromResult<IList<string>>(new List<string> { "vendordetails_bottom" });
        }*/

        public override async Task InstallAsync()
        {
            _migrationManager.ApplyUpMigrations(this.GetType().Assembly);
            await base.InstallAsync();
        }

        public override async Task UninstallAsync()
        {
            _migrationManager.ApplyDownMigrations(this.GetType().Assembly);
            await base.UninstallAsync();
        }

        /// <summary>
        /// Register dependencies (Autofac)
        /// </summary>
        public void Configure(ContainerBuilder builder, ITypeFinder typeFinder)
        {
            builder.RegisterType<UploadAwardLetterService>()
                   .As<IUploadAwardLetterService>()
                   .InstancePerLifetimeScope();

            
        }
    }
}
