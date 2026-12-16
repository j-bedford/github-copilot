using Microsoft.EntityFrameworkCore;
using OrderManager.API.DbContexts;

namespace OrderManager.API.Repositories;

public class GenericRepository<T>(OrderManagerDbContext dbContext) : IGenericRepository<T>
	where T : class
{
	protected readonly OrderManagerDbContext DbContext = dbContext;
	protected readonly DbSet<T> Entities = dbContext.Set<T>();

	public async Task<IEnumerable<T>> GetAllAsync()
	{
		return await Entities.ToListAsync();
	}

	public async Task<T?> GetByIdAsync(int id)
	{
		return await Entities.FindAsync(id);
	}

	public async Task AddAsync(T entity)
	{
		await Entities.AddAsync(entity);
	}

	public async Task<bool> SaveChangesAsync()
	{
		return await DbContext.SaveChangesAsync() >= 0;
	}
}
