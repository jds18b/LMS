using System;
using System.Collections.Generic;
using System.Text;

namespace Library.LMS.Models
{
    public class Submission
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int AssignmentId { get; set; }
        public List<string> Content = [];
        public DateTime SubmissionDate { get; set; }
    }
}
