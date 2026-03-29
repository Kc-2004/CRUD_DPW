using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Web;
using System.Web.SessionState;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CapaPresentacion
{
    public partial class Personal : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           if (Session["usuario"]== null)
            {
                Response.Redirect("Default.aspx");
            }else
            {
                lblusuario.Text = Session["usuario"].ToString();
            }
        }

        protected void out_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Default.aspx");
        }

<<<<<<< HEAD
        protected void btnHabitaciones(object sender, EventArgs e)
=======
        protected void btnHabitaciones_Click(object sender, EventArgs e)
>>>>>>> 50847b7e3e9aee503ab8a9ccb61b036a0631470f
        {
            Response.Redirect("Habitaciones.aspx");
        }
    }
}