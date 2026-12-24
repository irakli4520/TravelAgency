
using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;
using TravelAgency.Repositories;

namespace TravelAgency.Tests;

public class Dbseeder
{
    private readonly TravelAgencyDbContext _context;

    public Dbseeder(TravelAgencyDbContext context)
    {
        _context = context;
    }

    // CLEAR DATABASE
    public void ClearDatabase()
    {
        _context.Set<HotelExtraService>().RemoveRange(
            _context.Set<HotelExtraService>().IgnoreQueryFilters().ToList());

        _context.Set<TouristTour>().RemoveRange(
            _context.Set<TouristTour>().IgnoreQueryFilters().ToList());

        _context.Set<TourCity>().RemoveRange(
            _context.Set<TourCity>().IgnoreQueryFilters().ToList());

        _context.Set<Hotel>().RemoveRange(
            _context.Set<Hotel>().IgnoreQueryFilters().ToList());

        _context.Set<Tour>().RemoveRange(
            _context.Set<Tour>().IgnoreQueryFilters().ToList());

        _context.Set<Tourist>().RemoveRange(
            _context.Set<Tourist>().IgnoreQueryFilters().ToList());

        _context.Set<City>().RemoveRange(
            _context.Set<City>().IgnoreQueryFilters().ToList());

        _context.Set<ExtraService>().RemoveRange(
            _context.Set<ExtraService>().IgnoreQueryFilters().ToList());

        _context.Set<Country>().RemoveRange(
            _context.Set<Country>().IgnoreQueryFilters().ToList());

        _context.SaveChanges();

        // Reset Identity
        _context.Database.ExecuteSqlRaw(
            "DBCC CHECKIDENT ('Countries', RESEED, 0)");

        _context.Database.ExecuteSqlRaw(
            "DBCC CHECKIDENT ('Cities', RESEED, 0)");

        _context.Database.ExecuteSqlRaw(
            "DBCC CHECKIDENT ('Tours', RESEED, 0)");

        _context.Database.ExecuteSqlRaw(
            "DBCC CHECKIDENT ('Hotels', RESEED, 0)");

        _context.Database.ExecuteSqlRaw(
            "DBCC CHECKIDENT ('Tourists', RESEED, 0)");

        _context.Database.ExecuteSqlRaw(
            "DBCC CHECKIDENT ('ExtraServices', RESEED, 0)");
    }

    // SEED DATABASE
    public void SeedDatabase()
    {
        ClearDatabase();

        // 1. Countries
        var countries = new List<Country>
        {
            new()
            {
                CountryName = "Georgia",
                IsActive = true
            },
            new()
            {
                CountryName = "Italy",
                IsActive = true
            },
            new()
            {
                CountryName = "France",
                IsActive = true
            }
        };

        _context.Set<Country>().AddRange(countries);
        _context.SaveChanges();

        // 2. Cities
        var cities = new List<City>
        {
            new()
            {
                CityName = "Tbilisi",
                CountryId = countries[0].CountryId,
                IsActive = true
            },
            new()
            {
                CityName = "Rome",
                CountryId = countries[1].CountryId,
                IsActive = true
            },
            new()
            {
                CityName = "Paris",
                CountryId = countries[2].CountryId,
                IsActive = true
            }
        };

        _context.Set<City>().AddRange(cities);
        _context.SaveChanges();

        // 3. Extra Services
        var extraServices = new List<ExtraService>
        {
            new()
            {
                ServiceName = "Swimming Pool",
                Description = "Access to swimming pool",
                IsActive = true
            },
            new()
            {
                ServiceName = "Spa",
                Description = "Spa and wellness service",
                IsActive = true
            },
            new()
            {
                ServiceName = "Airport Transfer",
                Description = "Transfer from airport to hotel",
                IsActive = true
            }
        };

        _context.Set<ExtraService>().AddRange(extraServices);
        _context.SaveChanges();

        // 4. Hotels
        var hotels = new List<Hotel>
        {
            new()
            {
                HotelName = "Tbilisi Hotel",
                Rating = 4,
                PricePerDay = 150,
                IncludesFood = true,
                CityId = cities[0].CityId,
                IsActive = true
            },
            new()
            {
                HotelName = "Rome Palace",
                Rating = 5,
                PricePerDay = 250,
                IncludesFood = false,
                CityId = cities[1].CityId,
                IsActive = true
            },
            new()
            {
                HotelName = "Paris Grand Hotel",
                Rating = 4,
                PricePerDay = 180,
                IncludesFood = true,
                CityId = cities[2].CityId,
                IsActive = true
            }
        };

        _context.Set<Hotel>().AddRange(hotels);
        _context.SaveChanges();

        // 5. Tourists
        var tourists = new List<Tourist>
        {
            new()
            {
                TouristName = "John",
                TouristLastName = "Smith",
                PersonalNumber = "12345678901",
                DateOfBirth = new DateTime(1995, 5, 10),
                PhoneNumber = "555111222",
                IsActive = true
            },
            new()
            {
                TouristName = "Anna",
                TouristLastName = "Brown",
                PersonalNumber = "12345678902",
                DateOfBirth = new DateTime(1998, 8, 15),
                PhoneNumber = "555333444",
                IsActive = true
            },
            new()
            {
                TouristName = "David",
                TouristLastName = "Wilson",
                PersonalNumber = "12345678903",
                DateOfBirth = new DateTime(1990, 3, 20),
                PhoneNumber = "555777888",
                IsActive = true
            }
        };

        _context.Set<Tourist>().AddRange(tourists);
        _context.SaveChanges();

        // 6. Tours
        var tours = new List<Tour>
        {
            new()
            {
                TourName = "Georgia Tour",
                TourCode = "GEO001",
                TotalPrice = 1200,
                MaxParticipants = 20,
                StartDate = new DateTime(2027, 5, 1),
                EndDate = new DateTime(2027, 5, 10),
                IsActive = true
            },
            new()
            {
                TourName = "Italy Tour",
                TourCode = "ITA001",
                TotalPrice = 2000,
                MaxParticipants = 15,
                StartDate = new DateTime(2027, 6, 1),
                EndDate = new DateTime(2027, 6, 10),
                IsActive = true
            },
            new()
            {
                TourName = "France Tour",
                TourCode = "FRA001",
                TotalPrice = 1800,
                MaxParticipants = 25,
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 7, 10),
                IsActive = true
            }
        };

