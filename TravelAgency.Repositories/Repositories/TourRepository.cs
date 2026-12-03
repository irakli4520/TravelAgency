using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class TourRepository : BaseRepository<Tour>, ITourRepository
{
    public TourRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}