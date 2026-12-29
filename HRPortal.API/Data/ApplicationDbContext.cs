
using DocumentFormat.OpenXml.Vml.Office;
using HRPortal.API.DTOs;
using HRPortal.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HRPortal.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)

            : base(options)
        {
        }

        public DbSet<OrganizationMaster> OrganizationMasters { get; set; }
        public DbSet<UsersMaster> UsersMaster { get; set; }

        public DbSet<EmployeeMaster> EmployeeMasters { get; set; }
        public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }

        public DbSet<EmployeePersonalDetails> EmployeePersonalDetails { get; set; }
        public DbSet<EmployeeEducation> EmployeeEducations { get; set; }
        public DbSet<EmployeeCompensation> EmployeeCompensations { get; set; }
        public DbSet<EmployeePreviousEmployment> EmployeePreviousEmployments { get; set; }
        public DbSet<EmployeeDocuments> EmployeeDocuments { get; set; }
       
        public DbSet<AttendanceMaster> AttendanceMasters { get; set; }
        public DbSet<Shift> Shifts { get; set; }
        public DbSet<WeekOff> WeekOffs { get; set; }
        public DbSet<PayrollHead> PayrollHeads { get; set; }


        public DbSet<Designation> Designation { get; set; }
        public DbSet<PayElement> PayElements { get; set; }
        public DbSet<Payroll> Payrolls { get; set; }
        public DbSet<EmployeePayrollSummary> EmployeePayrollSummary { get; set; }
        public DbSet<CompanyPayrollOverview> CompanyPayrollOverviews { get; set; }

        //---rajesh 
        public DbSet<PayslipDTO> PayslipDTO { get; set; }

        // ---------- for dropdown register emp--------
        public DbSet<DepartmentMaster> Department_Master { get; set; }
        public DbSet<CategoryMaster> Category_Master { get; set; }

        //----------------Department Approval Confi for task manger ------------//

        public DbSet<TaskManagerDepartmentConfig> TaskManagerDepartmentConfigs { get; set; }

        public DbSet<TaskManagerDepartmentConfigLevel> TaskManagerDepartmentConfigLevels { get; set; }

        //-----------------------------Travles -----------------------------

        //--------Approval Matrix----------------//
        public DbSet<DepartmentApprovalConfig> DepartmentApprovalConfigs { get; set; }

        public DbSet<EmployeeApprovalConfig> EmployeeApprovalConfigs { get; set; }

        public DbSet<EmployeeApprovalConfigApprover> EmployeeApprovalConfigApprovers { get; set; }

        public DbSet<VehicleMaster> VehicleMaster { get; set; }

        public DbSet<VehicleRateMaster> VehicleRateMasters { get; set; }
        public DbSet<FuelTypeMaster> FuelTypeMasters { get; set; }
        public DbSet<Vehicle> Vehicles { get; set; }
        public DbSet<Purpose> Purposes { get; set; }
        public DbSet<ClaimMaster> ClaimMasters { get; set; }

        public DbSet<ClaimApproval> ClaimApprovals { get; set; }

        public DbSet<ApprovalMatrix> ApprovalMatrix { get; set; }
        public DbSet<ClaimTravel> ClaimTravels { get; set; }
        public DbSet<ClaimFood> ClaimFoods { get; set; }
        public DbSet<FoodTypeMaster> FoodTypeMasters { get; set; }
        public DbSet<ClaimExpense> ClaimExpenses { get; set; }
        public DbSet<ClaimDocument> ClaimDocuments { get; set; }
        public DbSet<DraftClaimView> DraftClaims { get; set; }
        public DbSet<LocalPurchase> LocalPurchases { get; set; }

        //-----------NumberSeriesConfiguration-----------
        public DbSet<NumberSeriesConfiguration> NumberSeriesConfigurations { get; set; }

        //--------Module Basedd Accesss---------------

        public DbSet<OrganizationModule> OrganizationModules { get; set; }

        public DbSet<ModuleMaster> ModuleMasters { get; set; }
        //--------------------Expenses tracker ----------
        public DbSet<ExpenseMaster> ExpenseMaster { get; set; }
        public DbSet<ExpenseMasterResponse> ExpenseMasterResponse { get; set; }
        public DbSet<ReceivedAmount> ReceivedAmounts { get; set; }
        public DbSet<SpentAmount> SpentAmounts { get; set; }

        public DbSet<ExpenseRecall> ExpenseRecalls { get; set; }
        public DbSet<SpentDetails> SpentDetails { get; set; }

        public DbSet<SpentDetailsDto> SpentDetailsDto { get; set; } //same name ahdaa error

        //----------Purchasetype ---------
        public DbSet<PurchaseType> PurchaseTypes { get; set; }


        //---------CashVoucher----------


        //----access control-----
        public DbSet<CompanyexpenseAccesses> CompanyexpenseAccesses { get; set; }

        //----expense add amount popup --

        public DbSet<EmployeeMaster> EmployeeMaster { get; set; }

        public DbSet<Designation> Designations { get; set; }  // muthu

        public DbSet<RoleMaster> RoleMasters { get; set; }

        //--------Expense Report create-------

        public DbSet<ExpenseReport> ExpenseReports { get; set; }
        public DbSet<ExpenseReportDetail> ExpenseReportDetails { get; set; }
        public DbSet<ExpenseReportApproval> ExpenseReportApprovals { get; set; }

        public DbSet<ExpenseReportDetailApproval> ExpenseReportDetailApprovals { get; set; }





        public DbSet<EmployeeEmploymentInformation> EmployeeEmploymentInformations { get; set; }  // muthu
        public DbSet<LoginResponseDto> LoginResponseDtos { get; set; } //rajesh

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeAccessResultsdto>().HasNoKey();
            modelBuilder.Entity<ModuleMaster>()
    .ToTable("Module_Master");
            modelBuilder.Entity<UsersMaster>()
    .ToTable("Users_Master");
            modelBuilder.Entity<PayslipDTO>().HasNoKey();
            modelBuilder.Entity<LoginResponseDto>().HasNoKey();
            modelBuilder.Entity<FoodTypeMaster>(entity =>
            {
                entity.ToTable("FoodType_Master");

                entity.HasKey(x => x.FoodTypeId);
            });

            //--- petty cash spent amount  triiger use

            modelBuilder.Entity<SpentAmount>()
    .ToTable("spent_amount", table =>
    {
        table.UseSqlOutputClause(false);
    });



            modelBuilder.Entity<ExpenseMasterResponse>()
           .HasNoKey();
            modelBuilder.Entity<EmployeeAddress>()
                .HasOne(a => a.Employee)
                .WithOne(e => e.Address)
                .HasForeignKey<EmployeeAddress>(a => a.EmpId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeePersonalDetails>()
                .HasOne(p => p.Employee)
                .WithOne(e => e.PersonalDetails)
                .HasForeignKey<EmployeePersonalDetails>(p => p.EmpId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeMaster>()
                .HasOne<EmployeeCompensation>()
                .WithOne(c => c.Employee)
                .HasForeignKey<EmployeeCompensation>(c => c.EmpId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeMaster>()
                .HasMany<EmployeePreviousEmployment>()
                .WithOne(e => e.Employee)
                .HasForeignKey(e => e.EmpId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EmployeeMaster>()
               .HasOne(e => e.EmployeeDocuments)
               .WithOne(d => d.EmployeeMaster)
               .HasForeignKey<EmployeeDocuments>(d => d.EmployeeId)
               .OnDelete(DeleteBehavior.Cascade);

            // Employee → Attendance
            modelBuilder.Entity<AttendanceMaster>()
                .HasOne(a => a.Employee)
                .WithMany(e => e.Attendances)
                .HasForeignKey(a => a.EmpId);

            // Shift → Attendance
            modelBuilder.Entity<AttendanceMaster>()
                .HasOne(a => a.Shift)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.ShiftId);

            // WeekOff → Attendance
            modelBuilder.Entity<AttendanceMaster>()
                .HasOne(a => a.WeekOff)
                .WithMany(w => w.Attendances)
                .HasForeignKey(a => a.WeekOffId);

            // Payroll summary primary key
            modelBuilder.Entity<EmployeePayrollSummary>()
                .HasKey(e => e.SummaryId);

            // Vehicle identity configuration: ensure EF treats vehicle_id as database-generated on add
            modelBuilder.Entity<Vehicle>()
                .Property(v => v.VehicleId)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<SpentAmount>()
    .Property(x => x.CreatedDate)
    .HasDefaultValueSql("SYSDATETIME()")
    .ValueGeneratedOnAdd();


            //--- for Aproval matrix---------

            modelBuilder.Entity<DepartmentApprovalConfig>()
       .ToTable("Department_Approval_Config");

            modelBuilder.Entity<DepartmentApprovalConfig>()
                .Property(x => x.CreatedDate)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<EmployeeApprovalConfig>()
                .ToTable("Employee_Approval_Config");

            modelBuilder.Entity<EmployeeApprovalConfig>()
                .Property(x => x.CreatedDate)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<EmployeeApprovalConfigApprover>()
                .ToTable("Employee_Approval_Config_Approver");

            modelBuilder.Entity<EmployeeApprovalConfigApprover>()
                .Property(x => x.CreatedDate)
                .HasDefaultValueSql("GETUTCDATE()");



        }
    }
}