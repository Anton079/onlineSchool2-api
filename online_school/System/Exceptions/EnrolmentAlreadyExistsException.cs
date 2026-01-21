using online_school.System;

namespace online_school.Enrolments.Exceptions
{
    public class EnrolmentAlreadyExistsException : Exception
    {
        public EnrolmentAlreadyExistsException() : base(ExceptionMessage.EnrolmentAlreadyExists) { }
    }
}
