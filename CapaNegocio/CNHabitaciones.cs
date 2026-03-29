using CapaDatos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaNegocio
{
<<<<<<< HEAD
    public class CNHabitaciones
    {
        CDHabitaciones _habitaciones = new CDHabitaciones();
        public DataTable ObtenerHabitacionesN()
        {
            return _habitaciones.ObtenerHabitaciones();
        }

        public bool agregar_habitaciones(int numero, string descripcion, int cant)
        {
            return _habitaciones.AgregarHabitacion(numero, descripcion, cant);
        }
        public bool modificar_habitaciones(int id, int numero, string descripcion, int cant)
        {
            return _habitaciones.ModificarHabitacion(id, numero, descripcion, cant);
        }
        public bool eliminar_habitaciones(int id)
        {
            return _habitaciones.EliminarHabitacion(id);
        }
    }

}

=======
    
    public class CNHabitaciones
    {
        CDHabitaciones _habitaciones = new CDHabitaciones();
        public DataTable ObtenerhabitacionesN()
        {
            return _habitaciones.ObtenerHabitaciones();
        }
    }
}
>>>>>>> 50847b7e3e9aee503ab8a9ccb61b036a0631470f
