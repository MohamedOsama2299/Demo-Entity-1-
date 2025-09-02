using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Entity_1_.Entites
{
    internal class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public DateTime HiringDate { get; set; }
        public int InstructorID { get; set; }
    }
}
