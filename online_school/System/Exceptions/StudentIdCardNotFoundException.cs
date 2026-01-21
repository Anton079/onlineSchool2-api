using online_school.System;

namespace online_school.StudentIdCards.Exceptions
{
    public class StudentIdCardNotFoundException : Exception
    {
        public StudentIdCardNotFoundException() : base(ExceptionMessage.StudentIdCardNotFound) { }
    }
}
