using System;
using Nop.Core;
using Nop.Core.Domain.Common;

namespace Nop.Plugin.SITA.Core.Domain
{
    public class AwardManagement : BaseEntity, ISoftDeletedEntity
    {
        public int EntityId { get; set; }
        public string RfqNumber { get; set; } 
        public int AwardCount { get; set; }  
        public DateTime AwardDate { get; set; }
        public DateTime CreatedOnUtc { get; set; }
        public bool Deleted { get; set; }
    }
}