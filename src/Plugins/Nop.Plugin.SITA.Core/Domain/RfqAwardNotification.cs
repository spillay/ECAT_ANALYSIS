using System;
using System.ComponentModel.DataAnnotations.Schema;
using Nop.Core;
using Nop.Core.Domain.Common;

namespace Nop.Plugin.SITA.Core.Domain
{
    public class RfqAwardNotification : BaseEntity, ISoftDeletedEntity
    {
        public int EntityId { get; set; }
        public string RfqNumber { get; set; }
        public string NotificationType { get; set; }
        public DateTime InvitationDateSent { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CreatedOnDateTime { get; set; }

        public bool Deleted { get; set; }
    }
}