namespace BeerAndBrewery.Shared.Core;

public interface IQueryableDataContext
{
    Task<T?> FirstOrDefaultAsync<T>(IQueryable<T> queryable);

    Task<IList<T>> ToListAsync<T>(IQueryable<T> queryable);
}