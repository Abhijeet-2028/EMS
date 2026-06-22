using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public partial class EmsUsers
    {
        public decimal UserId { get; set; }
        public decimal EmpId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime? LastLogin { get; set; }

        public EmsEmployees Emp { get; set; }
    }
}
