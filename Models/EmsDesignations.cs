using System;
using System.Collections.Generic;

namespace EmployeeManagementSystem.Models
{
    public partial class EmsDesignations
    {
        public EmsDesignations()
        {
            EmsEmployees = new HashSet<EmsEmployees>();
        }

        public decimal DesigId { get; set; }
        public string DesigName { get; set; }
        public decimal DeptId { get; set; }
        public DateTime CreatedAt { get; set; }

        public EmsDepartments Dept { get; set; }
        public ICollection<EmsEmployees> EmsEmployees { get; set; }
    }
}
