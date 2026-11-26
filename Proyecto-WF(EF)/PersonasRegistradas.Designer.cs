namespace Proyecto_WF_EF_
{
    partial class PersonasRegistradas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.dgv_persoregistra = new System.Windows.Forms.DataGridView();
            this.Columna_nombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columna_Apellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columna_edad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columna_usuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Columna_contra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btn_menuvolver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_persoregistra)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(332, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Personas Registradas";
            // 
            // dgv_persoregistra
            // 
            this.dgv_persoregistra.AllowUserToAddRows = false;
            this.dgv_persoregistra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_persoregistra.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Columna_nombre,
            this.Columna_Apellido,
            this.Columna_edad,
            this.Columna_usuario,
            this.Columna_contra});
            this.dgv_persoregistra.Location = new System.Drawing.Point(59, 72);
            this.dgv_persoregistra.Name = "dgv_persoregistra";
            this.dgv_persoregistra.RowHeadersWidth = 51;
            this.dgv_persoregistra.RowTemplate.Height = 24;
            this.dgv_persoregistra.Size = new System.Drawing.Size(821, 341);
            this.dgv_persoregistra.TabIndex = 1;
            this.dgv_persoregistra.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_persoregistra_CellContentClick);
            // 
            // Columna_nombre
            // 
            this.Columna_nombre.HeaderText = "Nombre";
            this.Columna_nombre.MinimumWidth = 6;
            this.Columna_nombre.Name = "Columna_nombre";
            this.Columna_nombre.Width = 125;
            // 
            // Columna_Apellido
            // 
            this.Columna_Apellido.HeaderText = "Apellido";
            this.Columna_Apellido.MinimumWidth = 6;
            this.Columna_Apellido.Name = "Columna_Apellido";
            this.Columna_Apellido.Width = 125;
            // 
            // Columna_edad
            // 
            this.Columna_edad.HeaderText = "Edad";
            this.Columna_edad.MinimumWidth = 6;
            this.Columna_edad.Name = "Columna_edad";
            this.Columna_edad.Width = 125;
            // 
            // Columna_usuario
            // 
            this.Columna_usuario.HeaderText = "Usuario";
            this.Columna_usuario.MinimumWidth = 6;
            this.Columna_usuario.Name = "Columna_usuario";
            this.Columna_usuario.Width = 125;
            // 
            // Columna_contra
            // 
            this.Columna_contra.HeaderText = "Contraseña";
            this.Columna_contra.MinimumWidth = 6;
            this.Columna_contra.Name = "Columna_contra";
            this.Columna_contra.Width = 125;
            // 
            // btn_menuvolver
            // 
            this.btn_menuvolver.Location = new System.Drawing.Point(728, 457);
            this.btn_menuvolver.Name = "btn_menuvolver";
            this.btn_menuvolver.Size = new System.Drawing.Size(167, 39);
            this.btn_menuvolver.TabIndex = 2;
            this.btn_menuvolver.Text = "VOLVER AL MENU";
            this.btn_menuvolver.UseVisualStyleBackColor = true;
            this.btn_menuvolver.Click += new System.EventHandler(this.btn_menuvolver_Click);
            // 
            // PersonasRegistradas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(944, 524);
            this.Controls.Add(this.btn_menuvolver);
            this.Controls.Add(this.dgv_persoregistra);
            this.Controls.Add(this.label1);
            this.Name = "PersonasRegistradas";
            this.Text = "PersonasRegistradas";
            this.Load += new System.EventHandler(this.PersonasRegistradas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_persoregistra)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgv_persoregistra;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna_nombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna_Apellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna_edad;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna_usuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn Columna_contra;
        private System.Windows.Forms.Button btn_menuvolver;
    }
}