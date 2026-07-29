using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Common;

/// <summary>
/// A fresh EF Core InMemory database per test, wired through the real ApplicationDbContext and
/// UnitOfWork/Repository implementations — exercising the actual query/update logic the handlers
/// depend on, rather than mocking IQueryable (which would just re-assert the test's own assumptions).
/// </summary>
public static class TestDbContextFactory
{
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
