using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;
namespace TravelAgency.Tests;

[TestFixture]
public class TourRepositoryTests : RepositoryTestBase
{
    [Test]
    
    public void GetById_ExistingTour_ReturnsTour()
    {
        // Arrange
        var expected = DbContext.Tours.First();

        // Act
        var actual = UnitOfWork.TourRepository.GetById(expected.TourId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
        Assert.That(actual.TourName, Is.EqualTo(expected.TourName));
    }
    
    [Test]
    public void GetById_NonExistingTour_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_TourExist_ReturnsAllTour()
    {
        // Arrange
        var expected = DbContext.Tours.ToList();

        // Act
        var actual = UnitOfWork.TourRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(t => t.TourId),
            Is.EquivalentTo(expected.Select(t => t.TourId)));
    }
    
    [Test]
    public void Add_AddsTour()
    {
        // Arrange
        var tour = new Tour
        {
            TourName = "New Tour",
            TourCode = "678"
            
        };

        // Act
        UnitOfWork.TourRepository.Add(tour);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tours
            .FirstOrDefault(t => t.TourName == "New Tour");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourName, Is.EqualTo(tour.TourName));
    }
    
    
    [Test]
    public void Add_NullTour_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TourRepository.Add(null!));
    }
    
    [Test]
    public void Update_UpdatesTour()
    {
        // Arrange
        var expected = DbContext.Tours.First();

        expected.TourName = "Updated Tour";

        // Act
        UnitOfWork.TourRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tours
            .FirstOrDefault(t => t.TourId == expected.TourId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
        Assert.That(actual.TourName, Is.EqualTo("Updated Tour"));
    }
    
    [Test]
    public void Update_NullTour_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TourRepository.Update(null!));
    }
    
    [Test]
    public void Delete_DeletesTour()
    {
        // Arrange
        var expected = DbContext.Tours.First();
        var tourId = expected.TourId;

        // Act
        UnitOfWork.TourRepository.Delete(tourId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tours.AsNoTracking()
            .First(t => t.TourId == tourId);

        Assert.That(actual.IsActive, Is.False);
    }
    
    [Test]
    public void Delete_NonExistingTour_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourRepository.Delete(nonExistingId));
    }
}