using online_school.System;

namespace online_school.Students.Exceptions
{
    public class StudentNotFoundException : Exception
    {
        public StudentNotFoundException() : base(ExceptionMessage.StudentNotFound) { }
    }
}
