using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public partial class EmsLeaveRequests
    {
        public decimal LeaveId { get; set; }
        public decimal EmpId { get; set; }
        public string LeaveType { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public decimal? ApprovedBy { get; set; }
        public DateTime AppliedOn { get; set; }

        public EmsEmployees ApprovedByNavigation { get; set; }
        public EmsEmployees Emp { get; set; }
    }
}
