using Npgsql;
using System.Data;
namespace Infrastructure.Date;

public class DataContext
{
    public readonly string connectionString = "Server=localhost;Database=Asynk;User Id=postgres;Password=12345";
   


     public IDbConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
        
}



