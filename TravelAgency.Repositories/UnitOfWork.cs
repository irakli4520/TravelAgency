using System.Data;
using Microsoft.EntityFrameworkCore.Storage;
using TravelAgency.Repositories.Interfaces;
using TravelAgency.Repositories.Repositories;

namespace TravelAgency.Repositories;

internal class UnitOfWork : IUnitOfWork
{
    private readonly TravelAgencyDbContext _dbContext;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;
    
    private readonly Lazy<CityRepository> _cityRepository;
    private readonly Lazy<CountryRepository> _countryRepository;
    private readonly Lazy<HotelRepository> _hotelRepository;
    private readonly Lazy<TourCityRepository> _tourCityRepository;
    private readonly Lazy<TouristRepository> _touristRepository;
    private readonly Lazy<TouristTourRepository> _touristTourRepository;
    private readonly Lazy<TourRepository> _tourRepository;
    
    public UnitOfWork(TravelAgencyDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _cityRepository = new Lazy<CityRepository>(() => new CityRepository(dbContext));
        _countryRepository = new Lazy<CountryRepository>(() => new CountryRepository(dbContext));
        _hotelRepository = new Lazy<HotelRepository>(() => new HotelRepository(dbContext));
        _tourCityRepository = new Lazy<TourCityRepository>(() => new TourCityRepository(dbContext));
        _touristRepository = new Lazy<TouristRepository>(() => new TouristRepository(dbContext));
        _touristTourRepository = new Lazy<TouristTourRepository>(() => new TouristTourRepository(dbContext));
        _tourRepository = new Lazy<TourRepository>(()=> new TourRepository(dbContext));
    }
    
    public ICityRepository CityRepository => GetRepository(_cityRepository);
    public ICountryRepository CountryRepository => GetRepository(_countryRepository);
    public IHotelRepository HotelRepository => GetRepository(_hotelRepository);
    public ITourCityRepository TourCityRepository => GetRepository(_tourCityRepository);
    public ITouristRepository TouristRepository => GetRepository(_touristRepository);
    public ITouristTourRepository TouristTourRepository => GetRepository(_touristTourRepository);
    public ITourRepository TourRepository => GetRepository(_tourRepository);

    public int SaveChanges()
    {
        ThrowIfDisposed();
        return _dbContext.SaveChanges();
    }

    public void BeginTransaction()
    {
        ThrowIfDisposed();

        _transaction = _dbContext.Database.BeginTransaction();
    }

    public void Commit() => 
        HandleTransaction(() => _transaction?.Commit());

    public void Rollback() =>
        HandleTransaction(() => _transaction?.Rollback());
    
    private T GetRepository<T>(Lazy<T> repository) where T : class
    {
        ThrowIfDisposed();
        return repository.Value;
    }

    private void HandleTransaction(Action action)
    {
        ThrowIfDisposed();
        if (_transaction == null)
            throw new InvalidOperationException("No active transaction.");

        try
        {
            action();
        }
        finally
        {
            _transaction?.Dispose();
            _transaction = null;
        }
    }
    
    #region Disposeable methods and destructor

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            _transaction?.Dispose();
            _dbContext.Dispose();

        }
        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(UnitOfWork));
    }

    ~UnitOfWork()
    {
        Dispose(false);
    }

    #endregion
}