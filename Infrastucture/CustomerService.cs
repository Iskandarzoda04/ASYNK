using Domain;
using Npgsql;
using Dapper;
using Infrastructure.Date;
using Infrastucture.Interfase;

namespace Infrastucture;

public class CustomerService : ICustomers
{
    public readonly DataContext context = new();

    public async Task AddAsync(Customers customers)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = @"insert into customers (fullname, phone, email)
                    values (@FullName, @Phone, @Email)";

        await con.ExecuteAsync(sql, customers);
    }

    public async Task DeleteAsync(int id)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = "delete from customers where customerid = @CustomerId";

        await con.ExecuteAsync(sql, new { CustomerId = id });
    }

    public async Task<List<Customers>> GetAllAsync()
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = "select * from customers";

        var cs = (await con.QueryAsync<Customers>(sql)).ToList();

        return cs;
    }

    public async Task<Customers?> GetByIdAsync(int id)
    {
        using var con = context.GetConnection();
        con.Open();

        var sql = "select * from customers where customerid = @CustomerId";

        var cs = await con.QueryFirstOrDefaultAsync<Customers>(sql, new {CustomerId = id});

        return cs;
    }

    public async Task UpdateAsync(Customers customers)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = @"update customers set
                    fullname = @FullName,
                    phone = @Phone,
                    email = @Email
                    where customerid = @CustomerId";

        var res = await con.ExecuteAsync(sql, customers);

        if (res == 0)
            Console.WriteLine("customer not found");
    }
}