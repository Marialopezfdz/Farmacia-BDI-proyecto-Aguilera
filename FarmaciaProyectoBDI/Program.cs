using Microsoft.Data.Sqlite;
using SQLitePCL;
using System.Globalization;

Batteries.Init();

using var connection = new SqliteConnection("Data Source=farmacia.db");

try
{
    connection.Open();

    Console.WriteLine("Conexion exitosa a farmacia.");

    InicializarBaseDeDatos(connection);

    bool salir = false;

    while (!salir)
    {
        Console.WriteLine("\n=================================");
        Console.WriteLine("       SISTEMA FARMACIA");
        Console.WriteLine("=================================");
        Console.WriteLine("1. Registrar proveedor");
        Console.WriteLine("2. Listar proveedores");
        Console.WriteLine("3. Registrar medicamento");
        Console.WriteLine("4. Listar medicamentos");
        Console.WriteLine("5. Registrar venta");
        Console.WriteLine("6. Listar ventas");
        Console.WriteLine("7. Contar medicamentos");
        Console.WriteLine("8. Mostrar medicamentos vendidos");
        Console.WriteLine("9. Editar proveedor");
        Console.WriteLine("10. Editar medicamento");
        Console.WriteLine("11. Eliminar proveedor");
        Console.WriteLine("12. Eliminar medicamento");
        Console.WriteLine("13. Consultar proveedor por ID");
        Console.WriteLine("14. Consultar medicamento por ID");
        Console.WriteLine("0. Salir");
        Console.WriteLine("=================================");
        Console.Write("Elige una opcion: ");

        string? opcion = Console.ReadLine();

        try
        {
            switch (opcion)
            {
                case "1": RegistrarProveedor(connection);
                    break;

                case "2": ListarProveedores(connection);
                    break;

                case "3": RegistrarMedicamento(connection);
                    break;

                case "4": ListarMedicamentos(connection);
                    break;

                case "5": RegistrarVenta(connection);
                    break;

                case "6": ListarVentas(connection);
                    break;

                case "7": MostrarTotalMedicamentos(connection);
                    break;

                case "8": ListarMedicamentosVendidos(connection);
                    break;

                case "9": EditarProveedor(connection);
                    break;

                case "10": EditarMedicamento(connection);
                    break;

                case "11": EliminarProveedor(connection);
                    break;

                case "12": EliminarMedicamento(connection);
                    break;

                case "13": ConsultarProveedorPorId(connection);
                    break;

                case "14": ConsultarMedicamentoPorId(connection);
                    break;

                case "0":
                    salir = true;
                    Console.WriteLine("Saliendo del sistema...");
                    break;

                default: Console.WriteLine("Opcion no valida.");
                break;
            }
        } catch (SqliteException ex) { Console.WriteLine($"Error de SQLite: {ex.Message}");
        } catch (Exception ex) { Console.WriteLine($"Error inesperado: {ex.Message}");
        }
    }
} catch (SqliteException ex) { Console.WriteLine($"Error de conexion o de base de datos SQLite: {ex.Message}");
} catch (Exception ex) { Console.WriteLine($"Error al iniciar el programa: {ex.Message}");
}

// INICIALIZAR BASE DE DATOS

static void InicializarBaseDeDatos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();

    cmd.CommandText = "PRAGMA foreign_keys = ON;";

    cmd.ExecuteNonQuery();
}

// 1. REGISTRAR PROVEEDOR

static void RegistrarProveedor(SqliteConnection connection)
{
    Console.Write("\nNombre del proveedor: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Telefono: ");
    string telefono = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine("El nombre es obligatorio.");
        return;
    }

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            INSERT INTO Proveedor (nombre, telefono)
            VALUES ($nombre, $telefono);";

        cmd.Parameters.AddWithValue("$nombre", nombre);
        cmd.Parameters.AddWithValue("$telefono", telefono);

        cmd.ExecuteNonQuery();

        Console.WriteLine("Proveedor registrado correctamente.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al registrar proveedor: {ex.Message}");
    }
}

