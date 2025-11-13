using Nop.Core;
using Nop.Core.Domain.Orders;
using Nop.Data;
using Nop.Plugin.SITA.Core.Domain;
using Nop.Plugin.SITA.Core.Helpers;
using Nop.Services.Customers;
using Nop.Services.Directory;
using System.Linq;

namespace Nop.Plugin.SITA.Core.Services
{
    /// <summary>
    /// RFQ service implementation
    /// </summary>
    public partial class RfqService : IRfqService
    {
        #region Fields

        private readonly IRepository<SitaRFQ> _rfqRepository;
        private readonly ICustomerService _customerService;
        private readonly IStateProvinceService _stateProvinceService;

        #endregion

        #region Ctor

        public RfqService(IRepository<SitaRFQ> rfqRepository, ICustomerService customerService, IStateProvinceService stateProvinceService)
        {
            _rfqRepository = rfqRepository;
            _customerService = customerService;
            _stateProvinceService = stateProvinceService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets an RFQ by identifier
        /// </summary>
        /// <param name="rfqId">RFQ identifier</param>
        /// <returns>RFQ entity</returns>
        public virtual async Task<SitaRFQ> GetRfqByIdAsync(int rfqId)
        {
            return await _rfqRepository.GetByIdAsync(rfqId);
        }

        /// <summary>
        /// Gets an RFQ by RFQ number
        /// </summary>
        /// <param name="rfqNumber">RFQ number</param>
        /// <returns>RFQ entity</returns>
        public virtual async Task<SitaRFQ> GetRfqByNumberAsync(string rfqNumber)
        {
            if (string.IsNullOrWhiteSpace(rfqNumber))
                return null;

            var query = _rfqRepository.Table.Where(r => r.RfqNumber == rfqNumber);
            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets an RFQ by order identifier
        /// </summary>
        /// <param name="orderId">Order identifier</param>
        /// <returns>RFQ entity</returns>
        public virtual async Task<SitaRFQ> GetRfqByOrderIdAsync(int orderId)
        {
            var query = _rfqRepository.Table.Where(r => r.OrderId == orderId);
            return await query.FirstOrDefaultAsync();
        }

        /// <summary>
        /// Gets all RFQs
        /// </summary>
        /// <param name="status">RFQ status filter; null to load all records</param>
        /// <param name="pageIndex">Page index</param>
        /// <param name="pageSize">Page size</param>
        /// <returns>Paged list of RFQ entities</returns>
        public virtual async Task<IPagedList<SitaRFQ>> GetAllRfqsAsync(RfqStatus? status = null, int pageIndex = 0, int pageSize = int.MaxValue)
        {
            var query = _rfqRepository.Table;

            if (status.HasValue)
                query = query.Where(r => r.Status == status.Value);

            query = query.OrderByDescending(r => r.CreatedOnUtc);

            return await query.ToPagedListAsync(pageIndex, pageSize);
        }

        /// <summary>
        /// Inserts an RFQ
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        public virtual async Task InsertRfqAsync(SitaRFQ rfq)
        {
            await _rfqRepository.InsertAsync(rfq);
        }

        /// <summary>
        /// Updates an RFQ
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        public virtual async Task UpdateRfqAsync(SitaRFQ rfq)
        {
            await _rfqRepository.UpdateAsync(rfq);
        }

        /// <summary>
        /// Deletes an RFQ
        /// </summary>
        /// <param name="rfq">RFQ entity</param>
        public virtual async Task DeleteRfqAsync(SitaRFQ rfq)
        {
            await _rfqRepository.DeleteAsync(rfq);
        }


        /// <summary>
        /// Creates an RFQ from an order
        /// </summary>
        /// <param name="order">Order entity</param>
        /// <returns>RFQ entity</returns>
        public virtual async Task<SitaRFQ> CreateRfqFromOrderAsync(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            // Check if an RFQ already exists for this order
            var existingRfq = await GetRfqByOrderIdAsync(order.Id);
            if (existingRfq != null)
            {
                Console.WriteLine($"SITA Core: RFQ already exists for Order ID: {order.Id} (RFQ ID: {existingRfq.Id})");
                return existingRfq;
            }

            var customer = await _customerService.GetCustomerByIdAsync(order.CustomerId);

            var department = customer.Company;

            // Extract data from checkout attributes
            //var description = RFQUtils.GetFromCheckoutAttributes(order, "RFQ description");
            //var scoringModelString = RFQUtils.GetFromCheckoutAttributes(order, "Scoring Model");
            //var briefingSessionString = RFQUtils.GetFromCheckoutAttributes(order, "Briefing Session");
            //var briefingSessionDateString = RFQUtils.GetFromCheckoutAttributes(order, "Briefing Session Date");
            //var publicationDateString = RFQUtils.GetFromCheckoutAttributes(order, "Publication Date");
            //var clarificationDateString = RFQUtils.GetFromCheckoutAttributes(order, "Final date for clarification");
            //var validityPeriodString = RFQUtils.GetFromCheckoutAttributes(order, "RFQ validity period (in days)");
            //var closingDateString = RFQUtils.GetFromCheckoutAttributes(order, "Closing Date");
            //var approvedBudgetString = RFQUtils.GetFromCheckoutAttributes(order, "Approved Budget");
            //var province = RFQUtils.GetFromCheckoutAttributes(order, "Supplier Region");
            //Console.WriteLine($"SITA Core: Finding province by name: {province}");

            var description = RFQUtils.GetFromCheckoutAttributes(order, "RFQ description");
            var scoringModelString = RFQUtils.GetFromCheckoutAttributes(order, "Scoring Model");
            var briefingSessionString = RFQUtils.GetFromCheckoutAttributes(order, "Briefing Session");
            var briefingSessionDateString = RFQUtils.GetFromCheckoutAttributes(order, "Briefing Session Date");
            var briefingSessionTimeString = RFQUtils.GetFromCheckoutAttributes(order, "Briefing Session Time");
            var publicationDateString = RFQUtils.GetFromCheckoutAttributes(order, "Publication Date");
            var publicationTimeString = RFQUtils.GetFromCheckoutAttributes(order, "Publication Time");
            var clarificationDateString = RFQUtils.GetFromCheckoutAttributes(order, "Final date for clarification");
            var clarificationTimeString = RFQUtils.GetFromCheckoutAttributes(order, "Final time for clarification");
            var validityPeriodString = RFQUtils.GetFromCheckoutAttributes(order, "RFQ validity period (in days)");
            var closingDateString = RFQUtils.GetFromCheckoutAttributes(order, "Closing Date");
            var closingTimeString = RFQUtils.GetFromCheckoutAttributes(order, "Closing Time");
            var approvedBudgetString = RFQUtils.GetFromCheckoutAttributes(order, "Approved Budget");
            var province = RFQUtils.GetFromCheckoutAttributes(order, "Supplier Province");
            Console.WriteLine($"SITA Core: Finding province by name: {province}");

            int provinceId = 0;
            try
            {
                // Get all state/provinces and find the one matching the name
                var stateProvinces = await _stateProvinceService.GetStateProvincesAsync(showHidden: false);
                var provinceEntity = stateProvinces.FirstOrDefault(p => p.Name.Equals(province, StringComparison.OrdinalIgnoreCase));

                if (provinceEntity != null)
                {
                    Console.WriteLine($"SITA Core: Province found: {provinceEntity.Name} (ID: {provinceEntity.Id})");
                    provinceId = provinceEntity.Id;
                }
                else
                {
                    Console.WriteLine($"SITA Core: Province '{province}' not found in StateProvince table");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SITA Core: Error retrieving state/provinces: {ex.Message}");
                provinceId = 0;
            }
            // Parse dates
            //var publicationDate = RFQUtils.ParseCheckoutAttributeDate(publicationDateString);
            //var briefingSessionDate = RFQUtils.ParseCheckoutAttributeDate(briefingSessionDateString);
            //var clarificationDate = RFQUtils.ParseCheckoutAttributeDate(clarificationDateString);
            //var closingDate = RFQUtils.ParseCheckoutAttributeDate(closingDateString);
            //var approvedBudget = RFQUtils.ParseCheckoutAttributeDecimal(approvedBudgetString, 0);

            // Parse other values
            var isBriefingSessionNeeded = RFQUtils.ParseCheckoutAttributeBoolean(briefingSessionString);
            var validityPeriod = RFQUtils.ParseCheckoutAttributeInt(validityPeriodString, 30);

            // Parse scoring model
            var scoringModel = ScoringModel.Model8020; // Default
            var scoringModelBudgetThreshold = 50000000; // 50 million todo: move this to settings

            var publicationDate = RFQUtils.ParseCheckoutAttributeDate(publicationDateString);
            var publicationTime = RFQUtils.ParseCheckoutAttributeTime(publicationTimeString);
            var publicationDateTime = RFQUtils.CombineDateAndTime(publicationDate, publicationTime);

            var briefingSessionDate = RFQUtils.ParseCheckoutAttributeDate(briefingSessionDateString);
            var briefingSessionTime = RFQUtils.ParseCheckoutAttributeTime(briefingSessionTimeString);
            var briefingSessionDateTime = RFQUtils.CombineDateAndTime(briefingSessionDate, briefingSessionTime);

            var clarificationDate = RFQUtils.ParseCheckoutAttributeDate(clarificationDateString);
            var clarificationTime = RFQUtils.ParseCheckoutAttributeTime(clarificationTimeString);
            var clarificationDateTime = RFQUtils.CombineDateAndTime(clarificationDate, clarificationTime);

            var closingDate = RFQUtils.ParseCheckoutAttributeDate(closingDateString);
            var closingTime = RFQUtils.ParseCheckoutAttributeTime(closingTimeString);
            var closingDateTime = RFQUtils.CombineDateAndTime(closingDate, closingTime);

            var approvedBudget = RFQUtils.ParseCheckoutAttributeDecimal(approvedBudgetString, 0);


            if (approvedBudget >= scoringModelBudgetThreshold)
            {
                scoringModel = ScoringModel.Model9010;
            }

            // Create the RFQ with data from checkout attributes
            var rfq = new SitaRFQ
            {
                Id = order.Id,
                RfqNumber = $"RFQ-{order.CustomOrderNumber ?? order.Id.ToString()}",
                Title = !string.IsNullOrWhiteSpace(description) ? description : $"RFQ for Order #{order.CustomOrderNumber ?? order.Id.ToString()}",
                Description = !string.IsNullOrWhiteSpace(description) ? description : $"Request for Quote generated from Order ID: {order.Id}",
                Department = !string.IsNullOrWhiteSpace(department) ? department : "N/A",
                Status = RfqStatus.Prepared, // Explicitly set to Prepared (20)
                CreatedOnUtc = order.CreatedOnUtc,
                //PublicationDateUtc = publicationDate ?? DateTime.UtcNow, // Use parsed date or current UTC time
                //ClosingDateUtc = closingDate, // Final date for clarification becomes closing date
                PublicationDateUtc = publicationDateTime ?? DateTime.UtcNow, // Use combined date and time or current UTC time
                ClosingDateUtc = closingDateTime, // Use combined closing date and time
                //IsBriefingSessionNeeded = isBriefingSessionNeeded,
                //BriefingDateUtc = briefingSessionDateTime, // Use combined briefing date and time
                ScoringModel = scoringModel,
                ValidityPeriod = validityPeriod,
                CreatedBy = order.CustomerId,
                OrderId = order.Id,
                IsActive = true,
                ApprovedBudget = approvedBudget,
                ProvinceId = provinceId
            };

            Console.WriteLine($"SITA Core: RFQ to be created: {rfq.Status} | {rfq.RfqNumber} | {rfq.Title}");
            Console.WriteLine($"SITA Core: Department: {rfq.Department}, Publication Date: {rfq.PublicationDateUtc}, Validity: {rfq.ValidityPeriod} days");
            Console.WriteLine($"SITA Core: Publication Time: {publicationTimeString}, Closing Time: {closingTimeString}");
            Console.WriteLine($"SITA Core: Combined Publication DateTime: {publicationDateTime}, Combined Closing DateTime: {closingDateTime}");

            await InsertRfqAsync(rfq);
            Console.WriteLine($"SITA Core: New RFQ created for Order ID: {order.Id} (RFQ ID: {rfq.Id})");
            return rfq;
        }

        #endregion
    }


}
