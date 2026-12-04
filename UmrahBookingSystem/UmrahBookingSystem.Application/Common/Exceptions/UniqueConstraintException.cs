namespace UmrahBookingSystem.Application.Common.Exceptions
{
    public class UniqueConstraintException : Exception
    {
        public UniqueConstraintException(Exception innerException)
            : base("A unique index rejected the save.", innerException) { }
    }
}