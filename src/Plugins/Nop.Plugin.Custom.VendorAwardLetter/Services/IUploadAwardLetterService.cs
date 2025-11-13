using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Nop.Plugin.Custom.VendorAwardLetter.Models;

namespace Nop.Plugin.Custom.VendorAwardLetter.Services
{
    public interface IUploadAwardLetterService
    {
        Task<VendorAwardLetterRecord> SaveAwardLetterAsync(IFormFile file, string maaaNumber, string company, string email);
       Task<List<VendorAwardLetterRecord>> GetVendorAwardLettersAsync(string maaaNumber);
        Task<VendorAwardLetterRecord> GetAwardLetterByIdAsync(int id);
    }
}
