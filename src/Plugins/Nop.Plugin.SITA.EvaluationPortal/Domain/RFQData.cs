using System;

namespace Nop.Plugin.SITA.EvaluationPortal.Domain
{
    public class RFQData
    {
        public int Id { get; set; }
        public string RfqNumber { get; set; }
        public string Title { get; set; }
        public DateTime CreatedOnUtc { get; set; }
    }

    public class SupplierNotification
    {
        public int Id { get; set; }
        public int RFQId { get; set; }
        public int SupplierId { get; set; }
        public string NotificationType { get; set; }
        public DateTime CreatedOnUtc { get; set; }
    }

    public class SupplierData
    {
        public int Id { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Company { get; set; }
    }
}