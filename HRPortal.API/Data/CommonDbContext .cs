using HRPortal.API.DTOs;
using HRPortal.API.Models;
using Microsoft.EntityFrameworkCore;

public class CommonDbContext : DbContext
{
    public CommonDbContext(DbContextOptions<CommonDbContext> options)
        : base(options)
    {
    }
    public DbSet<CompanyUser> CompanyUsers { get; set; }

    public DbSet<UsersMaster> UsersMaster { get; set; }

    //public DbSet<LoginResponseDto> LoginResponseDtos { get; set; }

    public DbSet<OrganizationModule> OrganizationModules { get; set; }

    public DbSet<OrganizationMaster> OrganizationMasters { get; set; }

    public DbSet<ModuleMaster> ModuleMasters { get; set; }

    public DbSet<CommonDepartment> Departments { get; set; }

    public DbSet<Branch> Branches { get; set; }


    public DbSet<CustomerMaster> CustomerMasters { get; set; }

    public DbSet<CustomerTransaction> CustomerTransactions { get; set; }

    public DbSet<BranchTransaction> BranchTransactions { get; set; }

    public DbSet<SystemRole> SystemRoles { get; set; }

    public DbSet<RolePermission> RolePermissions { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

      
    }
}
