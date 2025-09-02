using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodeFirstentityFramework
{
    class empClass
    {
        [Key]
        public int empId { get; set; }
        public string empName { get; set; }
        public int empAge { get; set; }
        public double empSalary { get; set; }
        public DateTime empJoining { get; set; }
        public string empDept { get; set; }

    }
}
