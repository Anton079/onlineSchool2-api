using online_school.System;

namespace online_school.Courses.Exceptions
{
    public class CourseNotFoundException : Exception
    {
        public CourseNotFoundException() : base(ExceptionMessage.CourseNotFound) { }
    }
}
