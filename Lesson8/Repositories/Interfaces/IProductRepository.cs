using Lesson8.Model;

namespace Lesson8.Repositories.Interfaces;

public interface IProductRepository
{
    /// <summary>
    /// Получение всех объекто продукта из хранилища данных
    /// </summary>
    /// <returns></returns>
    Task<List<Product>> GetAllAsync();
    Task<Product> GetByIdAsync(Guid id);
    Task CreateAsync(Product product);
    Task UpdateAsync(Product product);
    Task RemoveAsync(Guid id);
}