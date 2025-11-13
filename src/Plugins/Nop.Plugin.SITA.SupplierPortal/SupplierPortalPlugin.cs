using Nop.Data;
using Nop.Plugin.SITA.SupplierPortal.Services;
using Nop.Services.Plugins;
using System.Threading.Tasks;

namespace Nop.Plugin.SITA.SupplierPortal;

public class SupplierPortalPlugin : BasePlugin
{
    #region Fields

    private readonly SupplierPortalLocalizationService _localizationService;
    private readonly INopDataProvider _dataProvider;

    #endregion

    #region Ctor

    public SupplierPortalPlugin(
        SupplierPortalLocalizationService localizationService,
        INopDataProvider dataProvider)
    {
        _localizationService = localizationService;
        _dataProvider = dataProvider;
    }

    #endregion

    #region Methods

    public override async Task InstallAsync()
    {
        // Install localization resources
        await _localizationService.InstallResourcesAsync();

        await base.InstallAsync();
    }

    public override async Task UninstallAsync()
    {
        try
        {
            // Drop all plugin-specific tables in reverse dependency order

            // First drop tables with foreign keys
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQQuestionResponse");
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQQuestionOption");
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQQuestion");
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQQuestionnaire");

            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQSubmissionDocument");
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQSubmissionItem");

            //// Then drop main tables
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQSubmission");
            //await _dataProvider.ExecuteNonQueryAsync("DROP TABLE IF EXISTS RFQNotification");

            // Uninstall localization resources
            await _localizationService.UninstallResourcesAsync();
        }
        catch (System.Exception ex)
        {
            // Log the error but don't prevent uninstallation
            System.Console.WriteLine($"Error during SupplierPortal plugin uninstall: {ex.Message}");
        }

        await base.UninstallAsync();
    }

    #endregion
}