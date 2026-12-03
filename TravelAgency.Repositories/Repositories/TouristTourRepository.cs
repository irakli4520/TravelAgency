using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class TouristTourRepository : BaseRepository<TouristTour>, ITouristTourRepository
{
    public TouristTourRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}