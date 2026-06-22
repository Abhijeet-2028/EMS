using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EmployeeManagementSystem.Models
{
    public partial class ModelContext : DbContext
    {
        public ModelContext(DbContextOptions<ModelContext> options)
            : base(options)
        {
        }

        public virtual DbSet<EmsAttendance> EmsAttendance { get; set; }
        public virtual DbSet<EmsDepartments> EmsDepartments { get; set; }
        public virtual DbSet<EmsDesignations> EmsDesignations { get; set; }
        public virtual DbSet<EmsEmployees> EmsEmployees { get; set; }
        public virtual DbSet<EmsLeaveRequests> EmsLeaveRequests { get; set; }
        public virtual DbSet<EmsUsers> EmsUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmsAttendance>(entity =>
            {
                entity.HasKey(e => e.AttendanceId);

                entity.ToTable("EMS_ATTENDANCE", "IUSF");

                entity.HasIndex(e => e.AttendanceId)
                    .HasName("PK_EMS_ATTENDANCE")
                    .IsUnique();

                entity.Property(e => e.AttendanceId).HasColumnName("ATTENDANCE_ID");

                entity.Property(e => e.AttendanceDate)
                    .HasColumnName("ATTENDANCE_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.CheckIn)
                    .HasColumnName("CHECK_IN")
                    .HasColumnType("date");

                entity.Property(e => e.CheckOut)
                    .HasColumnName("CHECK_OUT")
                    .HasColumnType("date");

                entity.Property(e => e.EmpId).HasColumnName("EMP_ID");

                entity.Property(e => e.Remarks)
                    .HasColumnName("REMARKS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(300);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasColumnName("STATUS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(20);

                entity.HasOne(d => d.Emp)
                    .WithMany(p => p.EmsAttendance)
                    .HasForeignKey(d => d.EmpId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMS_ATTENDANCE_EMS_EMPLOYEES");
            });

            modelBuilder.Entity<EmsDepartments>(entity =>
            {
                entity.HasKey(e => e.DeptId);

                entity.ToTable("EMS_DEPARTMENTS", "IUSF");

                entity.HasIndex(e => e.DeptId)
                    .HasName("PK_EMS_DEPARTMENTS")
                    .IsUnique();

                entity.HasIndex(e => e.DeptName)
                    .HasName("UQ_EMS_DEPARTMENTS_DEPT_NAME")
                    .IsUnique();

                entity.Property(e => e.DeptId).HasColumnName("DEPT_ID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.DeptHead).HasColumnName("DEPT_HEAD");

                entity.Property(e => e.DeptName)
                    .IsRequired()
                    .HasColumnName("DEPT_NAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(150);

                entity.HasOne(d => d.DeptHeadNavigation)
                    .WithMany(p => p.EmsDepartments)
                    .HasForeignKey(d => d.DeptHead);
            });

            modelBuilder.Entity<EmsDesignations>(entity =>
            {
                entity.HasKey(e => e.DesigId);

                entity.ToTable("EMS_DESIGNATIONS", "IUSF");

                entity.HasIndex(e => e.DesigId)
                    .HasName("PK_EMS_DESIGNATIONS")
                    .IsUnique();

                entity.HasIndex(e => e.DesigName)
                    .HasName("UQ_EMS_DESIGNATIONS_DESIG_NAME")
                    .IsUnique();

                entity.Property(e => e.DesigId).HasColumnName("DESIG_ID");

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.DeptId).HasColumnName("DEPT_ID");

                entity.Property(e => e.DesigName)
                    .IsRequired()
                    .HasColumnName("DESIG_NAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(150);

                entity.HasOne(d => d.Dept)
                    .WithMany(p => p.EmsDesignations)
                    .HasForeignKey(d => d.DeptId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMS_DESIGNATIONS_EMS_DEPARTMENTS");
            });

            modelBuilder.Entity<EmsEmployees>(entity =>
            {
                entity.HasKey(e => e.EmpId);

                entity.ToTable("EMS_EMPLOYEES", "IUSF");

                entity.HasIndex(e => e.Email)
                    .HasName("UQ_EMS_EMPLOYEES_EMAIL")
                    .IsUnique();

                entity.HasIndex(e => e.EmpId)
                    .HasName("PK_EMS_EMPLOYEES")
                    .IsUnique();

                entity.Property(e => e.EmpId).HasColumnName("EMP_ID");

                entity.Property(e => e.Address)
                    .HasColumnName("ADDRESS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("CREATED_AT")
                    .HasColumnType("date");

                entity.Property(e => e.DateOfBirth)
                    .HasColumnName("DATE_OF_BIRTH")
                    .HasColumnType("date");

                entity.Property(e => e.DateOfJoining)
                    .HasColumnName("DATE_OF_JOINING")
                    .HasColumnType("date");

                entity.Property(e => e.DeptId).HasColumnName("DEPT_ID");

                entity.Property(e => e.DesigId).HasColumnName("DESIG_ID");

                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasColumnName("EMAIL")
                    .HasColumnType("varchar2")
                    .HasMaxLength(150);

                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasColumnName("FIRST_NAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(100);

                entity.Property(e => e.Gender)
                    .IsRequired()
                    .HasColumnName("GENDER")
                    .HasColumnType("varchar2")
                    .HasMaxLength(10);

                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasColumnName("LAST_NAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(100);

                entity.Property(e => e.Phone)
                    .IsRequired()
                    .HasColumnName("PHONE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(15);

                entity.Property(e => e.Salary)
                    .HasColumnName("SALARY")
                    .HasColumnType("double");

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasColumnName("STATUS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(20);

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("UPDATED_AT")
                    .HasColumnType("date");

                entity.HasOne(d => d.Dept)
                    .WithMany(p => p.EmsEmployees)
                    .HasForeignKey(d => d.DeptId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMS_EMPLOYEES_EMS_DEPARTMENTS");

                entity.HasOne(d => d.Desig)
                    .WithMany(p => p.EmsEmployees)
                    .HasForeignKey(d => d.DesigId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMS_EMPLOYEES_EMS_DESIGNATIONS");
            });

            modelBuilder.Entity<EmsLeaveRequests>(entity =>
            {
                entity.HasKey(e => e.LeaveId);

                entity.ToTable("EMS_LEAVE_REQUESTS", "IUSF");

                entity.HasIndex(e => e.LeaveId)
                    .HasName("PK_EMS_LEAVE_REQUESTS")
                    .IsUnique();

                entity.Property(e => e.LeaveId).HasColumnName("LEAVE_ID");

                entity.Property(e => e.AppliedOn)
                    .HasColumnName("APPLIED_ON")
                    .HasColumnType("date");

                entity.Property(e => e.ApprovedBy).HasColumnName("APPROVED_BY");

                entity.Property(e => e.EmpId).HasColumnName("EMP_ID");

                entity.Property(e => e.FromDate)
                    .HasColumnName("FROM_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.LeaveType)
                    .IsRequired()
                    .HasColumnName("LEAVE_TYPE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(50);

                entity.Property(e => e.Reason)
                    .IsRequired()
                    .HasColumnName("REASON")
                    .HasColumnType("varchar2")
                    .HasMaxLength(500);

                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasColumnName("STATUS")
                    .HasColumnType("varchar2")
                    .HasMaxLength(20);

                entity.Property(e => e.ToDate)
                    .HasColumnName("TO_DATE")
                    .HasColumnType("date");

                entity.Property(e => e.TotalDays).HasColumnName("TOTAL_DAYS");

                entity.HasOne(d => d.ApprovedByNavigation)
                    .WithMany(p => p.EmsLeaveRequestsApprovedByNavigation)
                    .HasForeignKey(d => d.ApprovedBy)
                    .HasConstraintName("FK_EMS_LEAVE_REQUESTS_APPROVER");

                entity.HasOne(d => d.Emp)
                    .WithMany(p => p.EmsLeaveRequestsEmp)
                    .HasForeignKey(d => d.EmpId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMS_LEAVE_REQUESTS_EMS_EMPLOYEES");
            });

            modelBuilder.Entity<EmsUsers>(entity =>
            {
                entity.HasKey(e => e.UserId);

                entity.ToTable("EMS_USERS", "IUSF");

                entity.HasIndex(e => e.UserId)
                    .HasName("PK_EMS_USERS")
                    .IsUnique();

                entity.HasIndex(e => e.Username)
                    .HasName("UQ_EMS_USERS_USERNAME")
                    .IsUnique();

                entity.Property(e => e.UserId).HasColumnName("USER_ID");

                entity.Property(e => e.EmpId).HasColumnName("EMP_ID");

                entity.Property(e => e.IsActive).HasColumnName("IS_ACTIVE");

                entity.Property(e => e.LastLogin)
                    .HasColumnName("LAST_LOGIN")
                    .HasColumnType("date");

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasColumnName("PASSWORD_HASH")
                    .HasColumnType("varchar2")
                    .HasMaxLength(256);

                entity.Property(e => e.Role)
                    .IsRequired()
                    .HasColumnName("ROLE")
                    .HasColumnType("varchar2")
                    .HasMaxLength(50);

                entity.Property(e => e.Username)
                    .IsRequired()
                    .HasColumnName("USERNAME")
                    .HasColumnType("varchar2")
                    .HasMaxLength(100);

                entity.HasOne(d => d.Emp)
                    .WithMany(p => p.EmsUsers)
                    .HasForeignKey(d => d.EmpId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_EMS_USERS_EMS_EMPLOYEES");
            });
        }
    }
}
