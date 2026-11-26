namespace Proyecto_WF_EF_
{
    partial class FrmRegistroExpedientes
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
            this.lbl_dni = new System.Windows.Forms.Label();
            this.lbl_nombre = new System.Windows.Forms.Label();
            this.lbl_apellido = new System.Windows.Forms.Label();
            this.lbl_tipo = new System.Windows.Forms.Label();
            this.lbl_asunto = new System.Windows.Forms.Label();
            this.lbl_registro = new System.Windows.Forms.Label();
            this.btn_registro = new System.Windows.Forms.Button();
            this.btn_limpiar = new System.Windows.Forms.Button();
            this.btn_volver = new System.Windows.Forms.Button();
            this.txtbox_nombre = new System.Windows.Forms.TextBox();
            this.txtbox_dni = new System.Windows.Forms.TextBox();
            this.txtbox_codigo = new System.Windows.Forms.TextBox();
            this.txtbox_apellido = new System.Windows.Forms.TextBox();
            this.combobox_tipo = new System.Windows.Forms.ComboBox();
            this.txtbox_asunto = new System.Windows.Forms.TextBox();
            this.lblFecha = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titulo.Location = new System.Drawing.Point(96, 29);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(504, 39);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "REGISTRO DE EXPEDIENTES";
            // 
            // lbl_codigo
            // 
            this.lbl_codigo.AutoSize = true;
            this.lbl_codigo.Location = new System.Drawing.Point(33, 122);
            this.lbl_codigo.Name = "lbl_codigo";
            this.lbl_codigo.Size = new System.Drawing.Size(146, 16);
            this.lbl_codigo.TabIndex = 1;
            this.lbl_codigo.Text = "Codigo De Expediente:";
            // 
            // lbl_dni
            // 
            this.lbl_dni.AutoSize = true;
            this.lbl_dni.Location = new System.Drawing.Point(33, 167);
            this.lbl_dni.Name = "lbl_dni";
            this.lbl_dni.Size = new System.Drawing.Size(33, 16);
            this.lbl_dni.TabIndex = 2;
            this.lbl_dni.Text = "DNI:";
            // 
            // lbl_nombre
            // 
            this.lbl_nombre.AutoSize = true;
            this.lbl_nombre.Location = new System.Drawing.Point(33, 212);
            this.lbl_nombre.Name = "lbl_nombre";
            this.lbl_nombre.Size = new System.Drawing.Size(66, 16);
            this.lbl_nombre.TabIndex = 3;
            this.lbl_nombre.Text = "Nombres:";
            // 
            // lbl_apellido
            // 
            this.lbl_apellido.AutoSize = true;
            this.lbl_apellido.Location = new System.Drawing.Point(33, 254);
            this.lbl_apellido.Name = "lbl_apellido";
            this.lbl_apellido.Size = new System.Drawing.Size(67, 16);
            this.lbl_apellido.TabIndex = 4;
            this.lbl_apellido.Text = "Apellidos:";
            // 
            // lbl_tipo
            // 
            this.lbl_tipo.AutoSize = true;
            this.lbl_tipo.Location = new System.Drawing.Point(33, 296);
            this.lbl_tipo.Name = "lbl_tipo";
            this.lbl_tipo.Size = new System.Drawing.Size(131, 16);
            this.lbl_tipo.TabIndex = 5;
            this.lbl_tipo.Text = "Tipo De Documento:";
            // 
            // lbl_asunto
            // 
            this.lbl_asunto.AutoSize = true;
            this.lbl_asunto.Location = new System.Drawing.Point(33, 339);
            this.lbl_asunto.Name = "lbl_asunto";
            this.lbl_asunto.Size = new System.Drawing.Size(51, 16);
            this.lbl_asunto.TabIndex = 6;
            this.lbl_asunto.Text = "Asunto:";
            // 
            // lbl_registro
            // 
            this.lbl_registro.AutoSize = true;
            this.lbl_registro.Location = new System.Drawing.Point(34, 414);
            this.lbl_registro.Name = "lbl_registro";
            this.lbl_registro.Size = new System.Drawing.Size(123, 16);
            this.lbl_registro.TabIndex = 7;
            this.lbl_registro.Text = "Fecha De Registro:";
            // 
            // btn_registro
            // 
            this.btn_registro.Location = new System.Drawing.Point(88, 474);
            this.btn_registro.Name = "btn_registro";
            this.btn_registro.Size = new System.Drawing.Size(146, 47);
            this.btn_registro.TabIndex = 8;
            this.btn_registro.Text = "REGISTRAR";
            this.btn_registro.UseVisualStyleBackColor = true;
            this.btn_registro.Click += new System.EventHandler(this.btn_registro_Click);
            // 
            // btn_limpiar
            // 
            this.btn_limpiar.Location = new System.Drawing.Point(268, 474);
            this.btn_limpiar.Name = "btn_limpiar";
            this.btn_limpiar.Size = new System.Drawing.Size(146, 47);
            this.btn_limpiar.TabIndex = 9;
            this.btn_limpiar.Text = "LIMPIAR";
            this.btn_limpiar.UseVisualStyleBackColor = true;
            this.btn_limpiar.Click += new System.EventHandler(this.btn_limpiar_Click);
            // 
            // btn_volver
            // 
            this.btn_volver.Location = new System.Drawing.Point(454, 474);
            this.btn_volver.Name = "btn_volver";
            this.btn_volver.Size = new System.Drawing.Size(146, 47);
            this.btn_volver.TabIndex = 10;
            this.btn_volver.Text = "VOLVER";
            this.btn_volver.UseVisualStyleBackColor = true;
            this.btn_volver.Click += new System.EventHandler(this.btn_volver_Click);
            // 
            // txtbox_nombre
            // 
            this.txtbox_nombre.Location = new System.Drawing.Point(221, 206);
            this.txtbox_nombre.Name = "txtbox_nombre";
            this.txtbox_nombre.Size = new System.Drawing.Size(346, 22);
            this.txtbox_nombre.TabIndex = 11;
            // 
            // txtbox_dni
            // 
            this.txtbox_dni.Location = new System.Drawing.Point(221, 164);
            this.txtbox_dni.Name = "txtbox_dni";
            this.txtbox_dni.Size = new System.Drawing.Size(346, 22);
            this.txtbox_dni.TabIndex = 12;
            // 
            // txtbox_codigo
            // 
            this.txtbox_codigo.Location = new System.Drawing.Point(221, 119);
            this.txtbox_codigo.Name = "txtbox_codigo";
            this.txtbox_codigo.Size = new System.Drawing.Size(346, 22);
            this.txtbox_codigo.TabIndex = 13;
            // 
            // txtbox_apellido
            // 
            this.txtbox_apellido.Location = new System.Drawing.Point(221, 248);
            this.txtbox_apellido.Name = "txtbox_apellido";
            this.txtbox_apellido.Size = new System.Drawing.Size(346, 22);
            this.txtbox_apellido.TabIndex = 14;
            // 
            // combobox_tipo
            // 
            this.combobox_tipo.FormattingEnabled = true;
            this.combobox_tipo.Items.AddRange(new object[] {
            "Solicitud",
            "Oficio",
            "Carta",
            "Reclamo",
            "Otros"});
            this.combobox_tipo.Location = new System.Drawing.Point(221, 288);
            this.combobox_tipo.Name = "combobox_tipo";
            this.combobox_tipo.Size = new System.Drawing.Size(346, 24);
            this.combobox_tipo.TabIndex = 15;
            // 
            // txtbox_asunto
            // 
            this.txtbox_asunto.Location = new System.Drawing.Point(221, 336);
            this.txtbox_asunto.Name = "txtbox_asunto";
            this.txtbox_asunto.Size = new System.Drawing.Size(346, 22);
            this.txtbox_asunto.TabIndex = 16;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(218, 414);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(14, 16);
            this.lblFecha.TabIndex = 17;
            this.lblFecha.Text = "0";
            // 
            // FrmRegistroExpedientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(699, 564);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.txtbox_asunto);
            this.Controls.Add(this.combobox_tipo);
            this.Controls.Add(this.txtbox_apellido);
            this.Controls.Add(this.txtbox_codigo);
            this.Controls.Add(this.txtbox_dni);
            this.Controls.Add(this.txtbox_nombre);
            this.Controls.Add(this.btn_volver);
            this.Controls.Add(this.btn_limpiar);
            this.Controls.Add(this.btn_registro);
            this.Controls.Add(this.lbl_registro);
            this.Controls.Add(this.lbl_asunto);
            this.Controls.Add(this.lbl_tipo);
            this.Controls.Add(this.lbl_apellido);
            this.Controls.Add(this.lbl_nombre);
            this.Controls.Add(this.lbl_dni);
            this.Controls.Add(this.lbl_codigo);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "FrmRegistroExpedientes";
            this.Text = "FrmRegistroExpedientes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_titulo;
        private System.Windows.Forms.Label lbl_codigo;
        private System.Windows.Forms.Label lbl_dni;
        private System.Windows.Forms.Label lbl_nombre;
        private System.Windows.Forms.Label lbl_apellido;
        private System.Windows.Forms.Label lbl_tipo;
        private System.Windows.Forms.Label lbl_asunto;
        private System.Windows.Forms.Label lbl_registro;
        private System.Windows.Forms.Button btn_registro;
        private System.Windows.Forms.Button btn_limpiar;
        private System.Windows.Forms.Button btn_volver;
        private System.Windows.Forms.TextBox txtbox_nombre;
        private System.Windows.Forms.TextBox txtbox_dni;
        private System.Windows.Forms.TextBox txtbox_codigo;
        private System.Windows.Forms.TextBox txtbox_apellido;
        private System.Windows.Forms.ComboBox combobox_tipo;
        private System.Windows.Forms.TextBox txtbox_asunto;
        private System.Windows.Forms.Label lblFecha;
    }
}