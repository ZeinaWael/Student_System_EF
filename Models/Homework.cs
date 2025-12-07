using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentSystem_efcodeFirst.Models
{
    internal class Homework
    {
        public int HomeworkId { get; set; }
        public string Content { get; set; }
        public string ContentType { get; set; }
        public int CourseId { get; set; }
        public Course course { get; set; }
        public int StudentId { get; set; }
        public Student student { get; set; }
        public DateTime SubmissionTime { get; set; }


    }
}
