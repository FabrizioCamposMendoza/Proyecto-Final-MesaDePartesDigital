namespace Proyecto_WF_EF_
{
    partial class FrmGestionExpedientes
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
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.lbl_codigo = new System.Windows.Forms.Label();
            this.txtbox_buscar = new System.Windows.Forms.TextBox();
            this.btn_buscar = new System.Windows.Forms.Button();
            this.btn_mostrartodo = new System.Windows.Forms.Button();
            this.btn_ordenar = new System.Windows.Forms.Button();
            this.dgv_expedientes = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDni = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAsunto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lbl_registrados = new System.Windows.Forms.Label();
            this.btn_volver = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_expedientes)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 19F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titulo.Location = new System.Drawing.Point(287, 34);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(445, 37);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "GESTION DE EXPEDIENTES";
            // 
            // lbl_codigo
            // 
            this.lbl_codigo.AutoSize = true;
            this.lbl_codigo.Location = new System.Drawing.Point(29, 113);
            this.lbl_codigo.Name = "lbl_codigo";
            this.lbl_codigo.Size = new System.Drawing.Size(146, 16);
            this.lbl_codigo.TabIndex = 1;
            this.lbl_codigo.Text = "Codigo De Expediente:";
            // 
            // txtbox_buscar
            // 
            this.txtbox_buscar.Location = new System.Drawing.Point(196, 110);
            this.txtbox_buscar.Name = "txtbox_buscar";
            this.txtbox_buscar.Size = new System.Drawing.Size(346, 22);
            this.txtbox_buscar.TabIndex = 2;
            // 
            // btn_buscar
            // 
            this.btn_buscar.Location = new System.Drawing.Point(561, 102);
            this.btn_buscar.Name = "btn_buscar";
            this.btn_buscar.Size = new System.Drawing.Size(115, 39);
            this.btn_buscar.TabIndex = 3;
            this.btn_buscar.Text = "BUSCAR";
            this.btn_buscar.UseVisualStyleBackColor = true;
            this.btn_buscar.Click += new System.EventHandler(this.btn_buscar_Click);
            // 
            // btn_mostrartodo
            // 
            this.btn_mostrartodo.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_mostrartodo.Location = new System.Drawing.Point(682, 102);
            this.btn_mostrartodo.Name = "btn_mostrartodo";
            this.btn_mostrartodo.Size = new System.Drawing.Size(158, 39);
            this.btn_mostrartodo.TabIndex = 4;
            this.btn_mostrartodo.Text = "MOSTRAR TODOS";
            this.btn_mostrartodo.UseVisualStyleBackColor = true;
            this.btn_mostrartodo.Click += new System.EventHandler(this.btn_mostrartodo_Click);
            // 
            // btn_ordenar
            // 
            this.btn_ordenar.Location = new System.Drawing.Point(846, 102);
            this.btn_ordenar.Name = "btn_ordenar";
            this.btn_ordenar.Size = new System.Drawing.Size(135, 39);
            this.btn_ordenar.TabIndex = 5;
            this.btn_ordenar.Text = "ORDENAR EXP.";
            this.btn_ordenar.UseVisualStyleBackColor = true;
            this.btn_ordenar.Click += new System.EventHandler(this.btn_ordenar_Click);
            // 
            // dgv_expedientes
            // 
            this.dgv_expedientes.AllowUserToAddRows = false;
            this.dgv_expedientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_expedientes.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colDni,
            this.colNombre,
            this.colApellido,
            this.colTipo,
            this.colAsunto,
            this.colFecha});
            this.dgv_expedientes.Location = new System.Drawing.Point(32, 160);
            this.dgv_expedientes.Name = "dgv_expedientes";
            this.dgv_expedientes.RowHeadersVisible = false;
            this.dgv_expedientes.RowHeadersWidth = 51;
            this.dgv_expedientes.RowTemplate.Height = 24;
            this.dgv_expedientes.Size = new System.Drawing.Size(949, 319);
            this.dgv_expedientes.TabIndex = 6;
            // 
            // colCodigo
            // 
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.MinimumWidth = 6;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.colCodigo.Width = 90;
            // 
            // colDni
            // 
            this.colDni.HeaderText = "DNI";
            this.colDni.MinimumWidth = 6;
            this.colDni.Name = "colDni";
            this.colDni.Width = 90;
            // 
            // colNombre
            // 
            this.colNombre.HeaderText = "Nombres";
            this.colNombre.MinimumWidth = 6;
            this.colNombre.Name = "colNombre";
            this.colNombre.Width = 90;
            // 
            // colApellido
            // 
            this.colApellido.HeaderText = "Apellidos";
            this.colApellido.MinimumWidth = 6;
            this.colApellido.Name = "colApellido";
            this.colApellido.Width = 90;
            // 
            // colTipo
            // 
            this.colTipo.HeaderText = "Tipo de Documento";
            this.colTipo.MinimumWidth = 6;
            this.colTipo.Name = "colTipo";
            this.colTipo.Width = 130;
            // 
            // colAsunto
            // 
            this.colAsunto.HeaderText = "Asunto";
            this.colAsunto.MinimumWidth = 6;
            this.colAsunto.Name = "colAsunto";
            this.colAsunto.Width = 130;
            // 
            // colFecha
            // 
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.MinimumWidth = 6;
            this.colFecha.Name = "colFecha";
            this.colFecha.Width = 88;
            // 
            // lbl_registrados
            // 
            this.lbl_registrados.AutoSize = true;
            this.lbl_registrados.Location = new System.Drawing.Point(29, 510);
            this.lbl_registrados.Name = "lbl_registrados";
            this.lbl_registrados.Size = new System.Drawing.Size(172, 16);
            this.lbl_registrados.TabIndex = 7;
            this.lbl_registrados.Text = "Expedientes Registrados: 0";
            // 
            // btn_volver
            // 
            this.btn_volver.Location = new System.Drawing.Point(832, 499);
            this.btn_volver.Name = "btn_volver";
            this.btn_volver.Size = new System.Drawing.Size(149, 39);
            this.btn_volver.TabIndex = 8;
            this.btn_volver.Text = "VOLVER AL MENÚ";
            this.btn_volver.UseVisualStyleBackColor = true;
            this.btn_volver.Click += new System.EventHandler(this.btn_volver_Click);
            // 
            // FrmGestionExpedientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1013, 557);
            this.Controls.Add(this.btn_volver);
            this.Controls.Add(this.lbl_registrados);
            this.Controls.Add(this.dgv_expedientes);
            this.Controls.Add(this.btn_ordenar);
            this.Controls.Add(this.btn_mostrartodo);
            this.Controls.Add(this.btn_buscar);
            this.Controls.Add(this.txtbox_buscar);
            this.Controls.Add(this.lbl_codigo);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "FrmGestionExpedientes";
            this.Text = "FrmGestionExpedientes";
            ((System.ComponentModel.ISupportInitialize)(this.dgv_expedientes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_titulo;
        private System.Windows.Forms.Label lbl_codigo;
        private System.Windows.Forms.TextBox txtbox_buscar;
        private System.Windows.Forms.Button btn_buscar;
        private System.Windows.Forms.Button btn_mostrartodo;
        private System.Windows.Forms.Button btn_ordenar;
        private System.Windows.Forms.DataGridView dgv_expedientes;
        private System.Windows.Forms.Label lbl_registrados;
        private System.Windows.Forms.Button btn_volver;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDni;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApellido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAsunto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
    }
}