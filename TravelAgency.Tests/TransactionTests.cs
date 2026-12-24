using TravelAgency.Entities;

namespace TravelAgency.Tests;

public class TransactionTests : RepositoryTestBase
{
    [Test]
    public void CommitTest_ShouldCommitValidData()
    {
        // Arrange
        var repository = UnitOfWork.CountryRepository;
        var country = new Country
        {
            CountryName = "Test Country " + Guid.NewGuid(),
        };
        Assert.DoesNotThrow(() => UnitOfWork.BeginTransaction());

        // Act
        repository.Add(country);
        UnitOfWork.SaveChanges();
        Assert.DoesNotThrow(() => UnitOfWork.Commit());

        var insertedCountry = repository.GetById(country.CountryId);

        // Assert
        Assert.That(country.CountryId, Is.GreaterThan(0), "Insert should return a positive ID.");
        Assert.That(insertedCountry, Is.Not.Null, "Inserted country should not be null.");
        Assert.That(insertedCountry!.CountryName, Is.EqualTo(country.CountryName), "CountryName should match.");
    }

    [Test]
    public void RollbackTest_ShouldRollbackData()
    {
        // Arrange
        var repository = UnitOfWork.CountryRepository;
        var country = new Country
        {
            CountryName = "Test Country " + Guid.NewGuid()
        };
        UnitOfWork.BeginTransaction();

        // Act
        repository.Add(country);
        UnitOfWork.Rollback();

        // Assert
        Assert.Throws<KeyNotFoundException>(() => repository.GetById(country.CountryId));
    }
    
    [Test]
    public void Commit_ShouldCommitMultipleOperations()
    {
        // Arrange
        var countryRepository = UnitOfWork.CountryRepository;
        var cityRepository = UnitOfWork.CityRepository;

        var country = new Country
        {
            CountryName = "Country " + Guid.NewGuid()
        };

        var city = new City
        {
            CountryId = 1,
            CityName = "New City" + Guid.NewGuid(),
            IsActive = true
            
        };
        
        UnitOfWork.BeginTransaction();

        // Act
        countryRepository.Add(country);
        cityRepository.Add(city);
        UnitOfWork.SaveChanges();

        UnitOfWork.Commit();

        var insertedCountry = countryRepository.GetById(country.CountryId);
        var insertedCity = cityRepository.GetById(city.CityId);

        // Assert
        Assert.That(country.CountryId, Is.GreaterThan(0), "Insert should return a positive ID.");
        Assert.That(insertedCountry, Is.Not.Null, "Inserted country should not be null.");
        Assert.That(insertedCountry!.CountryName, Is.EqualTo(country.CountryName), "CountryName should match.");
        Assert.That(city.CityId, Is.GreaterThan(0), "Insert should return a positive ID.");
        Assert.That(insertedCity, Is.Not.Null, "Inserted product should not be null.");
        Assert.That(insertedCity.CityName, Is.EqualTo(city.CityName), "CityName should match.");
        
    }

    [Test]
    public void Rollback_ShouldRollbackMultipleOperations()
    {
        // Arrange
        var countryRepository = UnitOfWork.CountryRepository;
        var cityRepository = UnitOfWork.CityRepository;

        var country = new Country
        {
            CountryName = "Country " + Guid.NewGuid(),
        };

        var city = new City
        {
            CountryId = 1,
            CityName = "New City" + Guid.NewGuid(),
            IsActive = true
            
        };
        
        UnitOfWork.BeginTransaction();

        // Act
        countryRepository.Add(country);
        cityRepository.Add(city);
        

        UnitOfWork.Rollback();

        // Assert
        Assert.Multiple(() =>
        {
            Assert.Throws<KeyNotFoundException>(() => countryRepository.GetById(country.CountryId));
            Assert.Throws<KeyNotFoundException>(() => cityRepository.GetById(city.CityId));
        });
    }
    

    [Test]
    public void BeginTransaction_WhenDisposed_ShouldThrowObjectDisposedException()
    {
        if (UnitOfWork is IDisposable disposable) 
            disposable.Dispose();

        Assert.Throws<ObjectDisposedException>(() =>
            UnitOfWork.BeginTransaction());
    }

    [Test]
    public void Commit_WithoutTransaction_ShouldThrow()
    {

        Assert.Throws<InvalidOperationException>(() =>
            UnitOfWork.Commit());
    }

    [Test]
    public void Rollback_WithoutTransaction_ShouldThrow()
    {

        Assert.Throws<InvalidOperationException>(() =>
            UnitOfWork.Rollback());
    }
}