using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class TourCityRepository : BaseRepository<TourCity>, ITourCityRepository
{
    public TourCityRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}