using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class CityRepository : BaseRepository<City>, ICityRepository
{
    public CityRepository(TravelAgencyDbContext context) : base(context)
    {
        
    }
}