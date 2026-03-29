using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class CDHabitaciones
    {
        public DataTable ObtenerHabitaciones()
        {
<<<<<<< HEAD
            DataTable dt = new DataTable();
            using (SqlConnection cn = Conexion.obtenerConexion())
            {
                cn.Open();
                using (SqlCommand cmd = new SqlCommand("Select * from habitaciones", cn))
=======

            DataTable dt = new DataTable();
            using(SqlConnection con = Conexion.obtenerConexion())
            {
                con.Open();
                using( SqlCommand cmd = new SqlCommand("Select * from habitaciones",
                    con))
>>>>>>> 50847b7e3e9aee503ab8a9ccb61b036a0631470f
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
<<<<<<< HEAD
            }
            return dt;
        }
        public bool AgregarHabitacion(int numero, string descripcion, int cantidad)
        {
            using (SqlConnection con = Conexion.obtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO habitaciones" + "(numero,descripcion,cant_huespedes) VALUES (@numero, @des, @cant)", con))
                {
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.Parameters.AddWithValue("@des", descripcion);
                    cmd.Parameters.AddWithValue("@cant", cantidad);
                    int filas = cmd.ExecuteNonQuery();
                    con.Close();
                    return filas > 0;
                }
            }

        }
        public bool ModificarHabitacion( int id, int numero, string descripcion, int cantidad)
        {
            using (SqlConnection con = Conexion.obtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE habitaciones SET " +
                    " numero=@numero, descripcion= @desc, cant_huespedes=@cant WHERE id_habitaciones= @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@numero", numero);
                    cmd.Parameters.AddWithValue("@desc", descripcion);
                    cmd.Parameters.AddWithValue("@cant", cantidad);

                    int filas = cmd.ExecuteNonQuery();
                    
                    con.Close();
                    
                    return filas > 0;
                }
            }
        }
        public bool EliminarHabitacion(int id)
        {
            using (SqlConnection con = Conexion.obtenerConexion())
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM habitaciones WHERE id_habitaciones=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                   
                    int filas = cmd.ExecuteNonQuery();

                    con.Close();
                    
                    return filas > 0;
                }
            }
        }
    }
}
=======
                con.Close();
            }
                return dt;
        }
    }
}
>>>>>>> 50847b7e3e9aee503ab8a9ccb61b036a0631470f
