using System.Collections.Generic;
using System.Threading.Tasks;
using Autofac;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.UpdateVendorAwardLetter.Models;
using Nop.Plugin.Custom.VendorAwardLetter.Models;

namespace Nop.Plugin.Custom.UpdateVendorAwardLetter.Services
{
    public interface IUpdateVendorAwardLetterService
    {
        Task<List<VendorAwardLetterRecord>> GetAwardLetterListAsync(); 
        Task<VendorAwardLetterRecord> GetAwardLetterByIdAsync(int id);
        Task<bool> ApproveAwardLetterAsync(int id);
        Task<bool> RejectAwardLetterAsync(int id, string rejectionReason);
        Task<string> GetVendorEmailByAwardLetterIdAsync(int awardLetterId);
    }

   
}
