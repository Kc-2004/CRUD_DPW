<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Habitaciones.aspx.cs" Inherits="CapaPresentacion.Habitaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
<<<<<<< HEAD
            <h2>Agregar habitaciones</h2>
            <asp:Label ID="lblnumero" runat="server" Text="Número de habitación"></asp:Label><br />
            <asp:TextBox ID="txtnumero" runat="server"></asp:TextBox><br />
            <asp:Label ID="lbldescripcion" runat="server" Text="Descipción general"></asp:Label><br />
            <asp:TextBox ID="txtdescripcion" runat="server"></asp:TextBox><br />
            <asp:Label ID="lblcant" runat="server" Text="Cantidad de Huespedes permitidos"></asp:Label><br />
            <asp:TextBox ID="txtcant" runat="server"></asp:TextBox><br />
            <asp:Button ID="btnguardar" runat="server" Text="Guardar" OnClick="btnguardar_Click" />
            <br />

        </div>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" DataKeyNames="id_habitaciones" OnRowEditing="dgvHabitaciones_RowEditing"
           OnRowUpdating="dgvHabitaciones_RowUpdating"
           OnRowCancelingEdit ="dgvHabitaciones_RowCancelingEdit"
           OnRowDeleting="dgvHabitaciones_RowDeleting">
            <Columns>
                <asp:BoundField DataField="id_habitaciones" HeaderText="ID" />
                <asp:BoundField DataField="numero" HeaderText="#" />
                 <asp:BoundField DataField="descripcion" HeaderText="Descripción" />
                 <asp:BoundField DataField="cant_huespedes" HeaderText="Max-Personas" />
                   <asp:CommandField ShowEditButton="true" EditText="Editar" />
             <asp:CommandField ShowDeleteButton="true" DeleteText="Eliminar" />
                
=======
        </div>
        <asp:GridView ID="dgvHabitaciones" runat="server" AutoGenerateColumns="false">
            <Columns>
                <asp:BoundField DataField="id_habitaciones" HeaderText="ID" />
                <asp:BoundField DataField="numero" HeaderText="#" />
                <asp:BoundField DataField="descripcion" HeaderText="Descipción" />
                <asp:BoundField DataField="cant_huespedes" HeaderText="Max-Personas" />

>>>>>>> 50847b7e3e9aee503ab8a9ccb61b036a0631470f
            </Columns>
        </asp:GridView>
    </form>
</body>
</html>
