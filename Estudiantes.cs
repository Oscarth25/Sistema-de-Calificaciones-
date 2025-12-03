using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemadeCalificaiones
{
    public partial class Estudiantes : Form
    {
        public Estudiantes()
        {
            InitializeComponent();
        }

        

        private void btnCargar_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string queryEstudiante = "SELECT * FROM Estudiante;";

                using (SqlCommand cmd = new SqlCommand(queryEstudiante, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvEstudiantes.DataSource = dt;
                    }
                }

                connection.Close();
            }
        }
        private void LimpiarCampos()
        {
            textNombre.Clear();
            textApellido.Clear();
            textEmail.Clear();
            textTelefono.Clear();
            dtpNacimiento.Value = DateTime.Today;
            dgvEstudiantes.ClearSelection();
            textNombre.Focus();
        }
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(textNombre.Text) ||
                string.IsNullOrWhiteSpace(textApellido.Text) ||
                string.IsNullOrWhiteSpace(textEmail.Text))
            {
                MessageBox.Show("Por favor completa los campos obligatorios.");
                return;
            }

            try
            {
                
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = @"INSERT INTO Estudiante (Nombre, Apellido, FechaNacimiento, Email, Telefono)
                             VALUES (@Nombre, @Apellido, @FechaNacimiento, @Email, @Telefono)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", textNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Apellido", textApellido.Text.Trim());
                        cmd.Parameters.AddWithValue("@FechaNacimiento", dtpNacimiento.Value.Date);
                        cmd.Parameters.AddWithValue("@Email", textEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefono", textTelefono.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }

                    
                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Estudiante", connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvEstudiantes.DataSource = dt;

                    MessageBox.Show("Estudiante agregado correctamente.");
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar estudiante: " + ex.Message);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            
            if (dgvEstudiantes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un estudiante para eliminar.");
                return;
            }

            
            int idEstudiante = Convert.ToInt32(dgvEstudiantes.SelectedRows[0].Cells["Id"].Value);

            DialogResult confirm = MessageBox.Show("¿Estás seguro de que deseas eliminar este estudiante?", "Confirmar eliminación", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string deleteQuery = "DELETE FROM Estudiante WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idEstudiante);
                        cmd.ExecuteNonQuery();
                    }

                    
                    string selectQuery = "SELECT * FROM Estudiante";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvEstudiantes.DataSource = dt;
                    }

                    MessageBox.Show("Estudiante eliminado correctamente.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar estudiante: " + ex.Message);
            }

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            
            if (dgvEstudiantes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un estudiante para actualizar.");
                return;
            }

            
            if (string.IsNullOrWhiteSpace(textNombre.Text) ||
                string.IsNullOrWhiteSpace(textApellido.Text) ||
                string.IsNullOrWhiteSpace(textEmail.Text))
            {
                MessageBox.Show("Por favor completa los campos obligatorios: Nombre, Apellido y Email.");
                return;
            }

            
            int idEstudiante = Convert.ToInt32(dgvEstudiantes.SelectedRows[0].Cells["Id"].Value);

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string updateQuery = @"UPDATE Estudiante
                                   SET Nombre = @Nombre,
                                       Apellido = @Apellido,
                                       FechaNacimiento = @FechaNacimiento,
                                       Email = @Email,
                                       Telefono = @Telefono
                                   WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", textNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Apellido", textApellido.Text.Trim());
                        cmd.Parameters.AddWithValue("@FechaNacimiento", dtpNacimiento.Value.Date);
                        cmd.Parameters.AddWithValue("@Email", textEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Telefono", textTelefono.Text.Trim());
                        cmd.Parameters.AddWithValue("@Id", idEstudiante);

                        cmd.ExecuteNonQuery();
                    }

                    
                    string selectQuery = "SELECT * FROM Estudiante";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvEstudiantes.DataSource = dt;
                    }

                    MessageBox.Show("Estudiante actualizado correctamente.");
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar estudiante: " + ex.Message);
            }

        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivo CSV (*.csv)|*.csv";
            saveFileDialog.Title = "Guardar como CSV";
            saveFileDialog.FileName = "Estudiantes.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {

                        for (int i = 0; i < dgvEstudiantes.Columns.Count; i++)
                        {
                            sw.Write(dgvEstudiantes.Columns[i].HeaderText);
                            if (i < dgvEstudiantes.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();


                        foreach (DataGridViewRow row in dgvEstudiantes.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dgvEstudiantes.Columns.Count; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString());
                                    if (i < dgvEstudiantes.Columns.Count - 1)
                                        sw.Write(",");
                                }
                                sw.WriteLine();
                            }
                        }
                    }

                    MessageBox.Show("Datos exportados correctamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al exportar: " + ex.Message);
                }

            }

        }
    }
}
