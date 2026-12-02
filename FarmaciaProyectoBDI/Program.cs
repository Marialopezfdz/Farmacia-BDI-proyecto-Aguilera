using Microsoft.Data.Sqlite;
using SQLitePCL;


// INICIALIZAR SQLITE
Batteries.Init();

//  CONECTAR A LA BASE DE DATOS
using var connection = new SqliteConnection(
    "Data Source=farmacia.db");

connection.Open();

Console.WriteLine("Conexion exitosa a farmacia");

InicializarBaseDeDatos(connection);
bool salir = false;
while (!salir)
{
    Console.WriteLine("\n=== SISTEMA FARMACIA ===");
    Console.WriteLine("1. Registrar proveedor");
    Console.WriteLine("2. Listar proveedores");
    Console.WriteLine("3. Registrar medicamento");
    Console.WriteLine("4. Listar medicamentos");
    Console.WriteLine("5. Registrar venta");
    Console.WriteLine("6. Listar ventas");
    Console.WriteLine("0. Salir");
    Console.Write("Elige una opción: ");

    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            RegistrarProveedor(connection);
            break;
        case "2":
            ListarProveedores(connection);
            break;
        case "3":
            RegistrarMedicamento(connection);
            break;

        case "4":
            ListarMedicamentos(connection);
            break;
        case "5":
            RegistrarVenta(connection);
            break;
        case "6":
            ListarVentas(connection);
            break;
        case "0":
            salir = true;
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}
static void InicializarBaseDeDatos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();
    cmd.CommandText = "PRAGMA foreign_keys = ON;";
    cmd.ExecuteNonQuery();
}

//REGISTRAR PROVEEDOR
static void RegistrarProveedor(SqliteConnection connection)
{
    Console.Write("Nombre del proveedor: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Teléfono: ");
    string telefono = Console.ReadLine() ?? "";

    using var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        INSERT INTO Proveedor (nombre, telefono)
        VALUES ($nombre, $telefono);";
    cmd.Parameters.AddWithValue("$nombre", nombre);
    cmd.Parameters.AddWithValue("$telefono", telefono);
    cmd.ExecuteNonQuery();

    Console.WriteLine("Proveedor registrado correctamente.");
}
//LISTA DE PROVEEDORES
static void ListarProveedores(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();
    cmd.CommandText = "SELECT id_proveedor, nombre, telefono FROM Proveedor;";

    using var reader = cmd.ExecuteReader();
    Console.WriteLine("\n--- Proveedores ---");
    while (reader.Read())
    {
        Console.WriteLine($"{reader.GetInt32(0)} | {reader.GetString(1)} | {reader.GetString(2)}");
    }
}

//REGISTAR MEDICAMENTOS
static void RegistrarMedicamento(SqliteConnection connection)
{
    Console.Write("Nombre del medicamento: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Tipo: ");
    string tipo = Console.ReadLine() ?? "";

    Console.Write("Precio: ");
    double precio = double.Parse(Console.ReadLine() ?? "0");

    Console.Write("Stock inicial: ");
    int stock = int.Parse(Console.ReadLine() ?? "0");

    using var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        INSERT INTO Medicamento (nombre, tipo, precio, stock)
        VALUES ($nombre, $tipo, $precio, $stock);";

    cmd.Parameters.AddWithValue("$nombre", nombre);
    cmd.Parameters.AddWithValue("$tipo", tipo);
    cmd.Parameters.AddWithValue("$precio", precio);
    cmd.Parameters.AddWithValue("$stock", stock);
    cmd.ExecuteNonQuery();

    Console.WriteLine("Medicamento registrado correctamente.");
}
// CONTAR MEDICAMENTOS
static void MostrarTotalMedicamentos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM Medicamento;";

    object? resultado = cmd.ExecuteScalar();
    long total = Convert.ToInt64(resultado ?? 0);

    Console.WriteLine($"\nTotal de medicamentos registrados: {total}");
}

// MOSTRAR CADA MEDICAMENTO VENDIDO
static void ListarMedicamentosVendidos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        SELECT v.id_venta, v.fecha, m.nombre, dv.cantidad, dv.precio_unitario
        FROM Venta AS v
        INNER JOIN Detalle_Venta AS dv ON dv.id_venta = v.id_venta
        INNER JOIN Medicamento AS m ON m.id_medicamento = dv.id_medicamento
        ORDER BY v.id_venta;";

    using var reader = cmd.ExecuteReader();
    Console.WriteLine("\n--- Detalle de medicamentos vendidos ---");
    while (reader.Read())
    {
        Console.WriteLine(
            $"Venta #{reader.GetInt32(0)} | {reader.GetString(1)} | {reader.GetString(2)} | Cant: {reader.GetInt32(3)} | ${reader.GetDouble(4):0.00}"
        );
    }
}