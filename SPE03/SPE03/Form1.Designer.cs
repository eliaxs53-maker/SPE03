namespace SPE03
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tvAsignaturas = new TreeView();
            txtAsignatura = new TextBox();
            btnAgregar = new Button();
            btnExpandir = new Button();
            btnContraer = new Button();
            lblSleccion = new Label();
            lblNombre = new Label();
            btnAgRaiz = new Button();
            SuspendLayout();
            // 
            // tvAsignaturas
            // 
            tvAsignaturas.Location = new Point(53, 42);
            tvAsignaturas.Name = "tvAsignaturas";
            tvAsignaturas.Size = new Size(196, 325);
            tvAsignaturas.TabIndex = 0;
            tvAsignaturas.AfterSelect += tvAsignaturas_AfterSelect;
            // 
            // txtAsignatura
            // 
            txtAsignatura.Location = new Point(286, 42);
            txtAsignatura.Name = "txtAsignatura";
            txtAsignatura.Size = new Size(164, 23);
            txtAsignatura.TabIndex = 1;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(286, 176);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(164, 23);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnExpandir
            // 
            btnExpandir.Location = new Point(286, 89);
            btnExpandir.Name = "btnExpandir";
            btnExpandir.Size = new Size(164, 23);
            btnExpandir.TabIndex = 3;
            btnExpandir.Text = "Expandir";
            btnExpandir.UseVisualStyleBackColor = true;
            btnExpandir.Click += btnExpandir_Click;
            // 
            // btnContraer
            // 
            btnContraer.Location = new Point(286, 131);
            btnContraer.Name = "btnContraer";
            btnContraer.Size = new Size(164, 23);
            btnContraer.TabIndex = 4;
            btnContraer.Text = "Contraer";
            btnContraer.UseVisualStyleBackColor = true;
            btnContraer.Click += btnContraer_Click;
            // 
            // lblSleccion
            // 
            lblSleccion.AutoSize = true;
            lblSleccion.Location = new Point(286, 301);
            lblSleccion.Name = "lblSleccion";
            lblSleccion.Size = new Size(189, 15);
            lblSleccion.TabIndex = 5;
            lblSleccion.Text = "Elemento Seleccionado: (ninguno)";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(286, 266);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(133, 15);
            lblNombre.TabIndex = 6;
            lblNombre.Text = "Nombre del elemento:";
            // 
            // btnAgRaiz
            // 
            btnAgRaiz.Location = new Point(286, 216);
            btnAgRaiz.Name = "btnAgRaiz";
            btnAgRaiz.Size = new Size(164, 23);
            btnAgRaiz.TabIndex = 7;
            btnAgRaiz.Text = "Agregar Raiz";
            btnAgRaiz.UseVisualStyleBackColor = true;
            btnAgRaiz.Click += btnAgRaiz_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAgRaiz);
            Controls.Add(lblNombre);
            Controls.Add(lblSleccion);
            Controls.Add(btnContraer);
            Controls.Add(btnExpandir);
            Controls.Add(btnAgregar);
            Controls.Add(txtAsignatura);
            Controls.Add(tvAsignaturas);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TreeView tvAsignaturas;
        private TextBox txtAsignatura;
        private Button btnAgregar;
        private Button btnExpandir;
        private Button btnContraer;
        private Label lblSleccion;
        private Label lblNombre;
        private Button btnAgRaiz;
    }
}