// 2. LISTAR PROVEEDORES

static void ListarProveedores(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();

    cmd.CommandText = @"
        SELECT id_proveedor, nombre, telefono
        FROM Proveedor
        ORDER BY id_proveedor;";

    using var reader = cmd.ExecuteReader();

    Console.WriteLine("\n--- LISTA DE PROVEEDORES ---");

    bool hayDatos = false;

    while (reader.Read())
    {
        hayDatos = true;

        Console.WriteLine(
            $"{reader.GetInt32(0)} | " +
            $"{reader.GetString(1)} | " +
            $"{reader.GetString(2)}"
        );
    }

    if (!hayDatos) { Console.WriteLine("No hay proveedores registrados.");
    }
}

// 3. REGISTRAR MEDICAMENTO

static void RegistrarMedicamento(SqliteConnection connection)
{
    Console.Write("\nNombre del medicamento: ");
    string nombre = Console.ReadLine() ?? "";

    Console.Write("Tipo: ");
    string tipo = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine("El nombre es obligatorio.");
        return;
    }

    Console.Write("Precio: ");

    if (!double.TryParse(
        Console.ReadLine(),
        NumberStyles.Any,
        CultureInfo.CurrentCulture,
        out double precio) || precio < 0)
    {
        Console.WriteLine("Precio no valido.");
        return;
    }

    Console.Write("Stock inicial: ");

    if (!int.TryParse(Console.ReadLine(), out int stock)
        || stock < 0)
    {
        Console.WriteLine("Stock no valido.");
        return;
    }

    try
    {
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
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al registrar medicamento: {ex.Message}");
    }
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

    Console.WriteLine("\n--- LISTA DE MEDICAMENTOS ---");

    bool hayDatos = false;

    while (reader.Read())
    {
        hayDatos = true;

        Console.WriteLine(
            $"{reader.GetInt32(0)} | " +
            $"{reader.GetString(1)} | " +
            $"{reader.GetString(2)} | " +
            $"${reader.GetDouble(3):0.00} | " +
            $"Stock: {reader.GetInt32(4)}"
        );
    }

    if (!hayDatos) { Console.WriteLine("No hay medicamentos registrados.");
    }
}

// 5. EDITAR PROVEEDOR

static void EditarProveedor(SqliteConnection connection)
{
    Console.Write("\nID del proveedor que deseas editar: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    string nombreActual;
    string telefonoActual;

    using (var consulta = connection.CreateCommand())
    {
        consulta.CommandText = @"
            SELECT nombre, telefono
            FROM Proveedor
            WHERE id_proveedor = $id;";

        consulta.Parameters.AddWithValue("$id", id);

        using var reader = consulta.ExecuteReader();

        if (!reader.Read())
        {
            Console.WriteLine("No existe un proveedor con ese ID.");
            return;
        }

        nombreActual = reader.GetString(0);
        telefonoActual = reader.GetString(1);
    }

    Console.WriteLine("\n--- DATOS ACTUALES ---");
    Console.WriteLine($"Nombre: {nombreActual}");
    Console.WriteLine($"Telefono: {telefonoActual}");

    Console.WriteLine("\nPresiona ENTER para conservar el dato actual.");

    Console.Write("Nuevo nombre: ");
    string nombreNuevo = Console.ReadLine() ?? "";

    Console.Write("Nuevo telefono: ");
    string telefonoNuevo = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nombreNuevo))
        nombreNuevo = nombreActual;

    if (string.IsNullOrWhiteSpace(telefonoNuevo))
        telefonoNuevo = telefonoActual;

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            UPDATE Proveedor
            SET nombre = $nombre,
                telefono = $telefono
            WHERE id_proveedor = $id;";

        cmd.Parameters.AddWithValue("$nombre", nombreNuevo);
        cmd.Parameters.AddWithValue("$telefono", telefonoNuevo);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();

        Console.WriteLine("Proveedor actualizado correctamente.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al editar proveedor: {ex.Message}");
    }
}

