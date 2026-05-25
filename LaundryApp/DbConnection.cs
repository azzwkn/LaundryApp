using Npgsql;

class DbConnection
{
    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(
            "Host=localhost;Username=postgres;Password=060930;Database=DBLaundry"
        );
    }
}