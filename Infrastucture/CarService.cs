using Domain;
using Npgsql;
using Dapper;
using Infrastructure.Date;
using Infrastucture.Interfase;

namespace Infrastucture;

public class CarService : ICars
{
    public readonly DataContext context = new();

    public async Task AddAsync(Cars cars)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = @"insert into cars (model, manufacturer, year, priceperday)
                    values (@Model, @Manufacturer, @Year, @PricePerDay)";

        await con.ExecuteAsync(sql, cars);
    }

    public async Task DeleteAsync(int id)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = "delete from cars where carid = @CarId";

        await con.ExecuteAsync(sql, new { CarId = id });
    }

    public async Task<List<Cars>> GetAllAsync()
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = "select * from cars";

        var cr = (await con.QueryAsync<Cars>(sql)).ToList();

        return cr;
    }

    public async Task<Cars?> GetByIdAsync(int id)
    {
        using var con = context.GetConnection();
        con.Open();

        var sql = "select * from cars where carid = @CarId";

        var cr = await con.QueryFirstOrDefaultAsync<Cars>(sql, new { CarId = id });

        return cr;
    }

    public async Task UpdateAsync(Cars car)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = @"update cars set
                    model = @Model,
                    manufacturer = @Manufacturer,
                    year = @Year,
                    priceperday = @PricePerDay
                    where carid = @CarId";

        var cr = await con.ExecuteAsync(sql, car);

        if (cr == 0)
            Console.WriteLine("car not found");
    }
}