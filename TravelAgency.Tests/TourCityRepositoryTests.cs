// using TravelAgency.Entities;
// namespace TravelAgency.Tests;
//
// [TestFixture]
// public class TourCityRepositoryTests : RepositoryTestBase
// {
//     [Test]
//     public void GetById_ExistingTourCity_ReturnsTourCity()
//     {
//         // Arrange
//         var expected = DbContext.TourCities.First();
//
//         // Act
//         var actual = UnitOfWork.TourCityRepository.GetById(expected.CityId, expected.TourId);
//
//         // Assert
//         Assert.That(actual, Is.Not.Null);
//         Assert.That(actual.CityId, Is.EqualTo(expected.CityId));
//         Assert.That(actual.TourId, Is.EqualTo(expected.TourId));
//     }
//
//     [Test]
//     public void GetById_NonExistingTourCity_ThrowsKeyNotFoundException()
//     {
//         // Arrange
//         const int nonExistingId = -1;
//
//         // Act & Assert
//         Assert.Throws<KeyNotFoundException>(() =>
//             UnitOfWork.TourCityRepository.GetById(nonExistingId, nonExistingId));
//     }
//
//     [Test]
//     public void GetAll_ReturnsAllTourCities()
//     {
//         // Arrange
//         var expectedCount = DbContext.TourCities.Count();
//
//         // Act
//         var tourCitiesCount = UnitOfWork.TourCityRepository.GetAll().ToList().Count;
//
//         // Assert
//         Assert.That(tourCitiesCount, Is.EqualTo(expectedCount));
//     }
//
//     [Test]
//     public void Add_ValidTourCity_AddsTourCity()
//     {
//         // Arrange
//         var tourCity = new TourCity
//         {
//             CityId = 1,
//             TourId = 1,
//         };
//
//         // Act
//         UnitOfWork.TourCityRepository.Add(tourCity);
//         UnitOfWork.SaveChanges();
//
//         // Assert
//         var actual = DbContext.TourCities
//             .FirstOrDefault(c => c.CityId == 1 && c.TourId == 1);
//
//         Assert.That(actual, Is.Not.Null);
//         Assert.That(actual.CityId, Is.EqualTo(1));
//         Assert.That(actual.TourId, Is.EqualTo(1));
//     }
//
//     [Test]
//     public void Add_NullTourCity_ThrowsArgumentNullException()
//     {
//         // Act & Assert
//         Assert.Throws<ArgumentNullException>(() =>
//             UnitOfWork.TourRepository.Add(null!));
//     }
//
//     [Test]
//     public void AddRange_ValidTourCities_AddsAllTourCities()
//     {
//         // Arrange
//         var tourCities = new List<TourCity>
//         {
//             new() { CityId = 1, TourId = 3 },
//             new() { CityId = 3, TourId = 1 },
//         };
//
//         // Act
//         UnitOfWork.TourCityRepository.AddRange(tourCities);
//         UnitOfWork.SaveChanges();
//
//         // Assert
//         Assert.That(
//             DbContext.TourCities.Count(c =>
//                     (c.CityId == 1 && c.TourId == 3) ||
//                     (c.CityId == 3 && c.TourId == 1)),
//                 Is.EqualTo(2));
//     }
//
//     // [Test]
//     // public void Update_ExistingTourCity_UpdatesTourCity()
//     // {
//     //     // Arrange
//     //     var tourCity = DbContext.TourCities.First();
//     //     const int updatedDuration = 1;
//     //
//     //     // Act
//     //     tourCity.Duration = updatedDuration;
//     //
//     //     UnitOfWork.TourCityRepository.Update(tourCity);
//     //     UnitOfWork.SaveChanges();
//     //
//     //     // Assert
//     //     var actual = DbContext.TourCities.Find(tourCity.CityId, tourCity.TourId);
//     //
//     //     Assert.That(actual, Is.Not.Null);
//     //     Assert.That(actual.Duration, Is.EqualTo(updatedDuration));
//     // }
//
//     [Test]
//     public void Update_NullTourCity_ThrowsArgumentNullException()
//     {
//         // Act & Assert
//         Assert.Throws<ArgumentNullException>(() =>
//             UnitOfWork.TourCityRepository.Update(null!));
//     }
//
//     [Test]
//     public void Delete_ExistingTourCity_DeletesTourCity()
//     {
//         // Act
//         UnitOfWork.TourCityRepository.Delete(2, 2);
//         UnitOfWork.SaveChanges();
//
//         // Assert
//         var actual = DbContext.TourCities.Find(2, 2);
//
//         Assert.That(actual, Is.Null);
//     }
//
//     [Test]
//     public void Delete_NonExistingTourCity_ThrowsKeyNotFoundException()
//     {
//         // Arrange
//         const int nonExistingId = -1;
//
//         // Act & Assert
//         Assert.Throws<KeyNotFoundException>(() =>
//             UnitOfWork.TourCityRepository.Delete(nonExistingId, nonExistingId));
//     }
// }