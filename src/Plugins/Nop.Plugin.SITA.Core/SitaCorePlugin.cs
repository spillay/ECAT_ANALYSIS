using Nop.Core;
using Nop.Core.Domain.ScheduleTasks;
using Nop.Services.Plugins;
using Nop.Services.ScheduleTasks;
using Nop.Data;
using FluentMigrator.Runner;
using Nop.Data.Migrations;

namespace Nop.Plugin.SITA.Core
{
    /// <summary>
    /// SITA Core plugin
    /// </summary>
    public class SitaCorePlugin : BasePlugin
    {
        #region Fields

        private readonly IWebHelper _webHelper;
        private readonly INopDataProvider _dataProvider;
        private readonly IScheduleTaskService _scheduleTaskService;
        private readonly IMigrationManager _migrationManager;

        #endregion

        #region Ctor

        public SitaCorePlugin(IWebHelper webHelper, INopDataProvider dataProvider, IScheduleTaskService scheduleTaskService, IMigrationManager migrationManager)
        {
            _webHelper = webHelper;
            _dataProvider = dataProvider;
            _scheduleTaskService = scheduleTaskService;
            _migrationManager = migrationManager;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Install the plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task InstallAsync()
        {


            // Register scheduled task for RFQ publishing
            if (await _scheduleTaskService.GetTaskByTypeAsync("Nop.Plugin.SITA.Core.Services.PublishRFQTask, Nop.Plugin.SITA.Core") == null)
            {
                await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
                {
                    Name = "Publish RFQ Task",
                    Seconds = 60, // Run every 60 seconds to check for RFQs ready for publication
                    Type = "Nop.Plugin.SITA.Core.Services.PublishRFQTask, Nop.Plugin.SITA.Core",
                    Enabled = true,
                    LastEnabledUtc = DateTime.UtcNow,
                    StopOnError = false
                });
            }

            // Register scheduled task for RFQ closing
            if (await _scheduleTaskService.GetTaskByTypeAsync("Nop.Plugin.SITA.Core.Services.CloseRFQTask, Nop.Plugin.SITA.Core") == null)
            {
                await _scheduleTaskService.InsertTaskAsync(new ScheduleTask
                {
                    Name = "Close RFQ Task",
                    Seconds = 300, // Run every 5 minutes to check for RFQs ready for closing
                    Type = "Nop.Plugin.SITA.Core.Services.CloseRFQTask, Nop.Plugin.SITA.Core",
                    Enabled = true,
                    LastEnabledUtc = DateTime.UtcNow,
                    StopOnError = false
                });
            }

            await base.InstallAsync();
        }

        /// <summary>
        /// Uninstall the plugin
        /// </summary>
        /// <returns>A task that represents the asynchronous operation</returns>
        public override async Task UninstallAsync()
        {
            // Remove scheduled tasks
            var publishTask = await _scheduleTaskService.GetTaskByTypeAsync("Nop.Plugin.SITA.Core.Services.PublishRFQTask, Nop.Plugin.SITA.Core");
            if (publishTask != null)
            {
                await _scheduleTaskService.DeleteTaskAsync(publishTask);
            }

            var closeTask = await _scheduleTaskService.GetTaskByTypeAsync("Nop.Plugin.SITA.Core.Services.CloseRFQTask, Nop.Plugin.SITA.Core");
            if (closeTask != null)
            {
                await _scheduleTaskService.DeleteTaskAsync(closeTask);
            }

            // Run down migrations to clean up database tables
            try
            {
                // Run down migrations for all applied migrations in this plugin's assembly
                _migrationManager.ApplyDownMigrations(typeof(SitaCorePlugin).Assembly);
            }
            catch (Exception ex)
            {
                // Log the error but continue with uninstallation
                System.Diagnostics.Debug.WriteLine($"Error running down migrations during plugin uninstallation: {ex.Message}");
                // You might want to add proper logging here instead of Debug.WriteLine
            }

            await base.UninstallAsync();
        }

        /// <summary>
        /// Gets a configuration page URL
        /// </summary>
        public override string GetConfigurationPageUrl()
        {
            return null;
        }

        #endregion
    }
}