        _context.Set<Tour>().AddRange(tours);
        _context.SaveChanges();

        // 7. TourCity
        var tourCities = new List<TourCity>
        {
            new()
            {
                Tour = tours[0],
                City = cities[0],
                Days = 3,
                StartDate = new DateTime(2027, 5, 1),
                EndDate = new DateTime(2027, 5, 4),
                VisitOrder = 1
            },
            new()
            {
                Tour = tours[1],
                City = cities[1],
                Days = 4,
                StartDate = new DateTime(2027, 6, 1),
                EndDate = new DateTime(2027, 6, 5),
                VisitOrder = 1
            },
            new()
            {
                Tour = tours[2],
                City = cities[2],
                Days = 5,
                StartDate = new DateTime(2027, 7, 1),
                EndDate = new DateTime(2027, 7, 6),
                VisitOrder = 1
            }
        };

        _context.Set<TourCity>().AddRange(tourCities);
        _context.SaveChanges();

        // 8. TouristTour
        var touristTours = new List<TouristTour>
        {
            new()
            {
                TouristId = tourists[0].TouristId,
                TourId = tours[0].TourId,
                DepartureDate = new DateTime(2027, 5, 1),
                ArrivalDate = new DateTime(2027, 5, 10)
            },
            new()
            {
                TouristId = tourists[1].TouristId,
                TourId = tours[1].TourId,
                DepartureDate = new DateTime(2027, 6, 1),
                ArrivalDate = new DateTime(2027, 6, 10)
            },
            new()
            {
                TouristId = tourists[2].TouristId,
                TourId = tours[2].TourId,
                DepartureDate = new DateTime(2027, 7, 1),
                ArrivalDate = new DateTime(2027, 7, 10)
            }
        };

        _context.Set<TouristTour>().AddRange(touristTours);
        _context.SaveChanges();

        // 9. HotelExtraService
        var hotelExtraServices = new List<HotelExtraService>
        {
            new()
            {
                HotelId = hotels[0].HotelId,
                ExtraServiceId = extraServices[0].Id,
                Price = 30,
                IsAvailable = true
            },
            new()
            {
                HotelId = hotels[1].HotelId,
                ExtraServiceId = extraServices[1].Id,
                Price = 50,
                IsAvailable = true
            },
            new()
            {
                HotelId = hotels[2].HotelId,
                ExtraServiceId = extraServices[2].Id,
                Price = 40,
                IsAvailable = true
            }
        };

        _context.Set<HotelExtraService>().AddRange(hotelExtraServices);
        _context.SaveChanges();
    }
}