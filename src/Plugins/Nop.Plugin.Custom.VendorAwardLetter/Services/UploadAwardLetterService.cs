using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Nop.Data;
using Nop.Plugin.Custom.VendorAwardLetter.Models;

namespace Nop.Plugin.Custom.VendorAwardLetter.Services
{
    public class UploadAwardLetterService : IUploadAwardLetterService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IRepository<VendorAwardLetterRecord> _repository;

        public UploadAwardLetterService(IWebHostEnvironment webHostEnvironment, IRepository<VendorAwardLetterRecord> repository)
        {
            _webHostEnvironment = webHostEnvironment;
            _repository = repository;
        }

        public async Task<VendorAwardLetterRecord> SaveAwardLetterAsync(IFormFile file, string maaaNumber, string company, string email)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Invalid file.");

            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "award_letters");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var record = new VendorAwardLetterRecord
            {
                FileName = file.FileName,
                FilePath = filePath,
                ContentType = file.ContentType,
                UploadedOn = DateTime.UtcNow,
                MaaaNumber = maaaNumber,  
                Company = company,
                Email = email
            };

            await _repository.InsertAsync(record);
            return record;
        }


        public async Task<List<VendorAwardLetterRecord>> GetVendorAwardLettersAsync(string maaaNumber)
        {
            return (await _repository.GetAllAsync(query => query.Where(x => x.MaaaNumber == maaaNumber))).ToList();
        }



        public async Task<VendorAwardLetterRecord> GetAwardLetterByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }
    }
}