// 6. EDITAR MEDICAMENTO

static void EditarMedicamento(SqliteConnection connection)
{
    Console.Write("\nID del medicamento que deseas editar: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    string nombreActual;
    string tipoActual;
    double precioActual;
    int stockActual;

    using (var consulta = connection.CreateCommand())
    {
        consulta.CommandText = @"
            SELECT nombre, tipo, precio, stock
            FROM Medicamento
            WHERE id_medicamento = $id;";

        consulta.Parameters.AddWithValue("$id", id);

        using var reader = consulta.ExecuteReader();

        if (!reader.Read())
        {
            Console.WriteLine("No existe un medicamento con ese ID.");
            return;
        }

        nombreActual = reader.GetString(0);
        tipoActual = reader.GetString(1);
        precioActual = reader.GetDouble(2);
        stockActual = reader.GetInt32(3);
    }

    Console.WriteLine("\n--- DATOS ACTUALES ---");
    Console.WriteLine($"Nombre: {nombreActual}");
    Console.WriteLine($"Tipo: {tipoActual}");
    Console.WriteLine($"Precio: ${precioActual:0.00}");
    Console.WriteLine($"Stock: {stockActual}");

    Console.WriteLine("\nPresiona ENTER para conservar el dato actual.");

    Console.Write("Nuevo nombre: ");
    string nombreNuevo = Console.ReadLine() ?? "";

    Console.Write("Nuevo tipo: ");
    string tipoNuevo = Console.ReadLine() ?? "";

    Console.Write("Nuevo precio: ");
    string entradaPrecio = Console.ReadLine() ?? "";

    Console.Write("Nuevo stock: ");
    string entradaStock = Console.ReadLine() ?? "";

    if (string.IsNullOrWhiteSpace(nombreNuevo))
        nombreNuevo = nombreActual;

    if (string.IsNullOrWhiteSpace(tipoNuevo))
        tipoNuevo = tipoActual;

    double precioNuevo = precioActual;

    if (!string.IsNullOrWhiteSpace(entradaPrecio))
    {
        if (!double.TryParse(
            entradaPrecio,
            NumberStyles.Any,
            CultureInfo.CurrentCulture,
            out precioNuevo) || precioNuevo < 0)
        {
            Console.WriteLine("Precio no valido. No se realizaron cambios.");
            return;
        }
    }

    int stockNuevo = stockActual;

    if (!string.IsNullOrWhiteSpace(entradaStock))
    {
        if (!int.TryParse(entradaStock, out stockNuevo)
            || stockNuevo < 0)
        {
            Console.WriteLine("Stock no valido. No se realizaron cambios.");
            return;
        }
    }

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            UPDATE Medicamento
            SET nombre = $nombre,
                tipo = $tipo,
                precio = $precio,
                stock = $stock
            WHERE id_medicamento = $id;";

        cmd.Parameters.AddWithValue("$nombre", nombreNuevo);
        cmd.Parameters.AddWithValue("$tipo", tipoNuevo);
        cmd.Parameters.AddWithValue("$precio", precioNuevo);
        cmd.Parameters.AddWithValue("$stock", stockNuevo);
        cmd.Parameters.AddWithValue("$id", id);

        cmd.ExecuteNonQuery();

        Console.WriteLine("Medicamento actualizado correctamente.");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al editar medicamento: {ex.Message}");
    }
}

// 7. ELIMINAR PROVEEDOR

