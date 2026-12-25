namespace UmrahBookingSystem.Application.Common.Exceptions
{
    public class ConcurrencyConflictException : Exception
    {
        public ConcurrencyConflictException(Exception innerException)
            : base("Someone else changed the row before this save.", innerException) { }
    }
}