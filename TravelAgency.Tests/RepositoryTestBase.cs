using Microsoft.EntityFrameworkCore;
using TravelAgency.Repositories;
using TravelAgency.Repositories.Interfaces;
using TravelAgency.Configuration;

namespace TravelAgency.Tests;

public class RepositoryTestBase
{
    protected IUnitOfWork UnitOfWork;
    protected TravelAgencyDbContext DbContext;
    
    [SetUp]
    public void Setup()
    {
        DbContext = new TravelAgencyDbContext(GetDbOptions());
        UnitOfWork = UnitOfWorkFactory.Create(ConfigurationManager.Configuration["ConnectionStrings:TravelAgencyTests"]!);
    }

    [TearDown]
    public void TearDown()
    {
        DbContext.Dispose();
        if (UnitOfWork is IDisposable disposable) 
            disposable.Dispose();
    }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        using var context = new TravelAgencyDbContext(GetDbOptions());
        context.Database.EnsureCreated();
        DatabaseHelper.ClearDatabase(context);
        DatabaseHelper.SeedDatabase(context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        using var context = new TravelAgencyDbContext(GetDbOptions());
        DatabaseHelper.ClearDatabase(context);
    }

    private DbContextOptions<TravelAgencyDbContext> GetDbOptions() => new DbContextOptionsBuilder<TravelAgencyDbContext>()
        .UseSqlServer(ConfigurationManager.Configuration["ConnectionStrings:TravelAgencyTests"]).Options;
}