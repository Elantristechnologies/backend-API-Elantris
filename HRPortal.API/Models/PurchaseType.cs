using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("purchase_type")]
    public class PurchaseType
    {
        [Column("id")]
        public int Id { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("created_at")]
        public DateTime? Created_At { get; set; }

        public int OrganizationId { get; set; }

        public bool IsExtraFieldEnabled { get; set; } = false;

        public string? ExtraFieldName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}