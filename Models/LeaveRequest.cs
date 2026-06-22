using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("LEAVE_REQUESTS")]
    public class LeaveRequest
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("LEAVE_ID")]
        public int LeaveId { get; set; }

        [Required]
        [ForeignKey("Employee")]
        [Display(Name = "Employee")]
        [Column("EMP_ID")]
        public int EmpId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Leave Type")]
        [Column("LEAVE_TYPE")]
        public string LeaveType { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "From Date")]
        [Column("FROM_DATE")]
        public DateTime FromDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "To Date")]
        [Column("TO_DATE")]
        public DateTime ToDate { get; set; }

        [Required]
        [Range(1, 999)]
        [Display(Name = "Total Days")]
        [Column("TOTAL_DAYS")]
        public int TotalDays { get; set; }

        [Required]
        [MaxLength(500)]
        [Column("REASON")]
        public string Reason { get; set; }

        [Required]
        [MaxLength(20)]
        [Column("STATUS")]
        public string Status { get; set; }

        [Display(Name = "Approved By")]
        [Column("APPROVED_BY")]
        public int? ApprovedBy { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        [Display(Name = "Applied On")]
        [Column("APPLIED_ON")]
        public DateTime AppliedOn { get; set; }

        public virtual Employee Employee { get; set; }

        [ForeignKey("ApprovedBy")]
        public virtual Employee ApprovedByEmployee { get; set; }
    }
}
