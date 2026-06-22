using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("DESIGNATIONS")]
    public class Designation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("DESIG_ID")]
        public int DesigId { get; set; }

        [Required]
        [MaxLength(150)]
        [Display(Name = "Designation Name")]
        [Column("DESIG_NAME")]
        public string DesigName { get; set; }

        [Required]
        [ForeignKey("Department")]
        [Display(Name = "Department")]
        [Column("DEPT_ID")]
        public int DeptId { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Column("CREATED_AT")]
        public DateTime CreatedAt { get; set; }

        public virtual Department Department { get; set; }
        public virtual ICollection<Employee> Employees { get; set; }
    }
}
