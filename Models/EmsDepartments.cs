using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public partial class EmsDepartments
    {
        public EmsDepartments()
        {
            EmsDesignations = new HashSet<EmsDesignations>();
            EmsEmployees = new HashSet<EmsEmployees>();
        }

        public decimal DeptId { get; set; }
        public string DeptName { get; set; }
        public decimal? DeptHead { get; set; }
        public DateTime CreatedAt { get; set; }

        public EmsEmployees DeptHeadNavigation { get; set; }
        public ICollection<EmsDesignations> EmsDesignations { get; set; }
        public ICollection<EmsEmployees> EmsEmployees { get; set; }
    }
}