static void EliminarProveedor(SqliteConnection connection)
{
    Console.Write("\nID del proveedor que deseas eliminar: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    Console.Write("¿Estas seguro de eliminarlo? (S/N): ");

    string confirmacion = Console.ReadLine() ?? "";

    if (confirmacion.Trim().ToUpperInvariant() != "S")
    {
        Console.WriteLine("Operacion cancelada.");
        return;
    }

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            DELETE FROM Proveedor
            WHERE id_proveedor = $id;";

        cmd.Parameters.AddWithValue("$id", id);

        int filas = cmd.ExecuteNonQuery();

        if (filas > 0) { Console.WriteLine("Proveedor eliminado correctamente.");
        } else { Console.WriteLine("No existe un proveedor con ese ID.");
        }
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al eliminar proveedor: {ex.Message}");
    }
}

// 8. ELIMINAR MEDICAMENTO

static void EliminarMedicamento(SqliteConnection connection)
{
    Console.Write("\nID del medicamento que deseas eliminar: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    Console.Write("¿Estas seguro de eliminarlo? (S/N): ");

    string confirmacion = Console.ReadLine() ?? "";

    if (confirmacion.Trim().ToUpperInvariant() != "S")
    {
        Console.WriteLine("Operacion cancelada.");
        return;
    }

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            DELETE FROM Medicamento
            WHERE id_medicamento = $id;";

        cmd.Parameters.AddWithValue("$id", id);

        int filas = cmd.ExecuteNonQuery();

        if (filas > 0) { Console.WriteLine("Medicamento eliminado correctamente.");
        } else { Console.WriteLine("No existe un medicamento con ese ID.");
        }
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al eliminar medicamento: {ex.Message}");
    }
}

// 13. CONSULTAR PROVEEDOR POR ID

static void ConsultarProveedorPorId(SqliteConnection connection)
{
    Console.Write("\nID del proveedor: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            SELECT id_proveedor, nombre, telefono
            FROM Proveedor
            WHERE id_proveedor = $id;";

        cmd.Parameters.AddWithValue("$id", id);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
        {
            Console.WriteLine("No existe un proveedor con ese ID.");
            return;
        }

        Console.WriteLine("\n--- DATOS DEL PROVEEDOR ---");
        Console.WriteLine($"ID:       {reader.GetInt32(0)}");
        Console.WriteLine($"Nombre:   {reader.GetString(1)}");
        Console.WriteLine($"Telefono: {reader.GetString(2)}");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al consultar proveedor: {ex.Message}");
    }
}

// 14. CONSULTAR MEDICAMENTO POR ID

static void ConsultarMedicamentoPorId(SqliteConnection connection)
{
    Console.Write("\nID del medicamento: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("ID no valido.");
        return;
    }

    try
    {
        using var cmd = connection.CreateCommand();

        cmd.CommandText = @"
            SELECT id_medicamento, nombre, tipo, precio, stock
            FROM Medicamento
            WHERE id_medicamento = $id;";

        cmd.Parameters.AddWithValue("$id", id);

        using var reader = cmd.ExecuteReader();

        if (!reader.Read())
        {
            Console.WriteLine("No existe un medicamento con ese ID.");
            return;
        }

        Console.WriteLine("\n--- DATOS DEL MEDICAMENTO ---");
        Console.WriteLine($"ID:     {reader.GetInt32(0)}");
        Console.WriteLine($"Nombre: {reader.GetString(1)}");
        Console.WriteLine($"Tipo:   {reader.GetString(2)}");
        Console.WriteLine($"Precio: ${reader.GetDouble(3):0.00}");
        Console.WriteLine($"Stock:  {reader.GetInt32(4)}");
    }
    catch (SqliteException ex)
    {
        Console.WriteLine($"Error de SQLite al consultar medicamento: {ex.Message}");
    }
}

// 9. REGISTRAR VENTA CON TRANSACCION

