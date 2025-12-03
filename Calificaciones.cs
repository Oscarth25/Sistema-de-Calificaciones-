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
    public partial class Calificaciones : Form
    {
        public Calificaciones()
        {
            InitializeComponent();
        }

       
        
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbEstudiante.Text) || string.IsNullOrWhiteSpace(cmbMateria.Text))
            {
                MessageBox.Show("EstudianteId y MateriaId son obligatorios.");
                return;
            }

            try
            {
                int estudianteId = Convert.ToInt32(cmbEstudiante.Text);
                int materiaId = Convert.ToInt32(cmbMateria.Text);
                decimal parcial1 = string.IsNullOrWhiteSpace(txtParcial1.Text) ? 0 : Convert.ToDecimal(txtParcial1.Text);
                decimal parcial2 = string.IsNullOrWhiteSpace(txtParcial2.Text) ? 0 : Convert.ToDecimal(txtParcial2.Text);
                decimal parcial3 = string.IsNullOrWhiteSpace(txtParcial3.Text) ? 0 : Convert.ToDecimal(txtParcial3.Text);
                decimal parcial4 = string.IsNullOrWhiteSpace(txtParcial4.Text) ? 0 : Convert.ToDecimal(txtParcial4.Text);
                decimal examen = string.IsNullOrWhiteSpace(Examen.Text) ? 0 : Convert.ToDecimal(Examen.Text);

                decimal promedio = (parcial1 + parcial2 + parcial3 + parcial4) / 4;
                decimal total = (promedio * 0.7m) + (examen * 0.3m);

                string clasificacion = total >= 90 ? "A" :
                                       total >= 80 ? "B" :
                                       total >= 70 ? "C" : "F";

                string estado = total >= 70 ? "Aprobado" : "Reprobado";

                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = @"INSERT INTO Calificacion (EstudianteId, MateriaId, Parcial1, Parcial2, Parcial3, Parcial4, Examen, Total, Clasificacion, Estado, FechaRegistro)
                             VALUES (@EstudianteId, @MateriaId, @Parcial1, @Parcial2, @Parcial3, @Parcial4, @Examen, @Total, @Clasificacion, @Estado, @FechaRegistro)";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@EstudianteId", estudianteId);
                        cmd.Parameters.AddWithValue("@MateriaId", materiaId);
                        cmd.Parameters.AddWithValue("@Parcial1", parcial1);
                        cmd.Parameters.AddWithValue("@Parcial2", parcial2);
                        cmd.Parameters.AddWithValue("@Parcial3", parcial3);
                        cmd.Parameters.AddWithValue("@Parcial4", parcial4);
                        cmd.Parameters.AddWithValue("@Examen", examen);
                        cmd.Parameters.AddWithValue("@Total", total);
                        cmd.Parameters.AddWithValue("@Clasificacion", clasificacion);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        cmd.Parameters.AddWithValue("@FechaRegistro", DateTime.Now);

                        cmd.ExecuteNonQuery();
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Calificacion", connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCalificaciones.DataSource = dt;

                    MessageBox.Show("Calificación agregada correctamente.");
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar calificación: " + ex.Message);
            }

        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string queryCalificacion = "SELECT * FROM Calificacion;";

                using (SqlCommand cmd = new SqlCommand(queryCalificacion, connection))
                {
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvCalificaciones.DataSource = dt;
                    }
                }

                connection.Close();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (dgvCalificaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una calificación para actualizar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbEstudiante.Text) || string.IsNullOrWhiteSpace(cmbMateria.Text))
            {
                MessageBox.Show("EstudianteId y MateriaId son obligatorios.");
                return;
            }

            int idCalificacion = Convert.ToInt32(dgvCalificaciones.SelectedRows[0].Cells["Id"].Value);

            try
            {
                int estudianteId = Convert.ToInt32(cmbEstudiante.Text);
                int materiaId = Convert.ToInt32(cmbMateria.Text);
                decimal parcial1 = string.IsNullOrWhiteSpace(txtParcial1.Text) ? 0 : Convert.ToDecimal(txtParcial1.Text);
                decimal parcial2 = string.IsNullOrWhiteSpace(txtParcial2.Text) ? 0 : Convert.ToDecimal(txtParcial2.Text);
                decimal parcial3 = string.IsNullOrWhiteSpace(txtParcial3.Text) ? 0 : Convert.ToDecimal(txtParcial3.Text);
                decimal parcial4 = string.IsNullOrWhiteSpace(txtParcial4.Text) ? 0 : Convert.ToDecimal(txtParcial4.Text);
                decimal examen = string.IsNullOrWhiteSpace(Examen.Text) ? 0 : Convert.ToDecimal(Examen.Text);

                decimal promedio = (parcial1 + parcial2 + parcial3 + parcial4) / 4;
                decimal total = (promedio * 0.7m) + (examen * 0.3m);

                string clasificacion = total >= 90 ? "A" :
                                       total >= 80 ? "B" :
                                       total >= 70 ? "C" : "F";

                string estado = total >= 70 ? "Aprobado" : "Reprobado";

                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = @"UPDATE Calificacion
                             SET EstudianteId = @EstudianteId,
                                 MateriaId = @MateriaId,
                                 Parcial1 = @Parcial1,
                                 Parcial2 = @Parcial2,
                                 Parcial3 = @Parcial3,
                                 Parcial4 = @Parcial4,
                                 Examen = @Examen,
                                 Total = @Total,
                                 Clasificacion = @Clasificacion,
                                 Estado = @Estado,
                                 FechaRegistro = @FechaRegistro
                             WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@EstudianteId", estudianteId);
                        cmd.Parameters.AddWithValue("@MateriaId", materiaId);
                        cmd.Parameters.AddWithValue("@Parcial1", parcial1);
                        cmd.Parameters.AddWithValue("@Parcial2", parcial2);
                        cmd.Parameters.AddWithValue("@Parcial3", parcial3);
                        cmd.Parameters.AddWithValue("@Parcial4", parcial4);
                        cmd.Parameters.AddWithValue("@Examen", examen);
                        cmd.Parameters.AddWithValue("@Total", total);
                        cmd.Parameters.AddWithValue("@Clasificacion", clasificacion);
                        cmd.Parameters.AddWithValue("@Estado", estado);
                        cmd.Parameters.AddWithValue("@FechaRegistro", DateTime.Now);
                        cmd.Parameters.AddWithValue("@Id", idCalificacion);

                        cmd.ExecuteNonQuery();
                    }

                    SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Calificacion", connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCalificaciones.DataSource = dt;

                    MessageBox.Show("Calificación actualizada correctamente.");
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar calificación: " + ex.Message);
            }


        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCalificaciones.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una calificación para eliminar.");
                return;
            }

            
            int idCalificacion = Convert.ToInt32(dgvCalificaciones.SelectedRows[0].Cells["Id"].Value);

            
            DialogResult confirm = MessageBox.Show("¿Deseas eliminar esta calificación?",
                                                   "Confirmar eliminación",
                                                   MessageBoxButtons.YesNo,
                                                   MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection connection = new SqlConnection("Data Source=CILSPMTI004;Initial Catalog=SistemaCalificaciones;Integrated Security=True;"))
                {
                    connection.Open();

                    string query = "DELETE FROM Calificacion WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@Id", idCalificacion);
                        cmd.ExecuteNonQuery();
                    }

                   
                    string selectQuery = @"SELECT C.Id, E.Nombre AS Estudiante, M.Nombre AS Materia,
                                          C.Parcial1, C.Parcial2, C.Parcial3, C.Parcial4,
                                          C.Examen, C.Total, C.Clasificacion, C.Estado, C.FechaRegistro
                                   FROM Calificacion C
                                   INNER JOIN Estudiante E ON C.EstudianteId = E.Id
                                   INNER JOIN Materia M ON C.MateriaId = M.Id";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(selectQuery, connection))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvCalificaciones.DataSource = dt;
                    }

                    MessageBox.Show("Calificación eliminada correctamente.");
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar calificación: " + ex.Message);
            }


        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvCalificaciones.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Archivo CSV (*.csv)|*.csv";
            saveFileDialog.Title = "Guardar como CSV";
            saveFileDialog.FileName = "Calificaciones.csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter sw = new StreamWriter(saveFileDialog.FileName, false, Encoding.UTF8))
                    {
                        
                        for (int i = 0; i < dgvCalificaciones.Columns.Count; i++)
                        {
                            sw.Write(dgvCalificaciones.Columns[i].HeaderText);
                            if (i < dgvCalificaciones.Columns.Count - 1)
                                sw.Write(",");
                        }
                        sw.WriteLine();

                       
                        foreach (DataGridViewRow row in dgvCalificaciones.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                for (int i = 0; i < dgvCalificaciones.Columns.Count; i++)
                                {
                                    sw.Write(row.Cells[i].Value?.ToString());
                                    if (i < dgvCalificaciones.Columns.Count - 1)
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
