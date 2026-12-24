using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;
namespace TravelAgency.Tests;

[TestFixture]
public class TourCityRepositoryTests : RepositoryTestBase
{
    [Test]
    public void GetById_ExistingTourCity_ReturnsTourCity()
    {
        // Arrange
        var expected = DbContext.TourCities.AsNoTracking().First();

        // Act
        var actual = UnitOfWork.TourCityRepository.GetById(expected.CityId, expected.TourId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityId, Is.EqualTo(expected.CityId));
        Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
    }

    [Test]
    public void GetById_NonExistingTourCity_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourCityRepository.GetById(nonExistingId, nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllTourCities()
    {
        // Arrange
        var expectedCount = DbContext.TourCities.Count();

        // Act
        var tourCitiesCount = UnitOfWork.TourCityRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(tourCitiesCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidTourCity_AddsTourCity()
    {
        // Arrange
        var tourCity = new TourCity
        {
            CityId = 1,
            TourId = 2,
            StartDate = new DateTime(2029, 1, 1),
            EndDate = new DateTime(2030, 1, 1)
        };

        // Act
        UnitOfWork.TourCityRepository.Add(tourCity);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.TourCities
            .FirstOrDefault(c => c.CityId == 1 && c.TourId == 2);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityId, Is.EqualTo(1));
        Assert.That(actual.TourId, Is.EqualTo(2));
    }

    [Test]
    public void Add_NullTourCity_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TourRepository.Add(null!));
    }
    

    [Test]
    public void Update_ExistingTourCity_UpdatesTourCity()
    {
        // Arrange
        var tourCity = DbContext.TourCities.AsNoTracking().First();
        DateTime updatedStartDate = DateTime.Now;
        
    
        // Act
        tourCity.StartDate = updatedStartDate;
    
        UnitOfWork.TourCityRepository.Update(tourCity);
        UnitOfWork.SaveChanges();
    
        // Assert
        var actual = DbContext.TourCities.Find(tourCity.CityId, tourCity.TourId);
    
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.StartDate, Is.EqualTo(updatedStartDate));
    }

    [Test]
    public void Update_NullTourCity_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TourCityRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingTourCity_DeletesTourCity()
    {
        // Act
        UnitOfWork.TourCityRepository.Delete(3, 3);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.TourCities.Find(3, 3);

        Assert.That(actual, Is.Null);
    }

    [Test]
    public void Delete_NonExistingTourCity_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourCityRepository.Delete(nonExistingId, nonExistingId));
    }
}