static void RegistrarVenta(SqliteConnection connection)
{
    Console.Write("\nFecha (YYYY-MM-DD, ENTER para hoy): ");

    string? entradaFecha = Console.ReadLine();

    string fecha = string.IsNullOrWhiteSpace(entradaFecha)
        ? DateTime.Now.ToString("yyyy-MM-dd")
        : entradaFecha.Trim();

    if (!DateTime.TryParseExact(
        fecha,
        "yyyy-MM-dd",
        CultureInfo.InvariantCulture,
        DateTimeStyles.None,
        out _))
    {
        Console.WriteLine("Fecha no valida.");
        return;
    }

    Console.Write("ID del medicamento: ");

    if (!int.TryParse(Console.ReadLine(), out int idMedicamento))
    {
        Console.WriteLine("ID de medicamento no valido.");
        return;
    }

    Console.Write("Cantidad: ");

    if (!int.TryParse(Console.ReadLine(), out int cantidad)
        || cantidad <= 0)
    {
        Console.WriteLine("La cantidad debe ser mayor que cero.");
        return;
    }

    double precioUnitario;
    int stockActual;
    string nombreMedicamento;

    // CONSULTAR MEDICAMENTO

    using (var consulta = connection.CreateCommand())
    {
        consulta.CommandText = @"
            SELECT nombre, precio, stock
            FROM Medicamento
            WHERE id_medicamento = $id;";

        consulta.Parameters.AddWithValue("$id", idMedicamento);

        using var reader = consulta.ExecuteReader();

        if (!reader.Read())
        {
            Console.WriteLine("No existe un medicamento con ese ID.");
            return;
        }

        nombreMedicamento = reader.GetString(0);
        precioUnitario = reader.GetDouble(1);
        stockActual = reader.GetInt32(2);
    }

    // COMPROBAR STOCK

    if (cantidad > stockActual)
    {
        Console.WriteLine(
            $"Stock insuficiente para {nombreMedicamento}. " +
            $"Disponible: {stockActual}"
        );

        return;
    }

    double totalVenta = cantidad * precioUnitario;

    // INICIAR TRANSACCION

    using var transaction = connection.BeginTransaction();

    try
    {
        long idVenta;

        // INSERTAR VENTA

        using (var ventaCmd = connection.CreateCommand())
        {
            ventaCmd.Transaction = transaction;

            ventaCmd.CommandText = @"
                INSERT INTO Venta (fecha, total)
                VALUES ($fecha, $total);

                SELECT last_insert_rowid();";

            ventaCmd.Parameters.AddWithValue("$fecha", fecha);
            ventaCmd.Parameters.AddWithValue("$total", totalVenta);

            idVenta = Convert.ToInt64(
                ventaCmd.ExecuteScalar() ?? 0
            );
        }

        // INSERTAR DETALLE DE VENTA

        using (var detalleCmd = connection.CreateCommand())
        {
            detalleCmd.Transaction = transaction;

            detalleCmd.CommandText = @"
                INSERT INTO Detalle_Venta
                (id_venta, id_medicamento, cantidad, precio_unitario)
                VALUES
                ($idVenta, $idMedicamento, $cantidad, $precioUnitario);";

            detalleCmd.Parameters.AddWithValue("$idVenta", idVenta);
            detalleCmd.Parameters.AddWithValue("$idMedicamento", idMedicamento);
            detalleCmd.Parameters.AddWithValue("$cantidad", cantidad);
            detalleCmd.Parameters.AddWithValue("$precioUnitario", precioUnitario);

            detalleCmd.ExecuteNonQuery();
        }

        // DESCONTAR STOCK

        using (var stockCmd = connection.CreateCommand())
        {
            stockCmd.Transaction = transaction;

            stockCmd.CommandText = @"
                UPDATE Medicamento
                SET stock = stock - $cantidad
                WHERE id_medicamento = $idMedicamento
                AND stock >= $cantidad;";

            stockCmd.Parameters.AddWithValue("$cantidad", cantidad);
            stockCmd.Parameters.AddWithValue("$idMedicamento", idMedicamento);

            if (stockCmd.ExecuteNonQuery() != 1)
            {
                throw new InvalidOperationException(
                    "No fue posible actualizar el stock."
                );
            }
        }

        // CONFIRMAR TRANSACCION

        transaction.Commit();

        Console.WriteLine("\nVenta registrada correctamente.");
        Console.WriteLine($"Numero de venta: {idVenta}");
        Console.WriteLine($"Medicamento: {nombreMedicamento}");
        Console.WriteLine($"Cantidad: {cantidad}");
        Console.WriteLine($"Precio unitario: ${precioUnitario:0.00}");
        Console.WriteLine($"Total: ${totalVenta:0.00}");
    }
    catch (SqliteException ex)
    {
        try { transaction.Rollback();
        } catch { // La transaccion pudo haber finalizado.
        }

        Console.WriteLine($"Error de SQLite al registrar la venta: {ex.Message}");
    }
    catch (Exception ex)
    {
        try { transaction.Rollback();
        } catch { // La transaccion pudo haber finalizado.
        }

        Console.WriteLine($"Error al registrar la venta: {ex.Message}");
    }
}

