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
        dbContext.Hotels.RemoveRange(dbContext.Hotels);
        dbContext.Tourists.RemoveRange(dbContext.Tourists);
        dbContext.Tours.RemoveRange(dbContext.Tours);
        dbContext.Cities.RemoveRange(dbContext.Cities);
        dbContext.Countries.RemoveRange(dbContext.Countries);
        
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Countries', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Cities', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Tours', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Hotels', RESEED, 0)");
        dbContext.Database.ExecuteSqlRaw("DBCC CHECKIDENT ('Tourists', RESEED, 0)");

        dbContext.SaveChanges();
    }

    public static void SeedDatabase(TravelAgencyDbContext dbContext)
    {
        // Countries
        var italy = new Country { CountryName = "Italy" };
        var france = new Country { CountryName = "France" };
        var spain = new Country { CountryName = "Spain" };

        dbContext.Countries.AddRange(italy, france, spain);

        // Cities
        var rome = new City { CityName = "Rome", Country = italy };
        var paris = new City { CityName = "Paris", Country = france };
        var barcelona = new City { CityName = "Barcelona", Country = spain };

        dbContext.Cities.AddRange(rome, paris, barcelona);

        // Hotels
        dbContext.Hotels.AddRange(
            new Hotel
            {
                Name = "Grand Hotel Roma",
                City = rome,
                Stars = 5,
                PricePerDay = 250,
                IsFoodIncluded = true,
                ExtraOptions = "Pool, Spa"
            },
            new Hotel
            {
                Name = "Paris Hotel",
                City = paris,
                Stars = 4,
                PricePerDay = 180,
                IsFoodIncluded = false,
                ExtraOptions = "Gym"
            },
            new Hotel
            {
                Name = "Barcelona Beach",
                City = barcelona,
                Stars = 5,
                PricePerDay = 220,
                IsFoodIncluded = true,
                ExtraOptions = "Beach, Pool"
            }
        );

        // Tours
        var italyTour = new Tour
        {
            Name = "Italy Tour",
            TotalPrice = 1500
        };

        var franceTour = new Tour
        {
            Name = "France Tour",
            TotalPrice = 2000
        };

        var spainTour = new Tour
        {
            Name = "Spain Tour",
            TotalPrice = 1200
        };

        dbContext.Tours.AddRange(italyTour, franceTour, spainTour);

        // TourCities
        dbContext.TourCities.AddRange(
            new TourCity
            {
                Tour = italyTour,
                City = paris,
                Duration = 5
            },
            new TourCity
            {
                Tour = franceTour,
                City = paris,
                Duration = 7
            },
            new TourCity
            {
                Tour = spainTour,
                City = barcelona,
                Duration = 4
            }
        );

        // Tourists
        var tourist1 = new Tourist
        {
            PersonalId = "P100001",
            FirstName = "John",
            LastName = "Smith",
            BirthDate = new DateTime(1990, 5, 15),
            PhoneNumber = "+39000111111"
        };

        var tourist2 = new Tourist
        {
            PersonalId = "P100002",
            FirstName = "Anna",
            LastName = "Brown",
            BirthDate = new DateTime(1995, 8, 20),
            PhoneNumber = "+33000222222"
        };

        var tourist3 = new Tourist
        {
            PersonalId = "P100003",
            FirstName = "David",
            LastName = "Wilson",
            BirthDate = new DateTime(1988, 3, 10),
            PhoneNumber = "+34000333333"
        };

        dbContext.Tourists.AddRange(tourist1, tourist2, tourist3);

        // TouristTours
        dbContext.TouristTours.AddRange(
            new TouristTour
            {
                Tourist = tourist3,
                Tour = franceTour,
                BookingDate = new DateTime(2026, 1, 10),
                StartTour = new DateTime(2026, 2, 1),
                EndTour = new DateTime(2026, 2, 6)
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