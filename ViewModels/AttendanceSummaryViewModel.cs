namespace EmployeeManagementSystem.ViewModels
{
    public class AttendanceSummaryViewModel
    {
        public int EmpId { get; set; }
        public string EmployeeName { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int HalfDays { get; set; }
        public int LeaveDays { get; set; }
    }
}
