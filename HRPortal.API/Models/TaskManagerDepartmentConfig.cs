using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("TaskManager_Department_Config")]
    public class TaskManagerDepartmentConfig
    {
        [Key]
        public int Id { get; set; }

        public int OrganizationId { get; set; }

        public string ModuleCode { get; set; } = string.Empty;

        public int BranchId { get; set; }

        public int DepartmentId { get; set; }

        public int TotalApprovalLevels { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}