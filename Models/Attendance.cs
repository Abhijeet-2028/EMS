using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("ATTENDANCE")]
    public class Attendance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ATTENDANCE_ID")]
        public int AttendanceId { get; set; }

        [Required]
        [ForeignKey("Employee")]
        [Display(Name = "Employee")]
        [Column("EMP_ID")]
        public int EmpId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Attendance Date")]
        [Column("ATTENDANCE_DATE")]
        public DateTime AttendanceDate { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Check In")]
        [Column("CHECK_IN")]
        public DateTime? CheckIn { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Check Out")]
        [Column("CHECK_OUT")]
        public DateTime? CheckOut { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("STATUS")]
        public string Status { get; set; }

        [MaxLength(300)]
        [Column("REMARKS")]
        public string Remarks { get; set; }

        public virtual Employee Employee { get; set; }
    }
}
