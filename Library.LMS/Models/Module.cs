using System;
using System.Collections.Generic;
using System.Text;

namespace Library.LMS.Models
{
    public class Module
    {
        public int Id { get; set; }
        public List<string> Content { get; set; } = [];

        public Course? Course { get; set; } = null;
        public int? CourseId { get; set; }
    }
}
