using TravelAgency.Domain.Entities;

namespace TravelAgency.Domain.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория.
    /// </summary>
    public interface IRepository
    {
        /// <summary>
        /// Поиск в репозитории или загрузка по id.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="id"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        Task<T?> GetAsync<T>(Guid id, CancellationToken? cancellationToken = null) 
            where T : class;

        Task<T> GetOrThrowAsync<T>(Guid id, CancellationToken? cancellationToken = null) 
            where T : class;

        Task<ClientEntity> GetClientWithVacationsAsync(Guid id, CancellationToken? cancellationToken = null);

        Task<ClientEntity?> GetClientByLoginAsync(string login, CancellationToken cancellationToken = default);

        Task<EmployeeEntity?> GetEmployeeByLoginAsync(string login, CancellationToken cancellationToken = default);

        /// <summary>
        /// Проверяет, существует ли компания с указанным ИНН.
        /// </summary>
        /// <param name="inn">ИНН компании</param>
        /// <param name="cancellationToken">Токен отмены</param>
        /// <returns>True, если компания с указанным ИНН существует; иначе false</returns>
        Task<bool> CompanyInnExistsAsync(string inn, CancellationToken cancellationToken = default);

        Task AddAsync<T>(T entity, CancellationToken cancellationToken = default) 
            where T : class;

        Task SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Получает все сущности указанного типа.
        /// </summary>
        /// <typeparam name="T">Тип сущности</typeparam>
        Task<List<T>> GetAllAsync<T>(CancellationToken cancellationToken = default) 
            where T : class;
    }
}
