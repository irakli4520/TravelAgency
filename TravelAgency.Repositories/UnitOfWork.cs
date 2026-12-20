using Microsoft.EntityFrameworkCore.Storage;
using TravelAgency.Repositories.Interfaces;
using TravelAgency.Repositories.Repositories;

namespace TravelAgency.Repositories;

internal sealed class UnitOfWork : IUnitOfWork
{
    private readonly TravelAgencyDbContext _dbContext ;
    private IDbContextTransaction? _transaction;
    private bool _disposed = false;

    private readonly Lazy<ICityRepository> _cityRepository;
    private readonly Lazy<ICountryRepository> _countryRepository;
    private readonly Lazy<IHotelRepository> _hotelRepository;
    private readonly Lazy<ITourRepository> _tourRepository;
    private readonly Lazy<ITourCityRepository> _tourCityRepository;
    private readonly Lazy<ITouristRepository> _touristRepository;
    private readonly Lazy<ITouristTourRepository> _touristTourRepository;
    private readonly Lazy<IExtraServiceRepository> _extraServiceRepository;
    private readonly Lazy<IHotelExtraServiceRepository> _hotelExtraServiceRepository;
   

    public UnitOfWork(TravelAgencyDbContext context)
    {
        _dbContext = context ?? throw new ArgumentNullException(nameof(context));
        _cityRepository = new Lazy<ICityRepository>(() => new CityRepository(_dbContext));
        _countryRepository = new Lazy<ICountryRepository>(() => new CountryRepository(_dbContext));
        _hotelRepository = new Lazy<IHotelRepository>(() => new HotelRepository(_dbContext));
        _tourRepository = new Lazy<ITourRepository>(() => new TourRepository(_dbContext));
        _tourCityRepository = new Lazy<ITourCityRepository>(() => new TourCityRepository(_dbContext));
        _touristRepository = new Lazy<ITouristRepository>(() => new TouristRepository(_dbContext));
        _touristTourRepository = new Lazy<ITouristTourRepository>(() => new TouristTourRepository(_dbContext));
        _extraServiceRepository = new Lazy<IExtraServiceRepository>(() => new ExtraServiceRepository(_dbContext));
        _hotelExtraServiceRepository = new Lazy<IHotelExtraServiceRepository>(() => new HotelExtraServiceRepository(_dbContext));
        
    }

    public ICityRepository CityRepository => GetRepository(_cityRepository);
    public ICountryRepository CountryRepository => GetRepository(_countryRepository);
    public IHotelRepository HotelRepository => GetRepository(_hotelRepository);
    public ITourRepository TourRepository => GetRepository(_tourRepository);
    public ITourCityRepository TourCityRepository => GetRepository(_tourCityRepository);
    public ITouristRepository TouristRepository => GetRepository(_touristRepository);
    public ITouristTourRepository TouristTourRepository => GetRepository(_touristTourRepository);
    public IExtraServiceRepository ExtraServiceRepository => GetRepository(_extraServiceRepository);
    public IHotelExtraServiceRepository HotelExtraServiceRepository => GetRepository(_hotelExtraServiceRepository);
    

    public int SaveChanges()
    {
        ThrowIfDisposed();
        return _dbContext.SaveChanges();
    }

    public void BeginTransaction()
    {
        ThrowIfDisposed();
        if (_transaction != null)
            throw new InvalidOperationException("Transaction already started.");

        _transaction = _dbContext.Database.BeginTransaction();
    }
    
    public void Commit() => 
        HandleTransaction(() => _transaction?.Commit());

    public void Rollback() =>
        HandleTransaction(() => _transaction?.Rollback());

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
    
    private T GetRepository<T>(Lazy<T> repository) where T : class
    {
        ThrowIfDisposed();
        return repository.Value;
    }
    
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
            DisposeIfCreated(_cityRepository);
            DisposeIfCreated(_countryRepository);
            DisposeIfCreated(_hotelRepository);
            DisposeIfCreated(_tourCityRepository);
            DisposeIfCreated(_touristRepository);
            DisposeIfCreated(_touristTourRepository);
            DisposeIfCreated(_tourRepository);
            DisposeIfCreated(_extraServiceRepository);
            DisposeIfCreated(_hotelExtraServiceRepository);
            _transaction?.Dispose();

        }
        _disposed = true;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(UnitOfWork));
    }
    
    private static void DisposeIfCreated<T>(Lazy<T> repository) where T : class, IDisposable
    {
        if (repository.IsValueCreated)
            repository.Value.Dispose();
    }

    ~UnitOfWork()
    {
        Dispose(false);
    }
    
}