using Microsoft.Data.SqlClient;
using System.Data;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();


// ==================================================
// DATOS DE CONEXIÓN
// ==================================================

string servidor = "192.168.1.29,1433";
string baseDatos = "dbTaller2010";
string usuario = "Practicas";
string contraseña = "Pr4ct1cas";

string cadenaConexion =
    $"Server={servidor};" +
    $"Database={baseDatos};" +
    $"User Id={usuario};" +
    $"Password={contraseña};" +
    "TrustServerCertificate=True;" +
    "Connection Timeout=5;";


// ==================================================
// PRUEBA 1 - API
// ==================================================

app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        prueba = 1,
        estado = "OK",
        mensaje = "La API C# está funcionando"
    });
});


// ==================================================
// PRUEBA 2 - INFORMACIÓN DE CONFIGURACIÓN
// ==================================================

app.MapGet("/api/configuracion", () =>
{
    return Results.Ok(new
    {
        prueba = 2,
        servidor = servidor,
        baseDatos = baseDatos,
        usuario = usuario,
        mensaje = "Configuración cargada"
    });
});


// ==================================================
// PRUEBA 3 - CONEXIÓN SQL SERVER
// ==================================================

app.MapGet("/api/conexion", async () =>
{
    try
    {
        using var conexion =
            new SqlConnection(cadenaConexion);

        await conexion.OpenAsync();

        return Results.Ok(new
        {
            prueba = 3,
            estado = "OK",
            mensaje = "Conexión con SQL Server correcta"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new
        {
            prueba = 3,
            estado = "ERROR",
            mensaje = "Falló la conexión con SQL Server",
            error = ex.Message
        });
    }
});


// ==================================================
// PRUEBA 4 - CONSULTA SIMPLE
// ==================================================

app.MapGet("/api/prueba-sql", async () =>
{
    try
    {
        using var conexion =
            new SqlConnection(cadenaConexion);

        await conexion.OpenAsync();

        using var comando =
            new SqlCommand(
                "SELECT @@SERVERNAME AS servidor, DB_NAME() AS baseDatos, SYSTEM_USER AS usuario",
                conexion
            );

        using var lector =
            await comando.ExecuteReaderAsync();

        if (await lector.ReadAsync())
        {
            return Results.Ok(new
            {
                prueba = 4,
                estado = "OK",
                servidor = lector["servidor"],
                baseDatos = lector["baseDatos"],
                usuario = lector["usuario"]
            });
        }

        return Results.BadRequest(new
        {
            prueba = 4,
            estado = "ERROR",
            mensaje = "SQL Server no devolvió datos"
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new
        {
            prueba = 4,
            estado = "ERROR",
            mensaje = "Falló la consulta SQL",
            error = ex.Message
        });
    }
});


// ==================================================
// PRUEBA 5 - PROCEDIMIENTO ALMACENADO
// ==================================================

app.MapGet("/api/tablas", async () =>
{
    try
    {
        using var conexion =
            new SqlConnection(cadenaConexion);

        await conexion.OpenAsync();

        using var comando =
            new SqlCommand(
                "sp_listardatbla",
                conexion
            );

        comando.CommandType =
            CommandType.StoredProcedure;

        using var lector =
            await comando.ExecuteReaderAsync();

        var resultados =
            new List<Dictionary<string, object?>>();

        while (await lector.ReadAsync())
        {
            var fila =
                new Dictionary<string, object?>();

            for (int i = 0; i < lector.FieldCount; i++)
            {
                fila[lector.GetName(i)] =
                    lector.IsDBNull(i)
                        ? null
                        : lector.GetValue(i);
            }

            resultados.Add(fila);
        }

        return Results.Ok(new
        {
            prueba = 5,
            estado = "OK",
            cantidad = resultados.Count,
            datos = resultados
        });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new
        {
            prueba = 5,
            estado = "ERROR",
            mensaje =
                "Falló sp_listardatbla",
            error = ex.Message
        });
    }
});


app.Run();