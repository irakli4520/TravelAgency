using TravelAgency.Entities;
namespace TravelAgency.Tests;

[TestFixture]
public class TouristTourRepositoryTests : RepositoryTestBase
{
    [Test]
    public void GetById_ExistingTouristTour_ReturnsTouristTour()
    {
        // Arrange
        var expected = DbContext.TouristTours.First();

        // Act
        var actual = UnitOfWork.TouristTourRepository.GetById(expected.TourId, expected.TouristId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
        Assert.That(actual.TouristId, Is.EqualTo(expected.TouristId));
        Assert.That(actual.BookingDate, Is.EqualTo(expected.BookingDate));
    }

    [Test]
    public void GetById_NonExistingTouristTour_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristTourRepository.GetById(nonExistingId, nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllTouristTour()
    {
        // Arrange
        var expectedCount = DbContext.TouristTours.Count();

        // Act
        var touristToursCount = UnitOfWork.TouristTourRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(touristToursCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidTouristTour_AddsTouristTour()
    {
        // Arrange
        var touristTour = new TouristTour
        {
            TouristId = 1,
            TourId = 1,
            BookingDate = DateTime.Now,
            StartTour = new DateTime(2029, 1, 1),
            EndTour = new DateTime(2030, 1, 1)
        };

        // Act
        UnitOfWork.TouristTourRepository.Add(touristTour);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.TouristTours
            .FirstOrDefault(c => c.TourId == 1 && c.TouristId == 1);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.StartTour, Is.EqualTo(new DateTime(2029, 1, 1)));
    }

    [Test]
    public void Add_NullTouristTour_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TouristTourRepository.Add(null!));
    }

    [Test]
    public void AddRange_ValidTouristTours_AddsAllTouristTours()
    {
        // Arrange
        var touristTours = new List<TouristTour>
        {
            new() { TouristId = 1, TourId = 3, BookingDate = DateTime.Now, StartTour = new DateTime(2029, 1, 1), EndTour = new DateTime(2030, 1, 1) },
            new() { TouristId = 3, TourId = 1, BookingDate = DateTime.Now, StartTour = new DateTime(2029, 1, 1), EndTour = new DateTime(2030, 1, 1) }
        };

        // Act
        UnitOfWork.TouristTourRepository.AddRange(touristTours);
        UnitOfWork.SaveChanges();

        // Assert
        Assert.That(
            DbContext.TouristTours.Count(c =>
                (c.TouristId == 1 && c.TourId == 3) ||
                (c.TouristId == 3 && c.TourId == 1)),
            Is.EqualTo(2));
    }

    [Test]
    public void Update_ExistingTouristTour_UpdatesTouristTour()
    {
        // Arrange
        var touristTour = DbContext.TouristTours.First();
        var updatedEndDate = new DateTime(2033, 1, 1);

        // Act
        touristTour.EndTour = updatedEndDate;

        UnitOfWork.TouristTourRepository.Update(touristTour);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.TouristTours.Find(touristTour.TourId, touristTour.TouristId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.EndTour, Is.EqualTo(updatedEndDate));
    }

    [Test]
    public void Update_NullTouristTour_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TouristTourRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingTouristTour_DeletesTouristTour()
    {
        // Act
        UnitOfWork.TouristTourRepository.Delete(2, 2);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.TouristTours.Find(2, 2);

        Assert.That(actual, Is.Null);
    }

    [Test]
    public void Delete_NonExistingTouristTour_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristTourRepository.Delete(nonExistingId, nonExistingId));
    }
}