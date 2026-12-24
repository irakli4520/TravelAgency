using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;

namespace TravelAgency.Tests;

[TestFixture]
public class CityRepositoryTests : RepositoryTestBase
{
    [Test]
    
    public void GetById_ExistingCity_ReturnsCity()
    {
        // Arrange
        var expected = DbContext.Cities.First();

        // Act
        var actual = UnitOfWork.CityRepository.GetById(expected.CityId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityId, Is.EqualTo(expected.CityId));
        Assert.That(actual.CityName, Is.EqualTo(expected.CityName));
    }
    
    [Test]
    public void GetById_NonExistingCity_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CityRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_CityExist_ReturnsAllCities()
    {
        // Arrange
        var expected = DbContext.Cities.ToList();

        // Act
        var actual = UnitOfWork.CityRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(c => c.CityId),
            Is.EquivalentTo(expected.Select(c => c.CityId)));
    }
    
    [Test]
    public void Add_AddsCity()
    {
        // Arrange
      
        var city = new City
        {
            CityName = "Kutaisi",
            CountryId = 1,
            IsActive = true
        };

        // Act
        UnitOfWork.CityRepository.Add(city);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Cities
            .FirstOrDefault(c => c.CityName == "Kutaisi");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityName, Is.EqualTo(city.CityName));
    }
    
    [Test]
    public void Add_NullCity_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.CityRepository.Add(null!));
    }
    
    [Test]
    public void Update_UpdatesCity()
    {
        // Arrange
        var expected = DbContext.Cities.First();

        expected.CityName = "Updated City";

        // Act
        UnitOfWork.CityRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Cities
            .FirstOrDefault(c => c.CityId == expected.CityId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityId, Is.EqualTo(expected.CityId));
        Assert.That(actual.CityName, Is.EqualTo("Updated City"));
    }
    
    [Test]
    public void Update_NullCity_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.CityRepository.Update(null!));
    }
    
    [Test]
    public void Delete_DeletesCity()
    {
        // Arrange
        var expected = DbContext.Cities.First();
        var cityId = expected.CityId;

        // Act
        UnitOfWork.CityRepository.Delete(cityId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Cities.AsNoTracking()
            .First(c => c.CityId == cityId);

        Assert.That(actual.IsActive, Is.False);
    }
    
    [Test]
    public void Delete_NonExistingCity_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CityRepository.Delete(nonExistingId));
    }
}