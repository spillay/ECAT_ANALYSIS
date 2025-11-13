using Nop.Data;
using Nop.Core.Domain;
using Nop.Core.Infrastructure;
using Nop.Plugin.Custom.UpdateVendorAwardLetter.Models;
using System.Linq;
using System.Threading.Tasks;
using Nop.Plugin.Custom.VendorAwardLetter.Models;
using Nop.Core.Domain.Vendors;
using Nop.Core;
using Nop.Services.Localization;

namespace Nop.Plugin.Custom.UpdateVendorAwardLetter.Services
{
    public class UpdateVendorAwardLetterService : IUpdateVendorAwardLetterService
    {
        private readonly IRepository<VendorAwardLetterRecord> _awardLetterRepository;
        private readonly IRepository<Vendor> _vendorRepository;

        

        public UpdateVendorAwardLetterService(
            IRepository<VendorAwardLetterRecord> awardLetterRepository,
            IRepository<Vendor> vendorRepository)
        {
            _awardLetterRepository = awardLetterRepository;
            _vendorRepository = vendorRepository;
        }

        public async Task<List<VendorAwardLetterRecord>> GetAwardLetterListAsync()
        {
            var awardLetters = await _awardLetterRepository.Table
                                              .Where(x => x.Status == 0)  // Status 0 = Pending
                                              .ToListAsync();
            return awardLetters;
        }

        public async Task<VendorAwardLetterRecord> GetAwardLetterByIdAsync(int id)
        {
            var awardLetter = await _awardLetterRepository.Table
                                                      .FirstOrDefaultAsync(x => x.Id == id);
            return awardLetter;
        }

        public async Task<string> GetVendorEmailByAwardLetterIdAsync(int awardLetterId)
        {
            
            var awardLetter = await _awardLetterRepository.Table
                                                          .Where(x => x.Id == awardLetterId)
                                                          .FirstOrDefaultAsync();

            if (awardLetter == null)
                return null; 

            var vendorEmail = awardLetter.Email;

            return vendorEmail;
        }

        public async Task<bool> ApproveAwardLetterAsync(int id)
        {
            var awardLetter = await _awardLetterRepository.Table
                                                      .FirstOrDefaultAsync(x => x.Id == id);
            if (awardLetter == null)
                return false;

            awardLetter.Status = 1;  
            await _awardLetterRepository.UpdateAsync(awardLetter);

            if (string.IsNullOrEmpty(awardLetter.Company) || string.IsNullOrEmpty(awardLetter.MaaaNumber))
            {
                return false;
            }

            var vendor = new Vendor
            {
                Name = awardLetter.Company, 
                MaaaNumber = awardLetter.MaaaNumber,  
                Email = awardLetter.Email,
                AddressId = 0, 
                Active = false, 
                Deleted = false,  
                DisplayOrder = 0, 
                PriceRangeFiltering = false,
                PriceFrom = 0, 
                PriceTo = 1000, 
                ManuallyPriceRange = false, 
                PictureId = 0,
                AllowCustomersToSelectPageSize = true
            };

            await _vendorRepository.InsertAsync(vendor);

            return true;
        }

        public async Task<bool> RejectAwardLetterAsync(int id, string rejectionReason)
        {
            var awardLetter = await _awardLetterRepository.Table
                                                      .FirstOrDefaultAsync(x => x.Id == id);
            if (awardLetter == null)
                return false;

            awardLetter.Status = 2;  // Status 2 = Rejected
            awardLetter.RejectReason = rejectionReason;

            Console.WriteLine($"Reject Reason for ID {id}: {rejectionReason}");

            await _awardLetterRepository.UpdateAsync(awardLetter);
            return true;
        }
    }
}
