using Microsoft.EntityFrameworkCore;
using TravelAgency.Entities;

namespace TravelAgency.Tests;

public class ExtraServicesRepositoryTests : RepositoryTestBase
{

    [Test]
    public void GetById_ExistingExtraService_ReturnsExtraService()
    {
        // Arrange
        var expected = DbContext.ExtraServices.First();

        // Act
        var actual = UnitOfWork.ExtraServiceRepository.GetById(expected.Id);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.ServiceName, Is.EqualTo(expected.ServiceName));
    }
    
    [Test]
    public void GetById_NonExistingExtraService_ThrowsKeyNotFoundException()
    {
        // Arrange
        var nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.ExtraServiceRepository.GetById(nonExistingId));
    }
    
    [Test]
    public void GetAll_ExtraServiceExist_ReturnsAllExtraServices()
    {
        // Arrange
        var expected = DbContext.ExtraServices.ToList();

        // Act
        var actual = UnitOfWork.ExtraServiceRepository.GetAll().ToList();

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Count, Is.EqualTo(expected.Count));
        Assert.That(actual.Select(ex => ex.Id),
            Is.EquivalentTo(expected.Select(ex => ex.Id)));
    }
    
    [Test]
    public void Add_AddsExtraService()
    {
        // Arrange
      
        var extraService = new ExtraService
        {
            ServiceName = "New Service",
            IsActive = true
        };

        // Act
        UnitOfWork.ExtraServiceRepository.Add(extraService);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.ExtraServices
            .FirstOrDefault(ex => ex.ServiceName == "New Service");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.ServiceName, Is.EqualTo(extraService.ServiceName));
    }
    
    [Test]
    public void Add_NullExtraService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.ExtraServiceRepository.Add(null!));
    }
    
    [Test]
    public void Update_UpdatesExtraService()
    {
        // Arrange
        var expected = DbContext.ExtraServices.First();

        expected.ServiceName = "Updated ExtraService";

        // Act
        UnitOfWork.ExtraServiceRepository.Update(expected);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.ExtraServices
            .FirstOrDefault(ex => ex.Id == expected.Id);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.ServiceName, Is.EqualTo("Updated ExtraService"));
    }
    
    [Test]
    public void Update_NullExtraService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.ExtraServiceRepository.Update(null!));
    }
    
    [Test]
    public void Delete_DeletesExtraService()
    {
        // Arrange
        var expected = DbContext.ExtraServices.First();
        var extraServiceId = expected.Id;

        // Act
        UnitOfWork.ExtraServiceRepository.Delete(extraServiceId);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.ExtraServices.AsNoTracking()
            .First(ex => ex.Id == extraServiceId);

        Assert.That(actual.IsActive, Is.False);
    }
    
    [Test]
    public void Delete_NonExistingExtraService_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.ExtraServiceRepository.Delete(nonExistingId));
    }
}