using Domain;

namespace Infrastucture.Interfase;

public interface ICustomers
{
   Task AddAsync(Customers customers);
    Task<List<Customers>> GetAllAsync();
    Task<Customers> GetByIdAsync(int id);
    Task UpdateAsync(Customers customers);
    Task DeleteAsync(int id);   
}
