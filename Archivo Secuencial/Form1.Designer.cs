namespace Archivo_Secuencial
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
        ///  the contents of this method by the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnCrearArchivo = new Button();
            BtnMoverArchivo = new Button();
            labelDatos = new Label();
            btnEliminar = new Button();
            btnCopiar = new Button();
            btnVerPropiedades = new Button();
            dgvDatos = new DataGridView();
            dgvPropiedades = new DataGridView();
            brnEditar = new Button();
            btnSeleccionar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).BeginInit();
            SuspendLayout();
            // 
            // BtnCrearArchivo
            // 
            BtnCrearArchivo.Location = new Point(174, 528);
            BtnCrearArchivo.Margin = new Padding(4);
            BtnCrearArchivo.Name = "BtnCrearArchivo";
            BtnCrearArchivo.Size = new Size(147, 36);
            BtnCrearArchivo.TabIndex = 2;
            BtnCrearArchivo.Text = "Crear Archivo";
            BtnCrearArchivo.UseVisualStyleBackColor = true;
            BtnCrearArchivo.Click += BtnCrearArchivo_click;
            // 
            // BtnMoverArchivo
            // 
            BtnMoverArchivo.Location = new Point(645, 527);
            BtnMoverArchivo.Margin = new Padding(4);
            BtnMoverArchivo.Name = "BtnMoverArchivo";
            BtnMoverArchivo.Size = new Size(147, 36);
            BtnMoverArchivo.TabIndex = 3;
            BtnMoverArchivo.Text = "Mover Archivo";
            BtnMoverArchivo.UseVisualStyleBackColor = true;
            BtnMoverArchivo.Click += BtnMoverArchivo_Click;
            // 
            // labelDatos
            // 
            labelDatos.AutoSize = true;
            labelDatos.Location = new Point(15, 15);
            labelDatos.Margin = new Padding(4, 0, 4, 0);
            labelDatos.Name = "labelDatos";
            labelDatos.Size = new Size(149, 25);
            labelDatos.TabIndex = 0;
            labelDatos.Text = "Escriba los datos:";
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(488, 528);
            btnEliminar.Margin = new Padding(4);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(147, 36);
            btnEliminar.TabIndex = 4;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Location = new Point(802, 527);
            btnCopiar.Margin = new Padding(4);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(147, 36);
            btnCopiar.TabIndex = 5;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnVerPropiedades
            // 
            btnVerPropiedades.Location = new Point(970, 526);
            btnVerPropiedades.Margin = new Padding(4);
            btnVerPropiedades.Name = "btnVerPropiedades";
            btnVerPropiedades.Size = new Size(182, 36);
            btnVerPropiedades.TabIndex = 6;
            btnVerPropiedades.Text = "Propiedades";
            btnVerPropiedades.UseVisualStyleBackColor = true;
            btnVerPropiedades.Click += btnVerPropiedades_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(15, 44);
            dgvDatos.Margin = new Padding(4);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 51;
            dgvDatos.Size = new Size(946, 475);
            dgvDatos.TabIndex = 8;
            // 
            // dgvPropiedades
            // 
            dgvPropiedades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPropiedades.Location = new Point(970, 43);
            dgvPropiedades.Margin = new Padding(4);
            dgvPropiedades.Name = "dgvPropiedades";
            dgvPropiedades.RowHeadersWidth = 51;
            dgvPropiedades.Size = new Size(605, 475);
            dgvPropiedades.TabIndex = 9;
            // 
            // brnEditar
            // 
            brnEditar.Location = new Point(331, 528);
            brnEditar.Margin = new Padding(4);
            brnEditar.Name = "brnEditar";
            brnEditar.Size = new Size(147, 36);
            brnEditar.TabIndex = 10;
            brnEditar.Text = "Editar";
            brnEditar.UseVisualStyleBackColor = true;
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.Location = new Point(17, 527);
            btnSeleccionar.Margin = new Padding(4);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(147, 36);
            btnSeleccionar.TabIndex = 11;
            btnSeleccionar.Text = "Seleccionar";
            btnSeleccionar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1585, 581);
            Controls.Add(btnSeleccionar);
            Controls.Add(brnEditar);
            Controls.Add(dgvPropiedades);
            Controls.Add(dgvDatos);
            Controls.Add(btnVerPropiedades);
            Controls.Add(btnCopiar);
            Controls.Add(btnEliminar);
            Controls.Add(BtnMoverArchivo);
            Controls.Add(BtnCrearArchivo);
            Controls.Add(labelDatos);
            Margin = new Padding(4);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Archivos Secuenciales";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPropiedades).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnCrearArchivo;
        private Button BtnMoverArchivo;
        private Label labelDatos;
        private Button btnEliminar;
        private Button btnCopiar;
        private Button btnVerPropiedades;
        private DataGridView dgvDatos;
        private DataGridView dgvPropiedades;
        private Button brnEditar;
        private Button btnSeleccionar;
    }
}
