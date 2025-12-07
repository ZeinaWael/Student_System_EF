using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem_efcodeFirst.Models
{
    internal class Resource
    {
        public string Name { get; set; } 
        public int ResourceId { get; set; }
        public string ResourceType { get; set; }
        public int CourseId { get; set; }
        public string Url { get; set; }


    }
}
