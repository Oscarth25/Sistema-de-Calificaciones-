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
    public partial class Materias : Form
    {
        public Materias()
        {
            InitializeComponent();
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string queryMateria = "SELECT * FROM Materia;";

                using (SqlCommand cmd = new SqlCommand(queryMateria, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvMaterias.DataSource = dt;
                    }
                }

                connection.Close();
            }
        }

        private void LimpiarCampos()
            {
            textNombre.Clear();
            textCodigo.Clear();
            textCreditos.Clear();
            dgvMaterias.ClearSelection();
            textNombre.Focus();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textNombre.Text))
            {
                MessageBox.Show("Por favor completa el campo obligatorio: Nombre.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = @"INSERT INTO Materia (Nombre, Codigo, Creditos)
                             VALUES (@Nombre, @Codigo, @Creditos)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", textNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Codigo", string.IsNullOrWhiteSpace(textCodigo.Text) ? (object)DBNull.Value : textCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Creditos", string.IsNullOrWhiteSpace(textCreditos.Text) ? (object)DBNull.Value : Convert.ToInt32(textCreditos.Text));

                        cmd.ExecuteNonQuery();
                    }

                    
                    string selectQuery = "SELECT * FROM Materia";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvMaterias.DataSource = dt;
                    }

                    MessageBox.Show("Materia agregada correctamente.");
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar materia: " + ex.Message);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvMaterias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una materia para eliminar.");
                return;
            }

            int idMateria = Convert.ToInt32(dgvMaterias.SelectedRows[0].Cells["Id"].Value);

            DialogResult confirm = MessageBox.Show("¿Deseas eliminar esta materia?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = "DELETE FROM Materia WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idMateria);
                        cmd.ExecuteNonQuery();
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Materia", connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvMaterias.DataSource = dt;

                    MessageBox.Show("Materia eliminada correctamente.");
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar materia: " + ex.Message);
            }


        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvMaterias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una materia para actualizar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(textNombre.Text))
            {
                MessageBox.Show("El campo Nombre es obligatorio.");
                return;
            }

            int idMateria = Convert.ToInt32(dgvMaterias.SelectedRows[0].Cells["Id"].Value);

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = @"UPDATE Materia
                             SET Nombre = @Nombre,
                                 Codigo = @Codigo,
                                 Creditos = @Creditos
                             WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", textNombre.Text.Trim());
                        cmd.Parameters.AddWithValue("@Codigo", string.IsNullOrWhiteSpace(textCodigo.Text) ? (object)DBNull.Value : textCodigo.Text.Trim());
                        cmd.Parameters.AddWithValue("@Creditos", string.IsNullOrWhiteSpace(textCreditos.Text) ? (object)DBNull.Value : Convert.ToInt32(textCreditos.Text));
                        cmd.Parameters.AddWithValue("@Id", idMateria);

                        cmd.ExecuteNonQuery();
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Materia", connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvMaterias.DataSource = dt;

                    MessageBox.Show("Materia actualizada correctamente.");
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar materia: " + ex.Message);
            }

        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvMaterias.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivo CSV (*.csv)|*.csv";
            saveFileDialog.Title = "Guardar como CSV";
            saveFileDialog.FileName = "Materias.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {

                        for (int i = 0; i < dgvMaterias.Columns.Count; i++)
                        {
                            sw.Write(dgvMaterias.Columns[i].HeaderText);
                            if (i < dgvMaterias.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();


                        foreach (DataGridViewRow row in dgvMaterias.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dgvMaterias.Columns.Count; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString());
                                    if (i < dgvMaterias.Columns.Count - 1)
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
