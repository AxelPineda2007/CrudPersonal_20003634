<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Registro_de_Pacientes___Consultorio_Médico.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <title>Registro de Pacientes - Consultorio Médico</title>
    <style type="text/css">
        body {
            font-family: Arial;
            margin: 20px;
        }
        h1 {
            text-align: center;
            color: #2c3e50;
        }
        .form-container {
            width: 50%;
            margin: 0 auto;
            border: 1px solid #ccc;
            padding: 20px;
            border-radius: 5px;
            background-color: #f9f9f9;
        }
        .form-group {
            margin-bottom: 15px;
        }
        label {
            display: inline-block;
            width: 120px;
            font-weight: bold;
        }
        input[type="text"], input[type="email"], input[type="date"], select {
            width: 250px;
            padding: 5px;
        }
        .buttons {
            margin-top: 20px;
            text-align: center;
        }
        button {
            padding: 8px 15px;
            margin: 0 5px;
            cursor: pointer;
        }
        .gridview {
            width: 80%;
            margin: 20px auto;
            border-collapse: collapse;
        }
        .gridview th {
            background-color: #2c3e50;
            color: white;
            padding: 10px;
            text-align: left;
        }
        .gridview td {
            padding: 8px;
            border: 1px solid #ddd;
        }
        .gridview tr:nth-child(even) {
            background-color: #f2f2f2;
        }
    </style>
        <div>
            <h1>REGISTRO DE PACIENTES</h1>
            <div class="form-container">
                <div class="form-group">
                    <label for="txtId">Id:</label>
                    <asp:TextBox ID="txtId" runat="server" ReadOnly="true"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtNombre">Nombre:</label>
                    <asp:TextBox ID="txtNombre" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtApellido">Apellido:</label>
                    <asp:TextBox ID="txtApellido" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="ddlGenero">Género:</label>
                    <asp:DropDownList ID="ddlGenero" runat="server">
                        <asp:ListItem Text="Masculino" Value="Masculino"></asp:ListItem>
                        <asp:ListItem Text="Femenino" Value="Femenino"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="form-group">
                    <label for="txtFechaNacimiento">Fecha de Nacimiento:</label>
                    <asp:TextBox ID="txtFechaNacimiento" runat="server" TextMode="Date"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtTelefono">Teléfono:</label>
                    <asp:TextBox ID="txtTelefono" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtEmail">Email:</label>
                    <asp:TextBox ID="txtEmail" runat="server" TextMode="Email"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtDireccion">Dirección:</label>
                    <asp:TextBox ID="txtDireccion" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtCiudad">Ciudad:</label>
                    <asp:TextBox ID="txtCiudad" runat="server"></asp:TextBox>
                </div>
                <div class="form-group">
                    <label for="txtMotivoConsulta">Motivo de Consulta:</label>
                    <asp:TextBox ID="txtMotivoConsulta" runat="server" TextMode="MultiLine" Rows="3"></asp:TextBox>
                </div>
                <div class="buttons">
                    <asp:Button ID="btnNuevo" runat="server" Text="Nuevo" OnClick="btnNuevo_Click" />
                    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
                    <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
                    <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" />
                    <asp:Button ID="btnMostrar" runat="server" Text="Mostrar" OnClick="btnMostrar_Click" />
                </div>
            </div>
            <asp:GridView ID="gvPacientes" runat="server" AutoGenerateSelectButton="true" OnSelectedIndexChanged="gvPacientes_SelectedIndexChanged" CssClass="gridview">
                <Columns>
                    <asp:CommandField ShowSelectButton="true" SelectText="Seleccionar" />
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
