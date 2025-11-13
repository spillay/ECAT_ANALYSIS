using System.Threading.Tasks;

namespace Nop.Plugin.SITA.EvaluationPortal.Services
{
    public interface ILogoService
    {
        Task<byte[]> GetStoreLogoAsync(int storeId = 0);
        Task<byte[]> GetLogoFromFilePathAsync(string filePath);
        Task<byte[]> GetLogoFromDatabaseAsync();
        Task<bool> SaveLogoToDatabaseAsync(byte[] logoData);
    }
}