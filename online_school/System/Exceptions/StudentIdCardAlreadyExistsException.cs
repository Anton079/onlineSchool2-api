using online_school.System;

namespace online_school.StudentIdCards.Exceptions
{
    public class StudentIdCardAlreadyExistsException : Exception
    {
        public StudentIdCardAlreadyExistsException() : base(ExceptionMessage.StudentIdCardAlreadyExists) { }
    }
}
