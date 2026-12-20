using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;
using TravelAgency.Repositories;

namespace TravelAgency.Tests;

public static class DatabaseHelper
{
    public static void ClearDatabase(TravelAgencyDbContext dbContext)
    {
        dbContext.TouristTours.RemoveRange(dbContext.TouristTours);
        dbContext.TourCities.RemoveRange(dbContext.TourCities);
        dbContext.HotelExtraServices.RemoveRange(dbContext.HotelExtraServices);
        dbContext.Hotels.RemoveRange(dbContext.Hotels);
        dbContext.ExtraServices.RemoveRange(dbContext.ExtraServices);
        dbContext.Tourists.RemoveRange(dbContext.Tourists);
        dbContext.Tours.RemoveRange(dbContext.Tours);
        dbContext.Cities.RemoveRange(dbContext.Cities);
        dbContext.Countries.RemoveRange(dbContext.Countries);

        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Countries', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Cities', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Tours', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Hotels', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Tourists', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('ExtraServices', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('HotelExtraServices', RESEED, 0)");

        dbContext.SaveChanges();
    }


    public static void SeedDatabase(TravelAgencyDbContext dbContext)
    {
        // Countries
        var italy = new Country
        {
            Name = "Italy",
            IsActive = true
        };

        var france = new Country
        {
            Name = "France",
            IsActive = true
        };

        var spain = new Country
        {
            Name = "Spain",
            IsActive = true
        };

        dbContext.Countries.AddRange(italy, france, spain);

        // Cities
        var rome = new City
        {
            Name = "Rome",
            Country = italy,
            IsActive = true
        };

        var paris = new City
        {
            Name = "Paris",
            Country = france,
            IsActive = true
        };

        var barcelona = new City
        {
            Name = "Barcelona",
            Country = spain,
            IsActive = true
        };

        dbContext.Cities.AddRange(rome, paris, barcelona);

        // Hotels
        var romeHotel = new Hotel
        {
            Name = "Grand Hotel Roma",
            City = rome,
            Stars = 5,
            PricePerDay = 250,
            IsFoodIncluded = true,
            ExtraOptions = "Pool, Spa",
            IsActive = true
        };

        var parisHotel = new Hotel
        {
            Name = "Paris Hotel",
            City = paris,
            Stars = 4,
            PricePerDay = 180,
            IsFoodIncluded = false,
            ExtraOptions = "Gym",
            IsActive = true
        };

        var barcelonaHotel = new Hotel
        {
            Name = "Barcelona Beach",
            City = barcelona,
            Stars = 5,
            PricePerDay = 220,
            IsFoodIncluded = true,
            ExtraOptions = "Beach, Pool",
            IsActive = true
        };

        dbContext.Hotels.AddRange(romeHotel, parisHotel, barcelonaHotel);

        // ExtraServices
        var spa = new ExtraService
        {
            ServiceName = "Spa",
            Description = "Relaxing spa treatments",
            IsActive = true
        };

        var gym = new ExtraService
        {
            ServiceName = "Gym",
            Description = "Access to fitness facilities",
            IsActive = true
        };

        var airportTransfer = new ExtraService
        {
            ServiceName = "Airport Transfer",
            Description = "Transfer from and to the airport",
            IsActive = true
        };

        var swimmingPool = new ExtraService
        {
            ServiceName = "Swimming Pool",
            Description = "Access to the swimming pool",
            IsActive = true
        };

        dbContext.ExtraServices.AddRange(
            spa,
            gym,
            airportTransfer,
            swimmingPool
        );

        // HotelExtraServices
        dbContext.HotelExtraServices.AddRange(
            new HotelExtraService
            {
                Hotel = romeHotel,
                ExtraService = spa,
                Price = 30,
                IsAvailable = true
            },
            new HotelExtraService
            {
                Hotel = romeHotel,
                ExtraService = swimmingPool,
                Price = 0,
                IsAvailable = true
            },
            new HotelExtraService
            {
                Hotel = parisHotel,
                ExtraService = gym,
                Price = 15,
                IsAvailable = true
            },
            new HotelExtraService
            {
                Hotel = parisHotel,
                ExtraService = airportTransfer,
                Price = 40,
                IsAvailable = true
            },
            new HotelExtraService
            {
                Hotel = barcelonaHotel,
                ExtraService = swimmingPool,
                Price = 0,
                IsAvailable = true
            },
            new HotelExtraService
            {
                Hotel = barcelonaHotel,
                ExtraService = airportTransfer,
                Price = 35,
                IsAvailable = true
            }
        );

        // Tours
        var italyTour = new Tour
        {
            TourName = "Italy Tour",
            TourCode = "IT001",
            TotalPrice = 1500,
            MaxParticipants = 20,
            StartDate = new DateTime(2026, 2, 1),
            EndDate = new DateTime(2026, 2, 6),
            IsActive = true
        };

        var franceTour = new Tour
        {
            TourName = "France Tour",
            TourCode = "FR001",
            TotalPrice = 2000,
            MaxParticipants = 15,
            StartDate = new DateTime(2026, 3, 1),
            EndDate = new DateTime(2026, 3, 8),
            IsActive = true
        };

        var spainTour = new Tour
        {
            TourName = "Spain Tour",
            TourCode = "SP001",
            TotalPrice = 1200,
            MaxParticipants = 25,
            StartDate = new DateTime(2026, 4, 1),
            EndDate = new DateTime(2026, 4, 5),
            IsActive = true
        };

        dbContext.Tours.AddRange(
            italyTour,
            franceTour,
            spainTour
        );

        // TourCities
        dbContext.TourCities.AddRange(
            new TourCity
            {
                Tour = italyTour,
                City = rome,
                Hotel = romeHotel,
                Days = 5,
                StartDate = new DateTime(2026, 2, 1),
                EndDate = new DateTime(2026, 2, 6),
                VisitOrder = 1
            },
            new TourCity
            {
                Tour = franceTour,
                City = paris,
                Hotel = parisHotel,
                Days = 7,
                StartDate = new DateTime(2026, 3, 1),
                EndDate = new DateTime(2026, 3, 8),
                VisitOrder = 1
            },
            new TourCity
            {
                Tour = spainTour,
                City = barcelona,
                Hotel = barcelonaHotel,
                Days = 4,
                StartDate = new DateTime(2026, 4, 1),
                EndDate = new DateTime(2026, 4, 5),
                VisitOrder = 1
            }
        );

        // Tourists
        var tourist1 = new Tourist
        {
            PersonalId = "P100001",
            FirstName = "John",
            LastName = "Smith",
            BirthDate = new DateTime(1990, 5, 15),
            PhoneNumber = "+39000111111",
            IsActive = true
        };

        var tourist2 = new Tourist
        {
            PersonalId = "P100002",
            FirstName = "Anna",
            LastName = "Brown",
            BirthDate = new DateTime(1995, 8, 20),
            PhoneNumber = "+33000222222",
            IsActive = true
        };

        var tourist3 = new Tourist
        {
            PersonalId = "P100003",
            FirstName = "David",
            LastName = "Wilson",
            BirthDate = new DateTime(1988, 3, 10),
            PhoneNumber = "+34000333333",
            IsActive = true
        };

        dbContext.Tourists.AddRange(
            tourist1,
            tourist2,
            tourist3
        );

        // TouristTours
        dbContext.TouristTours.AddRange(
            new TouristTour
            {
                Tourist = tourist3,
                Tour = franceTour,
                BookingDate = new DateTime(2026, 1, 10),
                StartTour = new DateTime(2026, 3, 1),
                EndTour = new DateTime(2026, 3, 8)
            },
            new TouristTour
            {
                Tourist = tourist2,
                Tour = franceTour,
                BookingDate = new DateTime(2026, 1, 15),
                StartTour = new DateTime(2026, 3, 1),
                EndTour = new DateTime(2026, 3, 8)
            },
            new TouristTour
            {
                Tourist = tourist3,
                Tour = spainTour,
                BookingDate = new DateTime(2026, 1, 20),
                StartTour = new DateTime(2026, 4, 1),
                EndTour = new DateTime(2026, 4, 5)
            }
        );

        dbContext.SaveChanges();
    }
}