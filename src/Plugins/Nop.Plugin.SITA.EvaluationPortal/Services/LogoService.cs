using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public class LogoService : ILogoService
    {
        #region Fields

        private readonly IWebHostEnvironment _webHostEnvironment;

        #endregion

        #region Ctor

        public LogoService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        #endregion

        #region Methods

        public async Task<byte[]> GetStoreLogoAsync(int storeId = 0)
        {
            return await GetSitaLogoFromRelativePathAsync();
        }

        public Task<byte[]> GetLogoFromFilePathAsync(string filePath)
        {
            return Task.FromResult<byte[]>(null);
        }

        public Task<byte[]> GetLogoFromDatabaseAsync()
        {
            return Task.FromResult<byte[]>(null);
        }

        public Task<bool> SaveLogoToDatabaseAsync(byte[] logoData)
        {
            return Task.FromResult(false);
        }

        private async Task<byte[]> GetSitaLogoFromRelativePathAsync()
        {
            try
            {
                // Try multiple possible locations - ordered by likelihood
                var possiblePaths = new[]
                {
                    // 1. Relative to plugin content directory (most likely in development)
                    Path.Combine("Plugins", "Nop.Plugin.SITA.EvaluationPortal", "Content", "SITANewLogo.png"),
                    
                    // 2. Relative to wwwroot (common in production)
                    Path.Combine("wwwroot", "Plugins", "Nop.Plugin.SITA.EvaluationPortal", "Content", "SITANewLogo.png"),

                    // 3. Directly in wwwroot/images
                    Path.Combine("wwwroot", "images", "SITANewLogo.png"),
                    
                    // 4. In the theme content folder
                    Path.Combine("Themes", "DefaultClean", "Content", "images", "SITANewLogo.png"),

                    // 5. Directly in content root
                    Path.Combine("Content", "SITANewLogo.png"),
                    
                };

                foreach (var relativePath in possiblePaths)
                {
                    var fullPath = GetFullPath(relativePath);
                    if (File.Exists(fullPath))
                    {
                        return await File.ReadAllBytesAsync(fullPath);
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string GetFullPath(string relativePath)
        {
            // Try ContentRootPath first (where your application runs from)
            var contentRootPath = Path.Combine(_webHostEnvironment.ContentRootPath, relativePath);
            if (File.Exists(contentRootPath))
                return contentRootPath;

            // Try WebRootPath (wwwroot directory)
            var webRootPath = Path.Combine(_webHostEnvironment.WebRootPath, relativePath);
            if (File.Exists(webRootPath))
                return webRootPath;

            // If it's already an absolute path, return as-is
            if (Path.IsPathRooted(relativePath) && File.Exists(relativePath))
                return relativePath;

            // Return the combined path even if it doesn't exist (for the check above)
            return contentRootPath;
        }

        #endregion
    }
}