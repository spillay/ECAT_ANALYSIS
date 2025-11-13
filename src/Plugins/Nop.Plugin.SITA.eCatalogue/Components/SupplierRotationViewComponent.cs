using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Nop.Plugin.SITA.ECatalogue.Models;
using Nop.Plugin.SITA.ECatalogue.Services;
using Nop.Web.Factories;
using Nop.Web.Framework.Components;

namespace Nop.Plugin.SITA.ECatalogue.Components
{
    public class SupplierRotationViewComponent : NopViewComponent
    {
        private readonly ISupplierRotationService _supplierRotationService;
        public SupplierRotationViewComponent(ISupplierRotationService supplierRotationService)
        {
            _supplierRotationService = supplierRotationService;
        }

        //public async Task<IViewComponentResult> InvokeAsync(Event data)
        //{
        //    if (data == null || string.IsNullOrEmpty(data.Data) || !Regex.IsMatch(data.Data, @"^\d+$"))
        //    {
        //        // Handle invalid or missing data appropriately
        //        var emptyModel = new SupplierRotationModel
        //        {
        //            ProvinceId = 0,
        //            TotalSuppliers = 0,
        //            PreviouslyAwarded = 0
        //        };
        //        return View(emptyModel);
        //    }
        //    var model = new SupplierRotationModel
        //    {
        //        ProvinceId = (int)long.Parse(data.Data)
        //    };

        //    model.ProvinceName = await _supplierRotation.GetProvinceNameByIdAsync(model.ProvinceId);
        //    var eligibleSuppliers = await _supplierRotation.GetEligibleSuppliersByProvinceAsync(model.ProvinceId);
        //    model.TotalSuppliers = eligibleSuppliers.Count;

        //    var previouslyAwardedCount = await _supplierRotation.GetPreviouslyAwardedSuppliersCountAsync(model.ProvinceId);
        //    model.PreviouslyAwarded = previouslyAwardedCount;

        //    return View(model);
        //}
        public async Task<IViewComponentResult> InvokeAsync(Event data)
        {
            var model = new SupplierRotationModel
            {
                ProvinceId = 0,
                AvailableProvinces = await GetAvailableProvincesAsync()
            };

            if (data != null && data.Data != "")
            {
                int provinceId = int.Parse(data.Data);
                var stats = await _supplierRotationService.GetSupplierRotationStatsAsync(provinceId);
                model.TotalSuppliers = stats.TotalSuppliers;
                model.EligibleSuppliers = stats.EligibleSuppliers;
                model.PreviouslyAwarded = stats.PreviouslyAwarded;


                var eligibleSuppliers = await _supplierRotationService.GetEligibleSuppliersForRotationAsync(provinceId);
                model.EligibleSupplierList = eligibleSuppliers.Select(s => new SupplierSummary
                {
                    CustomerId = s.Customer.Id,
                    VendorId = s.VendorId,
                    MaaaNumber = s.MaaaNumber,
                    LegalName = s.LegalName,
                    Province = s.Province,
                    AwardCount = s.AwardCount,
                    IsEligible = s.IsEligible
                }).ToList();
            }

            return View(model);
        }

        private async Task<List<ProvinceModel>> GetAvailableProvincesAsync()
        {
            return new List<ProvinceModel>
            {
                new ProvinceModel { Id = 3, Name = "Gauteng" },
                new ProvinceModel { Id = 25, Name = "Western Cape" },
                new ProvinceModel { Id = 21, Name = "KwaZulu-Natal" },
                new ProvinceModel { Id = 13, Name = "Eastern Cape" },
                new ProvinceModel { Id = 22, Name = "Limpopo" },
                new ProvinceModel { Id = 14, Name = "Free State" }
            };
        }
    }
}