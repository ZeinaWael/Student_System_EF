using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem_efcodeFirst.Models
{
    internal class Student
    {
        public int StudentId { get; set; } 
        public string Name { get; set; } = string.Empty;
        public DateTime? Birthday { get; set; } 
        public string PhoneNumber { get; set; } = string.Empty;
        public string RegisteredOn { get; set; } = string.Empty;

        public ICollection<StudentCourse> Courses { get; set; }
        public ICollection<Homework> Homeworks { get; set; }


    }
}
