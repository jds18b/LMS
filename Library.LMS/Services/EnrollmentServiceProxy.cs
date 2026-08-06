using Library.LMS.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Library.LMS.Services
{
    public class EnrollmentServiceProxy
    {
        private EnrollmentServiceProxy()
        {
            _enrollments = [];
        }

        private int _idCounter = 0;

        private static EnrollmentServiceProxy? _current;
        private static readonly System.Threading.Lock _mutex = new();

        public static EnrollmentServiceProxy Current
        {
            get
            {
                lock (_mutex)
                {
                    _current ??= new EnrollmentServiceProxy();
                }
                return _current;
            }
        }

        private List<Enrollment> _enrollments;
        public List<Enrollment> Enrollments
        {
            get { return _enrollments; }
        }

        public void Add(Enrollment enrollment)
        {
            if (enrollment.Id == 0)
            {
                enrollment.Id = ++_idCounter;
            }
            _enrollments.Add(enrollment);
        }
    }
}
