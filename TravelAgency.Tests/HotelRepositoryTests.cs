using Microsoft.EntityFrameworkCore;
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
        var actual = UnitOfWork.HotelRepository.GetById(expected.HotelId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.HotelId, Is.EqualTo(expected.HotelId));
        Assert.That(actual.HotelName, Is.EqualTo(expected.HotelName));
    }
    
    [Test]
    public void GetById_NonExistingHotel_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_HotelExist_ReturnsAllHotels()
    {
        // Arrange
        var expected = DbContext.Hotels.ToList();

        // Act
        var actual = UnitOfWork.HotelRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(h => h.HotelId),
            Is.EquivalentTo(expected.Select(h => h.HotelId)));
    }
    
    [Test]
    public void Add_AddsHotel()
    {
        // Arrange
        var hotel = new Hotel
        {
            HotelName = "New Hotel",
            Rating = 3,
            CityId = 2
        };

        // Act
        UnitOfWork.HotelRepository.Add(hotel);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Hotels
            .FirstOrDefault(h => h.HotelName == "New Hotel");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.HotelName, Is.EqualTo(hotel.HotelName));
    }
    
    [Test]
    public void Add_NullHotel_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.HotelRepository.Add(null!));
    }
    
    [Test]
    public void Update_UpdatesHotel()
    {
        // Arrange
        var expected = DbContext.Hotels.First();

        expected.HotelName = "Updated Hotel";

        // Act
        UnitOfWork.HotelRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Hotels
            .FirstOrDefault(h => h.HotelId == expected.HotelId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.HotelId, Is.EqualTo(expected.HotelId));
        Assert.That(actual.HotelName, Is.EqualTo("Updated Hotel"));
    }
    
    [Test]
    public void Update_NullHotel_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.HotelRepository.Update(null!));
    }
    
    [Test]
    public void Delete_DeletesHotel()
    {
        // Arrange
        var expected = DbContext.Hotels.First();
        var hotelId = expected.HotelId;

        // Act
        UnitOfWork.HotelRepository.Delete(hotelId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Hotels.AsNoTracking()
            .First(h => h.HotelId == hotelId);

        Assert.That(actual.IsActive, Is.False);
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