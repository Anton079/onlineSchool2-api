using online_school.System;

namespace online_school.Books.Exceptions
{
    public class BookNotFoundException : Exception
    {
        public BookNotFoundException() : base(ExceptionMessage.BookNotFound) { }
    }
}
