using Domain;
namespace Infrastucture.Interfase;

public interface IRentals
{
      Task AddAsync(IRentals rentals);
    Task<List<IRentals>> GetAllAsync();
    Task<IRentals> GetByIdAsync(int id);
    Task UpdateAsync(IRentals rentals);
    Task DeleteAsync(int id); 
}
