using System;
using Npgsql;

namespace Infrasrtucture.Data;

public class DataContext
{
    private const string ConnectionString = "Server=localhost;Database=Practice; Port=5433;Username=postgres;Password=m.613524;";

    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(ConnectionString);
    }
}
