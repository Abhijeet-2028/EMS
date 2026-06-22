using System.Collections.Generic;
using EmployeeManagementSystem.Models;

namespace EmployeeManagementSystem.ViewModels
{
    public class DashboardViewModel
    {
        public int TotalEmployees { get; set; }
        public int ActiveEmployees { get; set; }
        public int DepartmentCount { get; set; }
        public int PendingLeaveRequests { get; set; }
        public IEnumerable<LeaveRequest> RecentPendingLeaves { get; set; }
        public IEnumerable<Attendance> TodayAttendance { get; set; }
    }
}
