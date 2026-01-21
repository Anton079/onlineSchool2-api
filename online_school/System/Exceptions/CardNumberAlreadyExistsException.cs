using online_school.System;

namespace online_school.StudentIdCards.Exceptions
{
    public class CardNumberAlreadyExistsException : Exception
    {
        public CardNumberAlreadyExistsException() : base(ExceptionMessage.CardNumberAlreadyExists) { }
    }
}
