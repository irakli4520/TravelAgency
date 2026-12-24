using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;

namespace TravelAgency.Tests;

[TestFixture]
public class HotelExtraServiceRepositoryTests : RepositoryTestBase
{
    [Test]
    public void GetById_ExistingHotelExtraService_ReturnsHotelExtraService()
    {
        // Arrange
        var expected = DbContext.HotelExtraServices
            .AsNoTracking()
            .First();

        // Act
        var actual = UnitOfWork.HotelExtraServiceRepository
            .GetById(expected.HotelId, expected.ExtraServiceId);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.HotelId, Is.EqualTo(expected.HotelId));
        Assert.That(actual.ExtraServiceId, Is.EqualTo(expected.ExtraServiceId));
        Assert.That(actual.Price, Is.EqualTo(expected.Price));
        Assert.That(actual.IsAvailable, Is.EqualTo(expected.IsAvailable));
    }

    [Test]
    public void GetById_NonExistingHotelExtraService_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelExtraServiceRepository
                .GetById(nonExistingId, nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllHotelExtraServices()
    {
        // Arrange
        var expectedCount = DbContext.HotelExtraServices.Count();

        // Act
        var actualCount = UnitOfWork.HotelExtraServiceRepository
            .GetAll()
            .Count();

        // Assert
        Assert.That(actualCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidHotelExtraService_AddsHotelExtraService()
    {
        // Arrange
        var hotel = DbContext.Hotels.First(h => h.HotelId == 1);
        var extraService = DbContext.ExtraServices.First(es => es.Id == 2);

        var hotelExtraService = new HotelExtraService
        {
            HotelId = hotel.HotelId,
            ExtraServiceId = extraService.Id,
            Price = 60,
            IsAvailable = true
        };

        // Act
        UnitOfWork.HotelExtraServiceRepository.Add(hotelExtraService);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.HotelExtraServices
            .Find(hotel.HotelId, extraService.Id);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.HotelId, Is.EqualTo(hotel.HotelId));
        Assert.That(actual.ExtraServiceId, Is.EqualTo(extraService.Id));
        Assert.That(actual.Price, Is.EqualTo(60));
        Assert.That(actual.IsAvailable, Is.True);
    }

    [Test]
    public void Add_NullHotelExtraService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.HotelExtraServiceRepository.Add(null!));
    }

    [Test]
    public void Update_ExistingHotelExtraService_UpdatesHotelExtraService()
    {
        // Arrange
        var hotelExtraService = DbContext.HotelExtraServices
            .AsNoTracking()
            .First();

        const decimal updatedPrice = 100;

        // Act
        hotelExtraService.Price = updatedPrice;
        hotelExtraService.IsAvailable = false;

        UnitOfWork.HotelExtraServiceRepository.Update(hotelExtraService);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.HotelExtraServices
            .Find(hotelExtraService.HotelId, hotelExtraService.ExtraServiceId);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Price, Is.EqualTo(updatedPrice));
        Assert.That(actual.IsAvailable, Is.False);
    }

    [Test]
    public void Update_NullHotelExtraService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.HotelExtraServiceRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingHotelExtraService_DeletesHotelExtraService()
    {
        // Arrange
        var expected = DbContext.HotelExtraServices
            .AsNoTracking()
            .First();

        // Act
        UnitOfWork.HotelExtraServiceRepository.Delete(
            expected.HotelId,
            expected.ExtraServiceId);

        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.HotelExtraServices
            .Find(expected.HotelId, expected.ExtraServiceId);

        Assert.That(actual, Is.Null);
    }

    [Test]
    public void Delete_NonExistingHotelExtraService_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.HotelExtraServiceRepository.Delete(
                nonExistingId,
                nonExistingId));
    }
}