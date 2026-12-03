using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class TouristRepository : BaseRepository<Tourist>, ITouristRepository
{
    public TouristRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}