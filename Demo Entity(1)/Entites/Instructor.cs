using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Entity_1_.Entites
{
    internal class Instructor
    {
        public int InstructorID { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }  
        public string Address { get; set; }  
        public double HourRate { get; set; } 
        public double Bonus { get; set; }
        public int DepartmentId { get; set; }
    }
}
