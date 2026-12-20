using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class ExtraServiceRepository : BaseRepository<ExtraService>, IExtraServiceRepository
{
    public ExtraServiceRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}