// 10. LISTAR VENTAS

static void ListarVentas(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();

    cmd.CommandText = @"
        SELECT v.id_venta, v.fecha, m.nombre,
               dv.cantidad, dv.precio_unitario, v.total
        FROM Venta AS v
        INNER JOIN Detalle_Venta AS dv
            ON dv.id_venta = v.id_venta
        INNER JOIN Medicamento AS m
            ON m.id_medicamento = dv.id_medicamento
        ORDER BY v.id_venta;";

    using var reader = cmd.ExecuteReader();

    Console.WriteLine("\n--- VENTAS REGISTRADAS ---");

    bool hayDatos = false;

    while (reader.Read())
    {
        hayDatos = true;

        Console.WriteLine(
            $"Venta #{reader.GetInt32(0)} | " +
            $"{reader.GetString(1)} | " +
            $"{reader.GetString(2)} | " +
            $"Cantidad: {reader.GetInt32(3)} | " +
            $"Unitario: ${reader.GetDouble(4):0.00} | " +
            $"Total: ${reader.GetDouble(5):0.00}"
        );
    }

    if (!hayDatos) { Console.WriteLine("No hay ventas registradas.");
    }
}

// 11. CONTAR MEDICAMENTOS

static void MostrarTotalMedicamentos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();

    cmd.CommandText = "SELECT COUNT(*) FROM Medicamento;";

    object? resultado = cmd.ExecuteScalar();

    long total = Convert.ToInt64(resultado ?? 0);

    Console.WriteLine($"\nTotal de medicamentos registrados: {total}");
}

// 12. MOSTRAR MEDICAMENTOS VENDIDOS

static void ListarMedicamentosVendidos(SqliteConnection connection)
{
    using var cmd = connection.CreateCommand();

    cmd.CommandText = @"
        SELECT v.id_venta, v.fecha, m.nombre,
               dv.cantidad, dv.precio_unitario
        FROM Venta AS v
        INNER JOIN Detalle_Venta AS dv
            ON dv.id_venta = v.id_venta
        INNER JOIN Medicamento AS m
            ON m.id_medicamento = dv.id_medicamento
        ORDER BY v.id_venta;";

    using var reader = cmd.ExecuteReader();

    Console.WriteLine("\n--- MEDICAMENTOS VENDIDOS ---");

    bool hayDatos = false;

    while (reader.Read())
    {
        hayDatos = true;

        Console.WriteLine(
            $"Venta #{reader.GetInt32(0)} | " +
            $"{reader.GetString(1)} | " +
            $"{reader.GetString(2)} | " +
            $"Cantidad: {reader.GetInt32(3)} | " +
            $"Precio: ${reader.GetDouble(4):0.00}"
        );
    }

    if (!hayDatos) {Console.WriteLine("No hay medicamentos vendidos.");
    }
}
