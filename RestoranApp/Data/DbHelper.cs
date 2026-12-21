using System.Data;
using Microsoft.Data.SqlClient;

namespace RestoranApp.Data;

/// <summary>
/// Veritabani erisim katmani.
/// Tum cagrilar CommandType.StoredProcedure ile yapilir; uygulamada
/// gomulu SQL sorgu metni yoktur.
/// </summary>
internal static class DbHelper
{
    private const string ConnectionString =
        @"Server=localhost;Database=RestoranDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=10;";

    /// <summary>Sonuc kumesi donduren stored procedure'leri calistirir.</summary>
    public static DataTable CallTable(string storedProcedure, params SqlParameter[] parameters)
    {
        var table = new DataTable();
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(storedProcedure, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        if (parameters.Length > 0) command.Parameters.AddRange(parameters);
        using var adapter = new SqlDataAdapter(command);
        adapter.Fill(table);
        return table;
    }

    /// <summary>Tek deger donduren stored procedure'leri calistirir (ornek: YeniID).</summary>
    public static object? CallScalar(string storedProcedure, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(storedProcedure, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        if (parameters.Length > 0) command.Parameters.AddRange(parameters);
        connection.Open();
        object? result = command.ExecuteScalar();
        return result == DBNull.Value ? null : result;
    }

    /// <summary>Kayit ekleyen/guncelleyen/silen stored procedure'leri calistirir.</summary>
    public static int CallNonQuery(string storedProcedure, params SqlParameter[] parameters)
    {
        using var connection = new SqlConnection(ConnectionString);
        using var command = new SqlCommand(storedProcedure, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        if (parameters.Length > 0) command.Parameters.AddRange(parameters);
        connection.Open();
        return command.ExecuteNonQuery();
    }

    /// <summary>Zorunlu parametre.</summary>
    public static SqlParameter P(string name, object value) => new(name, value);

    /// <summary>Bos birakilabilen metin parametresi (bos ise NULL gonderir).</summary>
    public static SqlParameter NullText(string name, string? value)
    {
        var parameter = new SqlParameter(name, SqlDbType.NVarChar, 200);
        parameter.Value = string.IsNullOrWhiteSpace(value) ? DBNull.Value : value.Trim();
        return parameter;
    }

    /// <summary>Bos birakilabilen tam sayi parametresi.</summary>
    public static SqlParameter NullInt(string name, int? value)
    {
        var parameter = new SqlParameter(name, SqlDbType.Int);
        parameter.Value = value.HasValue ? value.Value : DBNull.Value;
        return parameter;
    }

    /// <summary>Para tutari parametresi (DECIMAL(10,2)).</summary>
    public static SqlParameter Money(string name, decimal value)
    {
        return new SqlParameter(name, SqlDbType.Decimal)
        {
            Precision = 10,
            Scale = 2,
            Value = value
        };
    }
}
