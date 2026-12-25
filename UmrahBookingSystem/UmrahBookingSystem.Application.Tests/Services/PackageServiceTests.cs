using UmrahBookingSystem.Application.Common.Errors;
using UmrahBookingSystem.Application.DTOs.Common;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Tests.Fakes;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Domain.Enums;
using PackageService = UmrahBookingSystem.Application.Services.PackageService;

namespace UmrahBookingSystem.Application.Tests.Services
{
    public class PackageServiceTests
    {
        private readonly FakePackageRepository _repository = new();
        private readonly FakeUnitOfWork _unitOfWork = new();
        private readonly FakeFileStorage _files = new();
        private readonly PackageService _service;

        // xUnit creates a new object for every test, so each test starts with a clean package.
        public PackageServiceTests()
        {
            _repository.Package = new Package
            {
                Id = 1,
                Version = 5,
                MaxPassenger = 35,
                AvailableSpots = 2,   // 33 seats booked
                CoverImageUrl = "old-flyer.jpg"
            };
            _service = new PackageService(_repository, _unitOfWork, _files, new FakeBusinessClock());
        }

        [Fact]
        public async Task UpdateAsync_SameVersion_SavesAndRaisesTheVersion()
        {
            var result = await _service.UpdateAsync(EditForm(version: 5));

            Assert.True(result.IsSuccess);
            Assert.True(_unitOfWork.Committed);
            Assert.Equal(6, _repository.Package!.Version);
        }

        [Fact]
        public async Task UpdateAsync_OldVersion_IsRefusedAndNothingIsSaved()
        {
            var result = await _service.UpdateAsync(EditForm(version: 4));

            Assert.Contains(PackageErrors.ChangedByAnotherAdmin, result.Errors);
            Assert.Equal(0, _unitOfWork.SaveCount);
        }

        [Fact]
        public async Task UpdateAsync_AnotherAdminSavesFirst_IsRefusedAndTheNewFlyerIsDeleted()
        {
            _unitOfWork.AnotherAdminSavesFirst = true;
            var form = EditForm(version: 5);
            form.NewCoverImage = new ImageUploadDto(new MemoryStream(), "new-flyer.jpg");

            var result = await _service.UpdateAsync(form);

            Assert.Contains(PackageErrors.ChangedByAnotherAdmin, result.Errors);
            Assert.False(_unitOfWork.Committed);
            Assert.Equal(new[] { "new-flyer.jpg" }, _files.Deleted);   // the old flyer stays
        }

        [Fact]
        public async Task UpdateAsync_CapacityBelowBookedSeats_IsRefused()
        {
            var result = await _service.UpdateAsync(EditForm(version: 5, capacity: 32));

            Assert.Contains(PackageErrors.MaxPassengerBelowBooked(33), result.Errors);
            Assert.Equal(0, _unitOfWork.SaveCount);
        }

        [Fact]
        public async Task UpdateAsync_LastSeatsSoldDuringTheSave_IsRefusedAndNotCommitted()
        {
            _repository.SeatsAreStillFree = false;

            var result = await _service.UpdateAsync(EditForm(version: 5, capacity: 33));

            Assert.Contains(PackageErrors.SeatsSoldMeanwhile, result.Errors);
            Assert.False(_unitOfWork.Committed);
        }

        [Fact]
        public async Task DeleteAsync_AnotherAdminSavesFirst_IsRefusedAndTheFlyerStays()
        {
            _unitOfWork.AnotherAdminSavesFirst = true;

            var result = await _service.DeleteAsync(1);

            Assert.Contains(PackageErrors.ChangedByAnotherAdmin, result.Errors);
            Assert.Empty(_files.Deleted);
        }

        // A valid edit form; each test changes only what it is about.
        private static UpdatePackageDto EditForm(int version, int capacity = 35) => new()
        {
            Id = 1,
            Version = version,
            MaxPassenger = capacity,
            PackageName = "Umreja e Shkurtit",
            Description = "Test",
            DepartureLocal = new DateTime(2027, 2, 10, 17, 45, 0),
            ReturnLocal = new DateTime(2027, 2, 20, 21, 0, 0),   // 10 nights
            AirlineName = "Test Air",
            DepartureFlightNumber = "TA1",
            ReturnFlightNumber = "TA2",
            DepartureAirport = "Tirana",
            ArrivalAirport = "Medina",
            BaggageAllowance = 23,
            InfantPrice = 450m,
            Rooms = { new PackageRoomDto { RoomType = RoomType.Double, PricePerPerson = 1300m } },
            Hotels = { new PackageHotelDto { HotelId = 1, Nights = 10, StayOrder = 1 } },
            ServiceIds = { 1 }
        };
    }
}