using TravelAgency.Entities;
using TravelAgency.Repositories.Interfaces;

namespace TravelAgency.Repositories.Repositories;

internal class CountryRepository : BaseRepository<Country>, ICountryRepository
{
    public CountryRepository(TravelAgencyDbContext context) : base(context)
    {
    }
}