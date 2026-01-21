using online_school.System;

namespace online_school.Enrolments.Exceptions
{
    public class EnrolmentNotFoundException : Exception
    {
        public EnrolmentNotFoundException() : base(ExceptionMessage.EnrolmentNotFound) { }
    }
}
