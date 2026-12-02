using Microsoft.Data.Sqlite;
using SQLitePCL;
using static System.Runtime.InteropServices.JavaScript.JSType;

// INICIALIZAR SQLITE
Batteries.Init();

//  CONECTAR A LA BASE DE DATOS
using var connection = new SqliteConnection(
    "Data Source=farmacia.db");

connection.Open();

Console.WriteLine("Conexion exitosa a farmacia");
