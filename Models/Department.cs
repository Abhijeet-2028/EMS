using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("DEPARTMENTS")]
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DEPT_ID")]
        public int DeptId { get; set; }

        [Required]
        [MaxLength(150)]
        [Display(Name = "Department Name")]
        [Column("DEPT_NAME")]
        public string DeptName { get; set; }

        [Display(Name = "Department Head")]
        [Column("DEPT_HEAD")]
        public int? DeptHead { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        [ForeignKey("DeptHead")]
        public virtual Employee Head { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
        public virtual ICollection<Designation> Designations { get; set; }
    }
}
