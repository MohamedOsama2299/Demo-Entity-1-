using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Entity_1_.Entites
{
    internal class Course
    {
        public int CourseID { get; set; }
        public DateTime Duration { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int TopicID { get; set; }
    }
}
