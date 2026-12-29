namespace HRPortal.API.DTOs
{
    public class CreateTaskManagerDepartmentConfigDto
    {
        public string ModuleCode { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public int DepartmentId { get; set; }
        public int TotalApprovalLevels { get; set; }
    }

    public class CreateTaskManagerDepartmentLevelsDto
    {
        public int DepartmentConfigId { get; set; }

        public List<TaskManagerDepartmentLevelDto> Levels { get; set; } = new();
    }

    public class TaskManagerDepartmentLevelDto
    {
        public int ApprovalLevel { get; set; }
        public int ApproverDepartmentId { get; set; }
    }
}