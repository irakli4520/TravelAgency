using TravelAgency.Entities;
using TravelAgency.Repositories;

namespace TravelAgency.App;

public class Program
{
    public static void Main(string[] args)
    {
        // var builder = WebApplication.CreateBuilder(args);
        //
        // // Add services to the container.
        // builder.Services.AddAuthorization();
        //
        // // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        // builder.Services.AddOpenApi();
        //
        // var app = builder.Build();
        //
        // // Configure the HTTP request pipeline.
        // if (app.Environment.IsDevelopment())
        // {
        //     app.MapOpenApi();
        // }
        //
        // app.UseHttpsRedirection();
        //
        // app.UseAuthorization();
        //
        // var summaries = new[]
        // {
        //     "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        // };
        //
        // app.MapGet("/weatherforecast", (HttpContext httpContext) =>
        //     {
        //         var forecast = Enumerable.Range(1, 5).Select(index =>
        //                 new WeatherForecast
        //                 {
        //                     Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //                     TemperatureC = Random.Shared.Next(-20, 55),
        //                     Summary = summaries[Random.Shared.Next(summaries.Length)]
        //                 })
        //             .ToArray();
        //         return forecast;
        //     })
        //     .WithName("GetWeatherForecast");
        //
        // app.Run();
        
        using var db = new TravelAgencyDbContext();
        
        // COUNTRY
        var country = new Countries
        {
            Country = "Georgia"
        };

        db.Countries.Add(country);
        db.SaveChanges();

        // CITIES
        var tbilisi = new Cities
        {
            City = "Tbilisi",
            Country = country
        };

        var batumi = new Cities
        {
            City = "Batumi",
            Country = country
        };

        db.Cities.AddRange(tbilisi, batumi);
        db.SaveChanges();

        // HOTELS
        db.Hotels.AddRange(
            new Hotels
            {
                Name = "Hilton Tbilisi",
                City = tbilisi,
                Stars = 5,
                PricePerDay = 250m,
                IsFoodIncluded = true,
                ExtraOptions = "Pool, Wi-Fi"
            },
            new Hotels
            {
                Name = "Batumi Hotel",
                City = batumi,
                Stars = 4,
                PricePerDay = 150m,
                IsFoodIncluded = false,
                ExtraOptions = "Wi-Fi"
            }
        );

        // TOURISTS
        db.Tourists.AddRange(
            new Tourists
            {
                PersonalId = "12345678901",
                FirstName = "John",
                LastName = "Smith",
                BirthDate = new DateTime(1995, 5, 10),
                PhoneNumber = "+995555123456"
            },
            new Tourists
            {
                PersonalId = "98765432109",
                FirstName = "Anna",
                LastName = "Brown",
                BirthDate = new DateTime(2000, 8, 15),
                PhoneNumber = "+995555654321"
            }
        );

        // TOURS
        var tour = new Tours
        {
            Name = "Georgia Tour",
            Start = new DateTime(2027, 6, 1),
            End = new DateTime(2027, 6, 10),
            TotalPrice = 1200m
        };

        db.Tours.Add(tour);

        db.SaveChanges();

        // CITY TOURS
        db.CityTours.AddRange(
            new CityTours
            {
                City = tbilisi,
                Tour = tour,
                Duration = 5
            },
            new CityTours
            {
                City = batumi,
                Tour = tour,
                Duration = 5
            }
        );

        db.SaveChanges();
    }
}