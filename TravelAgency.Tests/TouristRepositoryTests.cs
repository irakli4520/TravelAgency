using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;
namespace TravelAgency.Tests;

[TestFixture]
public class TouristRepositoryTests : RepositoryTestBase
{
    [Test]
    
    public void GetById_ExistingTourist_ReturnsTourist()
    {
        // Arrange
        var expected = DbContext.Tourists.First();

        // Act
        var actual = UnitOfWork.TouristRepository.GetById(expected.TouristId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TouristId, Is.EqualTo(expected.TouristId));
        Assert.That(actual.TouristName, Is.EqualTo(expected.TouristName));
    }
    
    [Test]
    public void GetById_NonExistingTourist_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_TouristExist_ReturnsAllTourist()
    {
        // Arrange
        var expected = DbContext.Tourists.ToList();

        // Act
        var actual = UnitOfWork.TouristRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(t => t.TouristId),
            Is.EquivalentTo(expected.Select(t => t.TouristId)));
    }
    
    [Test]
    public void Add_AddsTourist()
    {
        // Arrange
        var tourist = new Tourist
        {
            TouristName = "New Tourist",
            TouristLastName = "Pkhakadze",
            PersonalNumber = "56789823101",
            PhoneNumber = "578988774"
        };

        // Act
        UnitOfWork.TouristRepository.Add(tourist);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourists
            .FirstOrDefault(t => t.TouristName == "New Tourist");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TouristName, Is.EqualTo(tourist.TouristName));
    }
    
    
    [Test]
    public void Add_NullTourist_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TouristRepository.Add(null!));
    }
    
    [Test]
    public void Update_UpdatesTourist()
    {
        // Arrange
        var expected = DbContext.Tourists.First();

        expected.TouristName = "Updated Tourist";

        // Act
        UnitOfWork.TouristRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourists
            .FirstOrDefault(t => t.TouristId == expected.TouristId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TouristId, Is.EqualTo(expected.TouristId));
        Assert.That(actual.TouristName, Is.EqualTo("Updated Tourist"));
    }
    
    [Test]
    public void Update_NullTourist_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TouristRepository.Update(null!));
    }
    
    [Test]
    public void Delete_DeletesTourist()
    {
        // Arrange
        var expected = DbContext.Tourists.First();
        var touristId = expected.TouristId;

        // Act
        UnitOfWork.TouristRepository.Delete(touristId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourists.AsNoTracking()
            .First(t => t.TouristId == touristId);

        Assert.That(actual.IsActive, Is.False);
    }
    
    [Test]
    public void Delete_NonExistingTourist_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristRepository.Delete(nonExistingId));
    }
}