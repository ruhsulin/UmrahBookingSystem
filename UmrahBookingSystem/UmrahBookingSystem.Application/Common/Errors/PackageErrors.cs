using UmrahBookingSystem.Application.Common.Results;

namespace UmrahBookingSystem.Application.Common.Errors
{
    public static class PackageErrors
    {
        public static readonly Error NotFound = Error.NotFound("Package");

        // Package fields
        public static readonly Error NameRequired =
            new("Package.NameRequired", "Package name is required.");
        public static readonly Error DescriptionRequired =
            new("Package.DescriptionRequired", "Description is required.");
        public static readonly Error CoverImageRequired =
            new("Package.CoverImageRequired", "A cover image is required.");
        public static readonly Error AirlineRequired =
            new("Package.AirlineRequired", "Airline is required.");
        public static readonly Error DepartureFlightNumberRequired =
            new("Package.DepartureFlightNumberRequired", "Departure flight number is required.");
        public static readonly Error ReturnFlightNumberRequired =
            new("Package.ReturnFlightNumberRequired", "Return flight number is required.");
        public static readonly Error DepartureAirportRequired =
            new("Package.DepartureAirportRequired", "Departure airport is required.");
        public static readonly Error ArrivalAirportRequired =
            new("Package.ArrivalAirportRequired", "Arrival airport is required.");

        // Dates and times
        public static readonly Error DepartureRequired =
            new("Package.DepartureRequired", "Departure date and time are required.");
        public static readonly Error ReturnRequired =
            new("Package.ReturnRequired", "Return date and time are required.");
        public static readonly Error ReturnBeforeDeparture =
            new("Package.ReturnBeforeDeparture", "The return must be after the departure.");
        public static readonly Error DepartureTimeDoesNotExist =
            new("Package.DepartureTimeDoesNotExist",
                "This departure time does not exist: the clocks move forward that night. Check the flight ticket.");

        // Capacity and prices
        public static readonly Error MaxPassengerInvalid =
            new("Package.MaxPassengerInvalid", "Capacity must be at least 1.");
        public static readonly Error BaggageAllowanceInvalid =
            new("Package.BaggageAllowanceInvalid", "Baggage allowance is required and cannot be negative.");
        public static readonly Error InfantPriceRequired =
            new("Package.InfantPriceRequired", "Infant price is required. Enter 0 if infants travel free.");
        public static readonly Error InfantPriceNegative =
            new("Package.InfantPriceNegative", "Infant price cannot be negative.");
        public static readonly Error RoomRequired =
            new("Package.RoomRequired", "Add a price for at least one room type.");
        public static readonly Error RoomPriceInvalid =
            new("Package.RoomPriceInvalid", "A room price must be greater than 0.");
        public static readonly Error RoomTypeInvalid =
            new("Package.RoomTypeInvalid", "Unknown room type.");

        // Hotels
        public static readonly Error HotelRequired =
            new("Package.HotelRequired", "Add at least one hotel.");
        public static readonly Error HotelNotFound =
            new("Package.HotelNotFound", "One of the selected hotels does not exist.");
        public static readonly Error HotelDuplicate =
            new("Package.HotelDuplicate", "The same hotel is added twice.");
        public static readonly Error NightsInvalid =
            new("Package.NightsInvalid", "Every hotel needs a number of nights greater than 0.");
        public static readonly Error StayOrderInvalid =
            new("Package.StayOrderInvalid", "Every hotel needs a stay order greater than 0.");
        public static readonly Error StayOrderDuplicate =
            new("Package.StayOrderDuplicate", "Two hotels have the same stay order.");

        // Services and activities
        public static readonly Error ServiceRequired =
            new("Package.ServiceRequired", "Select at least one service.");
        public static readonly Error ServiceNotFound =
            new("Package.ServiceNotFound", "One of the selected services does not exist.");
        public static readonly Error ActivityNotFound =
            new("Package.ActivityNotFound", "One of the selected activities does not exist.");

        // Save and delete
        public static readonly Error DuplicateLink =
            new("Package.DuplicateLink",
                "The package was changed at the same time by someone else. Reload the page and try again.");

        public static readonly Error ChangedByAnotherAdmin =
            new("Package.ChangedByAnotherAdmin",
                "Another admin changed this package " +
                "while you were editing it. " +
                "Open it again from the package list " +
                "and redo your change.");

        public static readonly Error SeatsSoldMeanwhile =
            new("Package.SeatsSoldMeanwhile",
                "Seats were sold while you were saving. " +
                "Open the package again from the list " +
                "and check the capacity.");

        public static readonly Error HasBookings =
            new("Package.HasBookings", "This package has bookings and cannot be deleted.");

        public static Error TooLong(string field, int max) =>
            new($"Package.{field.Replace(" ", "")}TooLong", $"{field} can be at most {max} characters.");

        public static Error NightsDoNotMatchTrip(int hotelNights, int tripNights) =>
            new("Package.NightsDoNotMatchTrip",
                $"The hotel nights add up to {hotelNights}, but the trip has {tripNights} nights.");

        public static Error MaxPassengerBelowBooked(int bookedSeats) =>
            new("Package.MaxPassengerBelowBooked",
                $"Capacity cannot be lower than the {bookedSeats} seats already booked.");

        // Client list filters
        public static readonly Error FilterDateInvalid =
            new("Package.FilterDateInvalid", "Choose a valid date.");
        public static readonly Error FilterDateRangeInvalid =
            new("Package.FilterDateRangeInvalid", "The 'from' date can't be after the 'to' date.");
        public static readonly Error FilterPriceNegative =
            new("Package.FilterPriceNegative", "A price can't be negative.");
        public static readonly Error FilterPriceRangeInvalid =
            new("Package.FilterPriceRangeInvalid", "The minimum price can't be higher than the maximum price.");
        public static readonly Error FilterStatusInvalid =
            new("Package.FilterStatusInvalid", "Choose a valid status.");
    }
}