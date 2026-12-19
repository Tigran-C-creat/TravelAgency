using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.Entities;
using TravelAgency.Domain.Interfaces;
using TravelAgency.Shared.Exeptions;

namespace TravelAgency.Persistence.Repositories
{
    public class EfRepository : IRepository
    {
        private readonly TravelAgencyContext _context;
        public EfRepository(TravelAgencyContext context)
        {
            _context = context;
        }

        public async Task<T?> GetAsync<T>(Guid id, CancellationToken? cancellationToken = null) where T : class
        {
            var token = cancellationToken ?? CancellationToken.None;

            return await _context.Set<T>()
                .FindAsync(new object[] { id }, token);
        }

        public async Task<T> GetOrThrowAsync<T>(Guid id, CancellationToken? cancellationToken = null) where T : class
        {
            var token = cancellationToken ?? CancellationToken.None;
            var entity = await _context.Set<T>().FindAsync(new object[] { id }, token);

            if (entity == null)
                throw new NotFoundException($"{typeof(T).Name} with ID {id} not found.");

            return entity;
        }


        public async Task<ClientEntity> GetClientWithVacationsAsync(Guid id, CancellationToken? cancellationToken = null)
        {
            var token = cancellationToken ?? CancellationToken.None;

            var client = await _context.Clients
                .Include(c => c.Vacations)
                .FirstOrDefaultAsync(c => c.Id == id, token);

            if (client == null)
                throw new NotFoundException($"Client with ID {id} not found.");

            return client;
        }

        public Task<ClientEntity?> GetClientByLoginAsync(string login, CancellationToken cancellationToken = default) =>
            _context.Clients.FirstOrDefaultAsync(c => c.Login == login, cancellationToken);

        public Task<EmployeeEntity?> GetEmployeeByLoginAsync(string login, CancellationToken cancellationToken = default) =>
            _context.Employees.FirstOrDefaultAsync(e => e.Login == login, cancellationToken);

        /// <summary>
        /// Проверяет, существует ли компания с указанным ИНН.
        /// </summary>
        /// <param name="inn">ИНН компании</param>
        /// <param name="cancellationToken">Токен отмены</param>
        /// <returns>True, если компания с указанным ИНН существует; иначе false</returns>
        public Task<bool> CompanyInnExistsAsync(string inn, CancellationToken cancellationToken = default) =>
            _context.Companies.AnyAsync(c => c.Inn == inn, cancellationToken);

        /// <summary>
        /// Получает все сущности указанного типа без отслеживания изменений.
        /// </summary>
        /// <typeparam name="T">Тип сущности</typeparam>
        /// <param name="cancellationToken">Токен отмены</param>
        /// <returns>Список сущностей</returns>
        public async Task<List<T>> GetAllAsync<T>(CancellationToken cancellationToken = default) where T : class
        {
            return await _context.Set<T>().AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) where T : class
        {
            await _context.Set<T>().AddAsync(entity, cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
