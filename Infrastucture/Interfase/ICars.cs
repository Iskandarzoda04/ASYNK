using Domain;
namespace Infrastucture.Interfase;

public interface ICars
{
    Task AddAsync(Cars cars);
    Task<List<Cars>> GetAllAsync();
    Task<Cars> GetByIdAsync(int id);
    Task UpdateAsync(Cars car);
    Task DeleteAsync(int id);
}
