using Domain;
using Npgsql;
using Dapper;
using Infrastructure.Date;
using Infrastucture.Interfase;
public class Rentals : IRentals
{
    public readonly DataContext context = new();

    public int CarId { get; set; }


    public async Task AddAsync(IRentals rentals)
    {
        using var con = context.GetConnection();
         con.Open();

        var sql = @"insert into rentals (carid, customerid, startdate, enddate, totalcost)
                    values (@CarId, @CustomerId, @StartDate, @EndDate, @TotalCost)";

        await con.ExecuteAsync(sql, rentals);
        
    }

    public async Task DeleteAsync(int id)
    {
        using var con = context.GetConnection();
        con.Open();

        var sql = "delete from rentals where rentalid = @Id";

        await con.ExecuteAsync(sql, new {Id = id});
    }

public async Task<List<Rentals>> GetAllAsync()
{
        using var con = context.GetConnection();
         con.Open();

        var sql = "select * from rentals";

        var rt = (await con.QueryAsync<Rentals>(sql)).ToList();

        return rt;
}
    public async Task<IRentals> GetByIdAsync(int id)
    {
        using var con = context.GetConnection();
        con.Open();

        var sql = "select * from rentals where rentalid = @Id";

        var rt = await con.QueryFirstOrDefaultAsync<Rentals>(sql, new {rentalid = id});

        return rt;
    }

    public async Task UpdateAsync(IRentals rentals)
    {
       using var con = context.GetConnection();
     con.Open();

    var sql = @"update rentals set
                carid = @CarId,
                customerid = @CustomerId,
                startdate = @StartDate,
                enddate = @EndDate,
                totalcost = @TotalCost
                where rentalid = @RentalId";

    var res = await con.ExecuteAsync(sql, rentals);

    if (res == 0)
        Console.WriteLine("rental not found");
    }

    Task<List<IRentals>> IRentals.GetAllAsync()
    {
        throw new NotImplementedException();
    }
}
