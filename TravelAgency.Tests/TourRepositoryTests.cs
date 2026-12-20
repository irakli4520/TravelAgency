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
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TourRepository.GetById(nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllTours()
    {
        // Arrange
        var expectedCount = DbContext.Tours.Count();

        // Act
        var toursCount = UnitOfWork.TourRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(toursCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidTour_AddsTour()
    {
        // Arrange
        var tour = new Tour
        {
            TourName = "Test",
            TotalPrice = 100
        };

        // Act
        UnitOfWork.TourRepository.Add(tour);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tours
            .FirstOrDefault(c => c.TourName == "Test");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourName, Is.EqualTo("Test"));
    }

    [Test]
    public void Add_NullTour_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TourRepository.Add(null!));
    }

    [Test]
    public void AddRange_ValidTours_AddsAllTours()
    {
        // Arrange
        var tours = new List<Tour>
        {
            new() { TourName = "Test1", TotalPrice = 100 },
            new() { TourName = "Test2", TotalPrice = 100 }
        };

        // Act
        UnitOfWork.TourRepository.AddRange(tours);
        UnitOfWork.SaveChanges();

        // Assert
        Assert.That(
            DbContext.Tours.Count(c =>
                c.TourName == "Test1" ||
                c.TourName == "Test2"),
            Is.EqualTo(2));
    }

    [Test]
    public void Update_ExistingTour_UpdatesTour()
    {
        // Arrange
        var tour = DbContext.Tours.First();
        const string updatedName = "Updated Tour";

        // Act
        tour.TourName = updatedName;

        UnitOfWork.TourRepository.Update(tour);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tours.Find(tour.TourId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourName, Is.EqualTo(updatedName));
    }

    [Test]
    public void Update_NullTour_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TourRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingTour_DeletesTour()
    {
        // Act
        UnitOfWork.TourRepository.Delete(2);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tours.Find(2);

        Assert.That(actual, Is.Null);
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