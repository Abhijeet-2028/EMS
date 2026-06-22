using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public partial class EmsAttendance
    {
        public decimal AttendanceId { get; set; }
        public decimal EmpId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }

        public EmsEmployees Emp { get; set; }
    }
}
