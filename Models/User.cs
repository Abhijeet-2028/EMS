using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementSystem.Models
{
    [Table("USERS")]
    public class User
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("USER_ID")]
        public int UserId { get; set; }

        [Required]
        [ForeignKey("Employee")]
        [Column("EMP_ID")]
        public int EmpId { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("USERNAME")]
        public string Username { get; set; }

        [Required]
        [MaxLength(256)]
        [Column("PASSWORD_HASH")]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("ROLE")]
        public string Role { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [Column("LAST_LOGIN")]
        public DateTime? LastLogin { get; set; }

        public virtual Employee Employee { get; set; }
    }
}
