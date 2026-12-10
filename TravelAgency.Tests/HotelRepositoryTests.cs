using TravelAgency.Entities;
namespace TravelAgency.Tests;

[TestFixture]
public class HotelRepositoryTests : RepositoryTestBase
{
    [Test]
    public void GetById_ExistingHotel_ReturnsHotel()
    {
        // Arrange
        var expected = DbContext.Hotels.First();

        // Act
        var actual = UnitOfWork.HotelRepository.GetById(expected.Id);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.Name, Is.EqualTo(expected.Name));
    }

    [Test]
    public void GetById_NonExistingHotel_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelRepository.GetById(nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllHotels()
    {
        // Arrange
        var expectedCount = DbContext.Hotels.Count();

        // Act
        var hotelsCount = UnitOfWork.HotelRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(hotelsCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidHotel_AddsHotel()
    {
        // Arrange
        var hotel = new Hotel
        {
            Name = "Test",
            CityId = 1,
            Stars = 5,
            PricePerDay = 10,
            IsFoodIncluded = true
        };

        // Act
        UnitOfWork.HotelRepository.Add(hotel);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Hotels
            .FirstOrDefault(c => c.Name == "Test");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Name, Is.EqualTo("Test"));
    }

    [Test]
    public void Add_NullHotel_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.HotelRepository.Add(null!));
    }

    [Test]
    public void AddRange_ValidHotels_AddsAllHotels()
    {
        // Arrange
        var hotels = new List<Hotel>
        {
            new() { Name = "Test1", CityId = 1, Stars = 5, PricePerDay = 10, IsFoodIncluded = true},
            new() { Name = "Test2", CityId = 1, Stars = 5, PricePerDay = 10, IsFoodIncluded = true},
        };

        // Act
        UnitOfWork.HotelRepository.AddRange(hotels);
        UnitOfWork.SaveChanges();

        // Assert
        Assert.That(
            DbContext.Hotels.Count(c =>
                c.Name == "Test1" ||
                c.Name == "Test2"),
            Is.EqualTo(2));
    }

    [Test]
    public void Update_ExistingHotel_UpdatesHotel()
    {
        // Arrange
        var hotel = DbContext.Hotels.First();
        const string updatedName = "Updated Hotel";

        // Act
        hotel.Name = updatedName;

        UnitOfWork.HotelRepository.Update(hotel);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Hotels.Find(hotel.Id);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Name, Is.EqualTo(updatedName));
    }

    [Test]
    public void Update_NullHotel_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.HotelRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingHotel_DeletesHotel()
    {
        // Act
        UnitOfWork.HotelRepository.Delete(2);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Hotels.Find(2);

        Assert.That(actual, Is.Null);
    }

    [Test]
    public void Delete_NonExistingHotel_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelRepository.Delete(nonExistingId));
    }
}