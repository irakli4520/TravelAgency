using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;
namespace TravelAgency.Tests;

[TestFixture]
public class CountryRepositoryTests : RepositoryTestBase
{
    [Test]
    public void GetById_ExistingCountry_ReturnsCountry()
    {
        // Arrange
        var expected = DbContext.Countries.First();

        // Act
        var actual = UnitOfWork.CountryRepository.GetById(expected.Id);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.CountryName, Is.EqualTo(expected.CountryName));
    }

    [Test]
    public void GetById_NonExistingCountry_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CountryRepository.GetById(nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllCountries()
    {
        // Arrange
        var expectedCount = DbContext.Countries.Count();

        // Act
        var countriesCount = UnitOfWork.CountryRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(countriesCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidCountry_AddsCountry()
    {
        // Arrange
        var country = new Country
        {
            CountryName = "Germany"
        };

        // Act
        UnitOfWork.CountryRepository.Add(country);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Countries
            .FirstOrDefault(c => c.CountryName == "Germany");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CountryName, Is.EqualTo("Germany"));
    }

    [Test]
    public void Add_NullCountry_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.CountryRepository.Add(null!));
    }

    [Test]
    public void AddRange_ValidCountries_AddsAllCountries()
    {
        // Arrange
        var countries = new List<Country>
        {
            new() { CountryName = "TestCountry1" },
            new() { CountryName = "TestCountry2" }
        };

        // Act
        UnitOfWork.CountryRepository.AddRange(countries);
        UnitOfWork.SaveChanges();

        // Assert
        Assert.That(
            DbContext.Countries.Count(c =>
                c.CountryName == "TestCountry1" ||
                c.CountryName == "TestCountry2"),
            Is.EqualTo(2));
    }

    [Test]
    public void Update_ExistingCountry_UpdatesCountry()
    {
        // Arrange
        var country = DbContext.Countries.First();
        const string updatedName = "Updated Country";

        // Act
        country.CountryName = updatedName;

        UnitOfWork.CountryRepository.Update(country);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Countries.Find(country.Id);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.CountryName, Is.EqualTo(updatedName));
    }

    [Test]
    public void Update_NullCountry_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.CountryRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingCountry_DeletesCountry()
    {
        // Arrange
        var country = DbContext.Countries.First();
        var countryId = country.Id;
    
        // Act
        UnitOfWork.CountryRepository.Delete(countryId);
        UnitOfWork.SaveChanges();
    
        // Assert
        var actual = DbContext.Countries.Find(countryId); //todo!!! local changetracker?? from memory?
    
        Assert.That(actual, Is.Null);
        // Assert.Throws<KeyNotFoundException>(() =>
        //     UnitOfWork.CountryRepository.GetById(countryId));
    }

    [Test]
    public void Delete_NonExistingCountry_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.CountryRepository.Delete(nonExistingId));
    }
}