using UmrahBookingSystem.Application.Common.Results;

namespace UmrahBookingSystem.Application.Common.Errors
{
    public static class BookingErrors
    {
        public static readonly Error PackageNotFound = Error.NotFound("Package");
        public static readonly Error BookingNotFound = Error.NotFound("Booking");

        // Package state
        public static readonly Error BookingClosed =
            new("Booking.BookingClosed", "Online booking closes 7 days before departure. Please contact the office.");
        public static readonly Error NotEnoughSeats =
            new("Booking.NotEnoughSeats", "There are not enough seats left on this package.");
        public static readonly Error ActiveHoldExists =
            new("Booking.ActiveHoldExists", "You already have seats on hold. Finish that booking or wait until the hold expires.");
        public static readonly Error InfantPriceMissing =
            new("Booking.InfantPriceMissing", "This package has no infant price yet. Please contact the office.");

        // Status
        public static readonly Error CannotConfirm =
            new("Booking.CannotConfirm", "This booking can't be confirmed anymore. Please contact the office.");

        // Rooms
        public static readonly Error RoomRequired =
            new("Booking.RoomRequired", "Choose at least one room.");
        public static readonly Error TooManyRooms =
            new("Booking.TooManyRooms", "An online booking can have at most 3 rooms. Please contact the office for larger groups.");
        public static readonly Error RoomTypeNotOffered =
            new("Booking.RoomTypeNotOffered", "This room type is not offered in this package.");
        public static readonly Error RoomEmpty =
            new("Booking.RoomEmpty", "Every room needs at least one traveller who is 2 or older.");
        public static readonly Error RoomOverCapacity =
            new("Booking.RoomOverCapacity", "A room has more travellers than beds.");
        public static readonly Error MixedRoomNotFull =
            new("Booking.MixedRoomNotFull", "A room with men and women must be full. Choose a smaller room.");

        // Travellers
        public static readonly Error NameRequired =
            new("Booking.NameRequired", "First and last name are required for every traveller.");
        public static readonly Error DateOfBirthRequired =
            new("Booking.DateOfBirthRequired", "Date of birth is required for every traveller.");
        public static readonly Error DateOfBirthInvalid =
            new("Booking.DateOfBirthInvalid", "A date of birth is not valid.");
        public static readonly Error GenderRequired =
            new("Booking.GenderRequired", "Gender is required for every traveller.");
        public static readonly Error InfantWithoutGuardian =
            new("Booking.InfantWithoutGuardian", "Choose who each infant travels with: a traveller aged 18 or older in the same room, one infant per adult.");

        // Terms
        public static readonly Error TermsNotAccepted =
            new("Booking.TermsNotAccepted", "You must accept the cancellation terms.");
    }
}