using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Library.LMS.Models
{
    public class Enrollment
    {
        public int StudentId { get; set; }
        public Student Student { get; set; } = null;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null;
        public int Id { get; set; } = 0;
    }
}
