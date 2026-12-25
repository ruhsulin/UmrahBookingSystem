using Microsoft.EntityFrameworkCore;
using UmrahBookingSystem.Application.DTOs.Packages;
using UmrahBookingSystem.Application.Interfaces.Repositories;
using UmrahBookingSystem.Domain.Common;
using UmrahBookingSystem.Domain.Entities;
using UmrahBookingSystem.Infrastructure.Persistence.Context;

namespace UmrahBookingSystem.Infrastructure.Repositories
{
    public class PackageRepository : GenericRepository<Package, int>, IPackageRepository
    {
        public PackageRepository(AppDbContext dbContext) : base(dbContext) { }

        public async Task<List<PackageDto>> GetAdminListAsync(DateTimeOffset now, string? name, DateTimeOffset? departureFrom,
                                            DateTimeOffset? departureTo, PackageStatusFilter status, bool nightsMismatchOnly,
                                            CancellationToken cancellationToken = default)
        {
            IQueryable<Package> query = _dbSet;

            if (!string.IsNullOrEmpty(name))
                query = query.Where(p => p.PackageName.Contains(name));

            if (departureFrom.HasValue)
                query = query.Where(p => p.DepartureAt >= departureFrom.Value);

            if (departureTo.HasValue)
                query = query.Where(p => p.DepartureAt < departureTo.Value);   // end not included

            // a package is departed when the plane has left.
            if (status == PackageStatusFilter.Upcoming)
                query = query.Where(p => p.DepartureAt > now);
            else if (status == PackageStatusFilter.Departed)
                query = query.Where(p => p.DepartureAt <= now);

            if (nightsMismatchOnly)
                query = query.Where(p => p.PackageHotels.Where(h => !h.Hotel.IsDeleted).Sum(h => h.Nights)
                                      != EF.Functions.DateDiffDay(p.DepartureAt.Date, p.ReturnAt.Date));

            return await query
                .OrderBy(p => p.DepartureAt)
                .Select(p => new PackageDto
                {
                    Id = p.Id,
                    PackageName = p.PackageName,
                    DepartureAt = p.DepartureAt,
                    ReturnAt = p.ReturnAt,
                    MaxPassenger = p.MaxPassenger,
                    AvailableSpots = p.AvailableSpots,
                    LowestPrice = p.PackageRooms.Min(r => (decimal?)r.PricePerPerson),
                    HotelNights = p.PackageHotels.Where(h => !h.Hotel.IsDeleted).Sum(h => h.Nights),
                    // Count nights by calendar date, using each flight's own local date: CONVERT(date).
                    // ValidateAsync in PackageService does the same count in C#. If this one changes, should change the other one as well.
                    TripNights = EF.Functions.DateDiffDay(p.DepartureAt.Date, p.ReturnAt.Date)
                })
                .ToListAsync(cancellationToken);
        }
        public async Task<List<ClientPackageCardDto>> GetClientListAsync(DateTimeOffset now, DateTimeOffset? departureFrom, DateTimeOffset? departureTo,
                                                                         decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken = default)
        {
            var query = _dbSet
                .Where(p => p.DepartureAt > now)          
                .Where(p => p.PackageRooms.Any())         
                .Where(p => p.PackageHotels.Where(h => !h.Hotel.IsDeleted).Sum(h => h.Nights)
                         == EF.Functions.DateDiffDay(p.DepartureAt.Date, p.ReturnAt.Date));

            if (departureFrom.HasValue)
                query = query.Where(p => p.DepartureAt >= departureFrom.Value);

            if (departureTo.HasValue)
                query = query.Where(p => p.DepartureAt < departureTo.Value);   
      
            if (minPrice.HasValue)
                query = query.Where(p => p.PackageRooms.Min(r => r.PricePerPerson) >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.PackageRooms.Min(r => r.PricePerPerson) <= maxPrice.Value);

            return await query
                .OrderBy(p => p.DepartureAt)
                .Select(p => new ClientPackageCardDto
                {
                    Id = p.Id,
                    PackageName = p.PackageName,
                    CoverImageUrl = p.CoverImageUrl,
                    DepartureAt = p.DepartureAt,
                    ReturnAt = p.ReturnAt,
                    LowestPrice = p.PackageRooms.Min(r => r.PricePerPerson),
                    AvailableSpots = p.AvailableSpots,
                    HotelNights = p.PackageHotels.Where(h => !h.Hotel.IsDeleted).Sum(h => h.Nights),
                    TripNights = EF.Functions.DateDiffDay(p.DepartureAt.Date, p.ReturnAt.Date),
                    DepartureAirport = p.DepartureAirport,
                    Stays = p.PackageHotels
                .Where(h => !h.Hotel.IsDeleted)
                .OrderBy(h => h.StayOrder)
                .Select(h => new ClientPackageStayDto
                 {
                    CityName = h.Hotel.Location.City.CityName,
                    HotelName = h.Hotel.HotelName,
                    Stars = h.Hotel.Stars,
                    Nights = h.Nights
                 })
                 .ToList()

                })
                .ToListAsync(cancellationToken);
        }

