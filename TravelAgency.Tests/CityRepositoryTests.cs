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
        var actual = UnitOfWork.CityRepository.GetById(expected.Id);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.CityName, Is.EqualTo(expected.CityName));
    }

    [Test]
    public void GetById_NonExistingCity_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CityRepository.GetById(nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllCities()
    {
        // Arrange
        var expectedCount = DbContext.Cities.Count();

        // Act
        var citiesCount = UnitOfWork.CityRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(citiesCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidCity_AddsCity()
    {
        // Arrange
        var city = new City
        {
            CountryId = 1,
            CityName = "TestCity"
        };

        // Act
        UnitOfWork.CityRepository.Add(city);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Cities
            .FirstOrDefault(c => c.CityName == "TestCity");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityName, Is.EqualTo("TestCity"));
    }

    [Test]
    public void Add_NullCity_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.CityRepository.Add(null!));
    }

    [Test]
    public void AddRange_ValidCities_AddsAllCities()
    {
        // Arrange
        var cities = new List<City>
        {
            new() { CountryId = 1, CityName = "TestCity1" },
            new() { CountryId = 1, CityName = "TestCity2" }
        };

        // Act
        UnitOfWork.CityRepository.AddRange(cities);
        UnitOfWork.SaveChanges();

        // Assert
        Assert.That(
            DbContext.Cities.Count(c =>
                c.CityName == "TestCity1" ||
                c.CityName == "TestCity2"),
            Is.EqualTo(2));
    }

    [Test]
    public void Update_ExistingCity_UpdatesCity()
    {
        // Arrange
        var city = DbContext.Cities.First();
        const string updatedName = "Updated City";

        // Act
        city.CityName = updatedName;

        UnitOfWork.CityRepository.Update(city);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Cities.Find(city.Id);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CityName, Is.EqualTo(updatedName));
    }

    [Test]
    public void Update_NullCity_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.CityRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingCity_DeletesCity()
    {
        // Act
        UnitOfWork.CityRepository.Delete(2);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Cities.Find(2);

        Assert.That(actual, Is.Null);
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
