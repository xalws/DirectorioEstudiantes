
namespace DirectorioEstudiantes
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitulo;
        private Label lblMatricula;
        private Label lblNombre;

        private TextBox txtMatricula;
        private TextBox txtNombre;

        private Button btnRegistrar;
        private Button btnBuscar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnLimpiar;

        private DataGridView dgvEstudiantes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new Label();
            lblMatricula = new Label();
            lblNombre = new Label();
            txtMatricula = new TextBox();
            txtNombre = new TextBox();
            btnRegistrar = new Button();
            btnBuscar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvEstudiantes = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Comic Sans MS", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ButtonFace;
            lblTitulo.Location = new Point(73, 18);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(644, 52);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "DIRECTORIO DE ESTUDIANTES";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // lblMatricula
            // 
            lblMatricula.Font = new Font("Comic Sans MS", 11F, FontStyle.Bold);
            lblMatricula.ForeColor = SystemColors.ButtonHighlight;
            lblMatricula.Location = new Point(42, 90);
            lblMatricula.Name = "lblMatricula";
            lblMatricula.Size = new Size(112, 30);
            lblMatricula.TabIndex = 1;
            lblMatricula.Text = "Matricula:";
            lblMatricula.Click += lblMatricula_Click;
            // 
            // lblNombre
            // 
            lblNombre.Font = new Font("Comic Sans MS", 11F, FontStyle.Bold);
            lblNombre.ForeColor = SystemColors.ButtonHighlight;
            lblNombre.Location = new Point(54, 136);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(100, 25);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre:";
            lblNombre.Click += lblNombre_Click;
            // 
            // txtMatricula
            // 
            txtMatricula.Font = new Font("Arial", 11F);
            txtMatricula.Location = new Point(160, 92);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(220, 33);
            txtMatricula.TabIndex = 2;
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Arial", 11F);
            txtNombre.Location = new Point(160, 137);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(220, 33);
            txtNombre.TabIndex = 4;
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = Color.LightGreen;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Font = new Font("Candara", 10F, FontStyle.Bold);
            btnRegistrar.Location = new Point(430, 90);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(140, 35);
            btnRegistrar.TabIndex = 5;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = false;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.LightBlue;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.Font = new Font("Candara", 10F, FontStyle.Bold);
            btnBuscar.Location = new Point(590, 90);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(140, 35);
            btnBuscar.TabIndex = 6;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnModificar
            // 
            btnModificar.BackColor = Color.Khaki;
            btnModificar.FlatStyle = FlatStyle.Flat;
            btnModificar.Font = new Font("Candara", 10F, FontStyle.Bold);
            btnModificar.Location = new Point(430, 140);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(140, 35);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = false;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Firebrick;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Candara", 10F, FontStyle.Bold);
            btnEliminar.ForeColor = SystemColors.ButtonFace;
            btnEliminar.Location = new Point(590, 140);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(140, 35);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Teal;
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.Font = new Font("Candara", 10F, FontStyle.Bold);
            btnLimpiar.ForeColor = Color.Snow;
            btnLimpiar.Location = new Point(510, 190);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(140, 35);
            btnLimpiar.TabIndex = 9;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // dgvEstudiantes
            // 
            dgvEstudiantes.AllowUserToAddRows = false;
            dgvEstudiantes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEstudiantes.BackgroundColor = Color.MistyRose;
            dgvEstudiantes.ColumnHeadersHeight = 34;
            dgvEstudiantes.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2 });
            dgvEstudiantes.Location = new Point(60, 260);
            dgvEstudiantes.MultiSelect = false;
            dgvEstudiantes.Name = "dgvEstudiantes";
            dgvEstudiantes.ReadOnly = true;
            dgvEstudiantes.RowHeadersWidth = 62;
            dgvEstudiantes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEstudiantes.Size = new Size(670, 230);
            dgvEstudiantes.TabIndex = 10;
            dgvEstudiantes.CellClick += dgvEstudiantes_CellClick;
            dgvEstudiantes.CellContentClick += dgvEstudiantes_CellContentClick;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Matricula";
            dataGridViewTextBoxColumn1.MinimumWidth = 8;
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Alumno";
            dataGridViewTextBoxColumn2.MinimumWidth = 8;
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // Form1
            // 
            BackColor = Color.IndianRed;
            ClientSize = new Size(805, 539);
            Controls.Add(lblTitulo);
            Controls.Add(lblMatricula);
            Controls.Add(txtMatricula);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(btnRegistrar);
            Controls.Add(btnBuscar);
            Controls.Add(btnModificar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(dgvEstudiantes);
            Font = new Font("Gadugi", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Directorio de Estudiantes";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEstudiantes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
    }
}
