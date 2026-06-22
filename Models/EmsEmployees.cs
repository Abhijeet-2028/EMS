using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public partial class EmsEmployees
    {
        public EmsEmployees()
        {
            EmsAttendance = new HashSet<EmsAttendance>();
            EmsDepartments = new HashSet<EmsDepartments>();
            EmsLeaveRequestsApprovedByNavigation = new HashSet<EmsLeaveRequests>();
            EmsLeaveRequestsEmp = new HashSet<EmsLeaveRequests>();
            EmsUsers = new HashSet<EmsUsers>();
        }

        public decimal EmpId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime DateOfJoining { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public decimal DeptId { get; set; }
        public decimal DesigId { get; set; }
        public double Salary { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public EmsDepartments Dept { get; set; }
        public EmsDesignations Desig { get; set; }
        public ICollection<EmsAttendance> EmsAttendance { get; set; }
        public ICollection<EmsDepartments> EmsDepartments { get; set; }
        public ICollection<EmsLeaveRequests> EmsLeaveRequestsApprovedByNavigation { get; set; }
        public ICollection<EmsLeaveRequests> EmsLeaveRequestsEmp { get; set; }
        public ICollection<EmsUsers> EmsUsers { get; set; }
    }
}
