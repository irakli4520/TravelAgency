using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class HotelRepository : BaseRepository<Hotel>, IHotelRepository
{
    public HotelRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}