using Microsoft.Data.SqlClient;

namespace AppForSEII.UIT.Shared
{
    public static class DbHelper
    {
        private const string ConnectionString =
            "Server=localhost\\SQLEXPRESS;Initial Catalog=AppForSEII_Web-26-27;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=30";

        // Inserta una impresora temporal y devuelve el Id que le asigna la base de datos
        public static int InsertImpresoraTemporal(string nombre)
        {
            DeleteImpresora(nombre);
            using var con = new SqlConnection(ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO Impresoras3Ds (Nombre, Modelo, Tipo, Descripcion, PrecioKilovatioHora, PrecioReserva)
                                OUTPUT INSERTED.Id
                                VALUES (@n, 'Temporal', 0, 'Impresora temporal para TC_16', 0.10, 5.00)";
            cmd.Parameters.AddWithValue("@n", nombre);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static void DeleteImpresora(string nombre)
        {
            using var con = new SqlConnection(ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"DELETE FROM LineasReservas WHERE Impresora3DId IN (SELECT Id FROM Impresoras3Ds WHERE Nombre = @n);
                                DELETE FROM Impresoras3Ds WHERE Nombre = @n;";
            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.ExecuteNonQuery();
        }

        public static void VaciarImpresoras()
        {
            using var con = new SqlConnection(ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Impresoras3Ds;";
            cmd.ExecuteNonQuery();
        }

        public static void RestaurarImpresoras()
        {
            InsertarSiNoExiste("crusa", "CR-10", 0,
                "Impresora 3D de gran formato con una superficie de impresión de 300 x 300 x 400 mm. Ideal para proyectos grandes y detallados.",
                0.15m, 10.0m);

            InsertarSiNoExiste("Elegoo Mars 2 Pro", "Elegoo Mars 2 Pro", 1,
                "Impresora 3D de resina con una resolución de 0.05 mm y una superficie de impresión de 129 x 80 x 160 mm. Ideal para modelos detallados y miniaturas.",
                0.20m, 12.0m);

            InsertarSiNoExiste("Nave Espacial", "Nave Espacial", 2,
                "Impresora 3D de polímero de alta precisión.",
                30.0m, 15.0m);
        }
        public static void PrepararEstadoTC18()
        {
            using var con = new SqlConnection(ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"DELETE FROM LineasReservas WHERE Impresora3DId IN (SELECT Id FROM Impresoras3Ds);
                                DELETE FROM Impresoras3Ds;";
            cmd.ExecuteNonQuery();

            RestaurarImpresoras();
        }

        private static void InsertarSiNoExiste(string nombre, string modelo, int tipo, string descripcion, decimal precioKWh, decimal precioReserva)
        {
            using var con = new SqlConnection(ConnectionString);
            con.Open();
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"IF NOT EXISTS (SELECT 1 FROM Impresoras3Ds WHERE Nombre = @n)
                                INSERT INTO Impresoras3Ds (Nombre, Modelo, Tipo, Descripcion, PrecioKilovatioHora, PrecioReserva)
                                VALUES (@n, @m, @t, @d, @k, @p);";
            cmd.Parameters.AddWithValue("@n", nombre);
            cmd.Parameters.AddWithValue("@m", modelo);
            cmd.Parameters.AddWithValue("@t", tipo);
            cmd.Parameters.AddWithValue("@d", descripcion);
            cmd.Parameters.AddWithValue("@k", precioKWh);
            cmd.Parameters.AddWithValue("@p", precioReserva);
            cmd.ExecuteNonQuery();
        }
    }
}