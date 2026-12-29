using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("system_roles")]
public class SystemRole
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("portal_id")]
    public string PortalId { get; set; } = string.Empty;

    [Column("portal_name")]
    public string PortalName { get; set; } = string.Empty;

    [Column("role_name")]
    public string RoleName { get; set; } = string.Empty;

    [Column("is_active")]
    public bool IsActive { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime? UpdatedAt { get; set; }
}