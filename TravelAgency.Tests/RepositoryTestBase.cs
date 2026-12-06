using Microsoft.Data.SqlClient;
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
        DbContext = new TravelAgencyDbContext();
        UnitOfWork = UnitOfWorkFactory.Create(DbContext);
        //_connection.Open();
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
        using var context = new TravelAgencyDbContext();
        DatabaseHelper.ClearDatabase(context);
        DatabaseHelper.SeedDatabase(context);
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        using var context = new TravelAgencyDbContext();
        DatabaseHelper.ClearDatabase(context);
    }
}