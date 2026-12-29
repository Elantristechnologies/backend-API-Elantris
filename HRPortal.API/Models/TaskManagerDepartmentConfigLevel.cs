using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRPortal.API.Models
{
    [Table("TaskManager_Department_Config_Levels")]
    public class TaskManagerDepartmentConfigLevel
    {
        [Key]
        public int Id { get; set; }

        public int DepartmentConfigId { get; set; }

        public int ApprovalLevel { get; set; }

        public int ApproverDepartmentId { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}