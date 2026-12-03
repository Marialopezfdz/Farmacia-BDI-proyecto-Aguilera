using Microsoft.Data.Sqlite;
using SQLitePCL;

// INICIALIZAR SQLITE
Batteries.Init();

// CONECTAR A LA BASE DE DATOS
using var connection = new SqliteConnection("Data Source=farmacia.db");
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
    Console.WriteLine("7. Contar medicamentos");
    Console.WriteLine("8. Mostrar cada medicamento vendido");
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
        case "7":
            MostrarTotalMedicamentos(connection);
            break;
        case "8":
            ListarMedicamentosVendidos(connection);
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

// REGISTRAR PROVEEDOR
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

// LISTA DE PROVEEDORES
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

// REGISTRAR MEDICAMENTOS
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

// 4. LISTAR MEDICAMENTOS
static void ListarMedicamentos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        SELECT id_medicamento, nombre, tipo, precio, stock
        FROM Medicamento
        ORDER BY id_medicamento;";

    using var reader = cmd.ExecuteReader();
    Console.WriteLine("\n--- Medicamentos ---");

    bool hayDatos = false;
    while (reader.Read())
    {
        hayDatos = true;
        Console.WriteLine(
            $"{reader.GetInt32(0)} | {reader.GetString(1)} | {reader.GetString(2)} | ${reader.GetDouble(3):0.00} | Stock: {reader.GetInt32(4)}"
        );
    }

    if (!hayDatos)
    {
        Console.WriteLine("No hay medicamentos registrados.");
    }
}

// 5. REGISTRAR VENTA (inserta en Venta y Detalle_Venta, y descuenta stock)
static void RegistrarVenta(SqliteConnection connection)
{
    Console.Write("Fecha (YYYY-MM-DD, Enter para hoy): ");
    string? entradaFecha = Console.ReadLine();
    string fecha = string.IsNullOrWhiteSpace(entradaFecha)
        ? DateTime.Now.ToString("yyyy-MM-dd")
        : entradaFecha.Trim();

    Console.Write("ID del medicamento: ");
    if (!int.TryParse(Console.ReadLine(), out int idMedicamento))
    {
        Console.WriteLine("ID de medicamento no válido.");
        return;
    }

    Console.Write("Cantidad: ");
    if (!int.TryParse(Console.ReadLine(), out int cantidad) || cantidad <= 0)
    {
        Console.WriteLine("La cantidad debe ser mayor que 0.");
        return;
    }

    double precioUnitario = 0;
    int stockActual = 0;
    string nombreMedicamento = "";

    using (var consultaCmd = connection.CreateCommand())
    {
        consultaCmd.CommandText = @"
            SELECT nombre, precio, stock
            FROM Medicamento
            WHERE id_medicamento = $id;";
        consultaCmd.Parameters.AddWithValue("$id", idMedicamento);

        using var reader = consultaCmd.ExecuteReader();
        if (!reader.Read())
        {
            Console.WriteLine("No existe un medicamento con ese ID.");
            return;
        }

        nombreMedicamento = reader.GetString(0);
        precioUnitario = reader.GetDouble(1);
        stockActual = reader.GetInt32(2);
    }

    if (cantidad > stockActual)
    {
        Console.WriteLine($"Stock insuficiente para {nombreMedicamento}. Disponible: {stockActual}");
        return;
    }

    double totalVenta = cantidad * precioUnitario;

    long idVenta;
    using (var ventaCmd = connection.CreateCommand())
    {
        ventaCmd.CommandText = @"
            INSERT INTO Venta (fecha, total)
            VALUES ($fecha, $total);
            SELECT last_insert_rowid();";
        ventaCmd.Parameters.AddWithValue("$fecha", fecha);
        ventaCmd.Parameters.AddWithValue("$total", totalVenta);

        idVenta = Convert.ToInt64(ventaCmd.ExecuteScalar() ?? 0);
    }

    using (var detalleCmd = connection.CreateCommand())
    {
        detalleCmd.CommandText = @"
            INSERT INTO Detalle_Venta (id_venta, id_medicamento, cantidad, precio_unitario)
            VALUES ($idVenta, $idMedicamento, $cantidad, $precioUnitario);";
        detalleCmd.Parameters.AddWithValue("$idVenta", idVenta);
        detalleCmd.Parameters.AddWithValue("$idMedicamento", idMedicamento);
        detalleCmd.Parameters.AddWithValue("$cantidad", cantidad);
        detalleCmd.Parameters.AddWithValue("$precioUnitario", precioUnitario);
        detalleCmd.ExecuteNonQuery();
    }

    using (var stockCmd = connection.CreateCommand())
    {
        stockCmd.CommandText = @"
            UPDATE Medicamento
            SET stock = stock - $cantidad
            WHERE id_medicamento = $idMedicamento;";
        stockCmd.Parameters.AddWithValue("$cantidad", cantidad);
        stockCmd.Parameters.AddWithValue("$idMedicamento", idMedicamento);
        stockCmd.ExecuteNonQuery();
    }

    Console.WriteLine($"Venta #{idVenta} registrada ({nombreMedicamento} x{cantidad}). Total: ${totalVenta:0.00}");
}

// 6. LISTAR VENTAS (une Venta, Detalle_Venta y Medicamento)
static void ListarVentas(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();
    cmd.CommandText = @"
        SELECT v.id_venta, v.fecha, m.nombre, dv.cantidad, dv.precio_unitario, v.total
        FROM Venta AS v
        INNER JOIN Detalle_Venta AS dv ON dv.id_venta = v.id_venta
        INNER JOIN Medicamento AS m ON m.id_medicamento = dv.id_medicamento
        ORDER BY v.id_venta;";

    using var reader = cmd.ExecuteReader();
    Console.WriteLine("\n--- Ventas registradas ---");

    bool hayDatos = false;
    while (reader.Read())
    {
        hayDatos = true;
        Console.WriteLine(
            $"Venta #{reader.GetInt32(0)} | {reader.GetString(1)} | {reader.GetString(2)} | Cant: {reader.GetInt32(3)} | Unit: ${reader.GetDouble(4):0.00} | Total: ${reader.GetDouble(5):0.00}"
        );
    }

    if (!hayDatos)
    {
        Console.WriteLine("No hay ventas registradas.");
    }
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