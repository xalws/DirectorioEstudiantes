using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DirectorioEstudiantes
{
    public partial class Form1 : Form
    {
        // Diccionario para almacenar matricula y nombre
        Dictionary<string, string> estudiantes = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();
        }

        // Registrar estudiante
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            if (matricula == "" || nombre == "")
            {
                MessageBox.Show("Ingresa la matricula y el nombre.");
                return;
            }

            if (estudiantes.ContainsKey(matricula))
            {
                MessageBox.Show("La matricula ya esta registrada.");
                return;
            }

            estudiantes.Add(matricula, nombre);

            MessageBox.Show("Estudiante registrado correctamente.");

            ActualizarTabla();
            LimpiarCampos();
        }

        // Buscar estudiante
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();

            if (matricula == "")
            {
                MessageBox.Show("Ingresa una matricula para buscar.");
                return;
            }

            if (estudiantes.ContainsKey(matricula))
            {
                txtNombre.Text = estudiantes[matricula];
                MessageBox.Show("Estudiante encontrado.");
            }
            else
            {
                MessageBox.Show("No se encontro el estudiante.");
            }
        }

        // Modificar estudiante
        private void btnModificar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();
            string nombre = txtNombre.Text.Trim();

            if (matricula == "" || nombre == "")
            {
                MessageBox.Show("Ingresa todos los datos.");
                return;
            }

            if (estudiantes.ContainsKey(matricula))
            {
                estudiantes[matricula] = nombre;

                MessageBox.Show("Estudiante modificado correctamente.");

                ActualizarTabla();
                LimpiarCampos();
            }
            else
            {
                MessageBox.Show("La matricula no existe.");
            }
        }

        // Eliminar estudiante
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string matricula = txtMatricula.Text.Trim();

            if (matricula == "")
            {
                MessageBox.Show("Ingresa una matricula.");
                return;
            }

            if (estudiantes.ContainsKey(matricula))
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar este estudiante?",
                    "Confirmar eliminacion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (respuesta == DialogResult.Yes)
                {
                    estudiantes.Remove(matricula);

                    MessageBox.Show("Estudiante eliminado.");

                    ActualizarTabla();
                    LimpiarCampos();
                }
            }
            else
            {
                MessageBox.Show("La matricula no existe.");
            }
        }

        // Actualizar la tabla
        private void ActualizarTabla()
        {
            dgvEstudiantes.Rows.Clear();

            foreach (var estudiante in estudiantes)
            {
                dgvEstudiantes.Rows.Add(
                    estudiante.Key,
                    estudiante.Value
                );
            }
        }

        // Limpiar los campos
        private void LimpiarCampos()
        {
            txtMatricula.Clear();
            txtNombre.Clear();
            txtMatricula.Focus();
        }

        // Boton limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // Seleccionar estudiante desde la tabla
        private void dgvEstudiantes_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMatricula.Text = dgvEstudiantes.Rows[e.RowIndex].Cells[0].Value.ToString();

                txtNombre.Text =
                    dgvEstudiantes.Rows[e.RowIndex].Cells[1].Value.ToString();
            }
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblMatricula_Click(object sender, EventArgs e)
        {

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }

        private void dgvEstudiantes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}