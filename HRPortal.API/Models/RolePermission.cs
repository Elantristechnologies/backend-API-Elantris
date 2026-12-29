using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("role_permissions")]
public class RolePermission
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("role_id")]
    public int RoleId { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("portal_id")]
    public string PortalId { get; set; } = string.Empty;

    [Column("module_id")]
    public string ModuleId { get; set; } = string.Empty;

    [Column("permission_name")]
    public string PermissionName { get; set; } = string.Empty;
}