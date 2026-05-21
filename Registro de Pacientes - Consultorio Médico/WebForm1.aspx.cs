using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace Registro_de_Pacientes___Consultorio_Médico
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarPacientes();
            }
        }
        // Cadena de conexión a la base de datos (ajusta según tu configuración)
        string connectionString = @"Server=axel2007\sqlexpress;Database=ConsultorioMedico;Integrated Security=True;";
        protected void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos())
            {
                GuardarPaciente();
                MostrarPacientes();
                LimpiarCampos();
            }
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            if (ValidarCampos() && !string.IsNullOrEmpty(txtId.Text))
            {
                ActualizarPaciente();
                MostrarPacientes();
                LimpiarCampos();
            }
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtId.Text))
            {
                EliminarPaciente();
                MostrarPacientes();
                LimpiarCampos();
            }
        }

        protected void btnMostrar_Click(object sender, EventArgs e)
        {
            MostrarPacientes();
        }
        protected void gvPacientes_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Obtener la fila seleccionada
            GridViewRow row = gvPacientes.SelectedRow;

            // Cargar los datos en los campos del formulario
            txtId.Text = row.Cells[1].Text; // Índice 1: Id
            txtNombre.Text = row.Cells[2].Text; // Índice 2: Nombre
            txtApellido.Text = row.Cells[3].Text; // Índice 3: Apellido
            ddlGenero.SelectedValue = row.Cells[4].Text; // Índice 4: Género
            txtFechaNacimiento.Text = row.Cells[5].Text; // Índice 5: Fecha de Nacimiento
            txtTelefono.Text = row.Cells[6].Text; // Índice 6: Teléfono
            txtEmail.Text = row.Cells[7].Text; // Índice 7: Email
            txtDireccion.Text = row.Cells[8].Text; // Índice 8: Dirección
            txtCiudad.Text = row.Cells[9].Text; // Índice 9: Ciudad
            txtMotivoConsulta.Text = row.Cells[10].Text; // Índice 10: Motivo de Consulta
        }
        // Metodos
        private void GuardarPaciente()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Pacientes
                                (Nombre, Apellido, Genero, FechaNacimiento, Telefono, Email, Direccion, Ciudad, MotivoConsulta)
                                VALUES
                                (@Nombre, @Apellido, @Genero, @FechaNacimiento, @Telefono, @Email, @Direccion, @Ciudad, @MotivoConsulta)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                command.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                command.Parameters.AddWithValue("@Genero", ddlGenero.SelectedValue);
                command.Parameters.AddWithValue("@FechaNacimiento", txtFechaNacimiento.Text);
                command.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                command.Parameters.AddWithValue("@Email", txtEmail.Text);
                command.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                command.Parameters.AddWithValue("@Ciudad", txtCiudad.Text);
                command.Parameters.AddWithValue("@MotivoConsulta", txtMotivoConsulta.Text);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        private void ActualizarPaciente()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Pacientes
                                SET Nombre = @Nombre,
                                    Apellido = @Apellido,
                                    Genero = @Genero,
                                    FechaNacimiento = @FechaNacimiento,
                                    Telefono = @Telefono,
                                    Email = @Email,
                                    Direccion = @Direccion,
                                    Ciudad = @Ciudad,
                                    MotivoConsulta = @MotivoConsulta
                                WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", txtId.Text);
                command.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                command.Parameters.AddWithValue("@Apellido", txtApellido.Text);
                command.Parameters.AddWithValue("@Genero", ddlGenero.SelectedValue);
                command.Parameters.AddWithValue("@FechaNacimiento", txtFechaNacimiento.Text);
                command.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                command.Parameters.AddWithValue("@Email", txtEmail.Text);
                command.Parameters.AddWithValue("@Direccion", txtDireccion.Text);
                command.Parameters.AddWithValue("@Ciudad", txtCiudad.Text);
                command.Parameters.AddWithValue("@MotivoConsulta", txtMotivoConsulta.Text);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        private void EliminarPaciente()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Pacientes WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", txtId.Text);

                connection.Open();
                command.ExecuteNonQuery();
                connection.Close();
            }
        }

        private void MostrarPacientes()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Pacientes";
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                gvPacientes.DataSource = dt;
                gvPacientes.DataBind();
            }
        }

        private void LimpiarCampos()
        {
            txtId.Text = "";
            txtNombre.Text = "";
            txtApellido.Text = "";
            ddlGenero.SelectedIndex = 0;
            txtFechaNacimiento.Text = "";
            txtTelefono.Text = "";
            txtEmail.Text = "";
            txtDireccion.Text = "";
            txtCiudad.Text = "";
            txtMotivoConsulta.Text = "";
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtNombre.Text) ||
                string.IsNullOrEmpty(txtApellido.Text) ||
                string.IsNullOrEmpty(ddlGenero.SelectedValue) ||
                string.IsNullOrEmpty(txtFechaNacimiento.Text))
            {
                Response.Write("<script>alert('Por favor, complete los campos obligatorios: Nombre, Apellido, Género y Fecha de Nacimiento.');</script>");
                return false;
            }
            return true;
        }
    }
}