        public async Task<Package?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Include(p => p.PackageRooms)
                .Include(p => p.PackageHotels)
                .Include(p => p.PackageServices)
                .Include(p => p.PackageActivities)
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        }

        public async Task<PackageDetailsDto?> GetDetailsAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbSet
                .Where(p => p.Id == id)
                .Select(p => new PackageDetailsDto
                {
                    Id = p.Id,
                    PackageName = p.PackageName,
                    Description = p.Description,
                    CoverImageUrl = p.CoverImageUrl,
                    DepartureAt = p.DepartureAt,
                    ReturnAt = p.ReturnAt,
                    AirlineName = p.AirlineName,
                    DepartureFlightNumber = p.DepartureFlightNumber,
                    ReturnFlightNumber = p.ReturnFlightNumber,
                    DepartureAirport = p.DepartureAirport,
                    ArrivalAirport = p.ArrivalAirport,
                    TransitAirport = p.TransitAirport,
                    MaxPassenger = p.MaxPassenger,
                    AvailableSpots = p.AvailableSpots,
                    BaggageAllowance = p.BaggageAllowance,
                    InfantPrice = p.InfantPrice,
                    // Same count as GetListAsync and ValidateAsync. If you change one, change the others.
                    TripNights = EF.Functions.DateDiffDay(p.DepartureAt.Date, p.ReturnAt.Date),
                    Hotels = p.PackageHotels
                        .OrderBy(h => h.StayOrder)
                        .Select(h => new PackageDetailsHotelDto
                        {
                            HotelName = h.Hotel.HotelName,
                            Stars = h.Hotel.Stars,
                            CityName = h.Hotel.Location.City.CityName,
                            Nights = h.Nights,
                            StayOrder = h.StayOrder
                        })
                        .ToList(),
                    Rooms = p.PackageRooms
                        .Select(r => new PackageRoomDto { RoomType = r.RoomType, PricePerPerson = r.PricePerPerson })
                        .ToList(),
                    ServiceNames = p.PackageServices
                        .Select(s => s.Service.ServiceName)
                        .OrderBy(name => name)
                        .ToList(),
                    Activities = p.PackageActivities
                        .OrderBy(a => a.Activity.ActivityName)
                        .Select(a => new PackageDetailsActivityDto
                        {
                            ActivityName = a.Activity.ActivityName,
                            CityName = a.Activity.Location.City.CityName
                        })
                        .ToList()
                })
                .AsSplitQuery()
                .FirstOrDefaultAsync(cancellationToken);
        }

        public async Task<bool> HasBookingsAsync(int packageId, CancellationToken cancellationToken = default)
        {
            return await _dbContext.Set<Booking>()
                .AnyAsync(b => b.PackageId == packageId, cancellationToken);
        }

        // Check and change in one statement SQL Server counts from the seats that are free at this moment, not from what we loaded earlier.
        public async Task<bool> ChangeCapacityAsync(int packageId, int newCapacity, CancellationToken cancellationToken = default)
        {
            var updated = await _dbSet
                .Where(p => p.Id == packageId
                         && p.AvailableSpots + newCapacity - p.MaxPassenger >= 0)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(p => p.AvailableSpots, p => p.AvailableSpots + newCapacity - p.MaxPassenger)
                    .SetProperty(p => p.MaxPassenger, newCapacity),
                    cancellationToken);

            return updated == 1;
        }

        public async Task<bool> AllExistAsync<TEntity>(IReadOnlyCollection<int> ids, CancellationToken cancellationToken = default)
            where TEntity : class, IEntity<int>
        {
            if (ids.Count == 0)
                return true;

            var distinctIds = ids.Distinct().ToList();
            var found = await _dbContext.Set<TEntity>()
                .CountAsync(e => distinctIds.Contains(e.Id), cancellationToken);

            return found == distinctIds.Count;
        }

        public void RemoveLinks<TLink>(IEnumerable<TLink> links) where TLink : BaseEntity
        {
            _dbContext.Set<TLink>().RemoveRange(links.ToList());
        }

        public void DeleteWithDetails(Package package)
        {
            RemoveLinks(package.PackageRooms);
            RemoveLinks(package.PackageHotels);
            RemoveLinks(package.PackageServices);
            RemoveLinks(package.PackageActivities);
            _dbSet.Remove(package);
        }
    }
}