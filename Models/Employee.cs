using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("EMPLOYEES")]
    public class Employee
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("EMP_ID")]
        public int EmpId { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "First Name")]
        [Column("FIRST_NAME")]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        [Display(Name = "Last Name")]
        [Column("LAST_NAME")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        [Column("EMAIL")]
        public string Email { get; set; }

        [Required]
        [Phone]
        [MaxLength(15)]
        [Column("PHONE")]
        public string Phone { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        [Column("DATE_OF_BIRTH")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Joining")]
        [Column("DATE_OF_JOINING")]
        public DateTime DateOfJoining { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("GENDER")]
        public string Gender { get; set; }

        [MaxLength(500)]
        [Column("ADDRESS")]
        public string Address { get; set; }

        [Required]
        [ForeignKey("Department")]
        [Display(Name = "Department")]
        [Column("DEPT_ID")]
        public int DeptId { get; set; }

        [Required]
        [ForeignKey("Designation")]
        [Display(Name = "Designation")]
        [Column("DESIG_ID")]
        public int DesigId { get; set; }

        [Required]
        [Column("SALARY", TypeName = "decimal(12,2)")]
        public decimal Salary { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("STATUS")]
        public string Status { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        [Column("UPDATED_AT")]
        public DateTime? UpdatedAt { get; set; }

        [NotMapped]
        [Display(Name = "Full Name")]
        public string FullName
        {
            get { return (FirstName + " " + LastName).Trim(); }
        }

        public virtual Department Department { get; set; }
        public virtual Designation Designation { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; }
        public virtual ICollection<LeaveRequest> LeaveRequests { get; set; }
    }
}
