using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class HotelExtraServiceRepository : BaseRepository<HotelExtraService>, IHotelExtraServiceRepository
{
    public HotelExtraServiceRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}