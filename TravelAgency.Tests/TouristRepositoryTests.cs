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
        var actual = UnitOfWork.TouristRepository.GetById(expected.Id);

        // Assert
        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.Id, Is.EqualTo(expected.Id));
        Assert.That(actual.PersonalId, Is.EqualTo(expected.PersonalId));
    }

    [Test]
    public void GetById_NonExistingTourist_ThrowsKeyNotFoundException()
    {
        // Arrange
        const int nonExistingId = -1;

        // Act & Assert
        Assert.Throws<KeyNotFoundException>(() =>
            UnitOfWork.TouristRepository.GetById(nonExistingId));
    }

    [Test]
    public void GetAll_ReturnsAllTourists()
    {
        // Arrange
        var expectedCount = DbContext.Tourists.Count();

        // Act
        var touristsCount = UnitOfWork.TouristRepository.GetAll().ToList().Count;

        // Assert
        Assert.That(touristsCount, Is.EqualTo(expectedCount));
    }

    [Test]
    public void Add_ValidTourist_AddsTourist()
    {
        // Arrange
        var tourist = new Tourist
        {
            PersonalId = "00000000001",
            FirstName = "Test",
            LastName = "Test",
            BirthDate = new DateTime(2000, 1, 1),
            PhoneNumber = "555555555"
        };

        // Act
        UnitOfWork.TouristRepository.Add(tourist);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourists
            .FirstOrDefault(c => c.PersonalId == "00000000001");

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.PhoneNumber, Is.EqualTo("555555555"));
    }

    [Test]
    public void Add_NullTouristThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TouristRepository.Add(null!));
    }

    [Test]
    public void AddRange_ValidTourists_AddsAllTourists()
    {
        // Arrange
        var tourists = new List<Tourist>
        {
            new() { PersonalId = "00000000002", FirstName = "Test1", LastName = "Test1", BirthDate = new DateTime(2000, 1, 1), PhoneNumber = "555555551" },
            new() { PersonalId = "00000000003", FirstName = "Test2", LastName = "Test2", BirthDate = new DateTime(2000, 1, 1), PhoneNumber = "555555552" }
        };

        // Act
        UnitOfWork.TouristRepository.AddRange(tourists);
        UnitOfWork.SaveChanges();

        // Assert
        Assert.That(
            DbContext.Tourists.Count(c =>
                c.PersonalId == "00000000002" ||
                c.PersonalId == "00000000003"),
            Is.EqualTo(2));
    }

    [Test]
    public void Update_ExistingTourist_UpdatesTourist()
    {
        // Arrange
        var tourist = DbContext.Tourists.First();
        const string updatedName = "Updated Tourist";

        // Act
        tourist.FirstName = updatedName;

        UnitOfWork.TouristRepository.Update(tourist);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Tourists.Find(tourist.Id);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual.FirstName, Is.EqualTo(updatedName));
    }

    [Test]
    public void Update_NullTourist_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            UnitOfWork.TouristRepository.Update(null!));
    }

    [Test]
    public void Delete_ExistingTourist_DeletesTourist()
    {
        // Act
        UnitOfWork.CountryRepository.Delete(2);
        UnitOfWork.SaveChanges();

        // Assert
        var actual = DbContext.Countries.Find(2);

        Assert.That(actual, Is.Null);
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