namespace Proyecto_WF_EF_
{
    partial class FrmPrincipal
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
            this.lbl_menu = new System.Windows.Forms.Label();
            this.btn_registrar = new System.Windows.Forms.Button();
            this.btn_gestionar = new System.Windows.Forms.Button();
            this.btn_salir = new System.Windows.Forms.Button();
            this.btn_persoresgitradas = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titulo.Location = new System.Drawing.Point(127, 30);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(365, 39);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Mesa De Partes Digital";
            // 
            // lbl_menu
            // 
            this.lbl_menu.AutoSize = true;
            this.lbl_menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_menu.Location = new System.Drawing.Point(207, 96);
            this.lbl_menu.Name = "lbl_menu";
            this.lbl_menu.Size = new System.Drawing.Size(181, 29);
            this.lbl_menu.TabIndex = 1;
            this.lbl_menu.Text = "Menú Principal";
            // 
            // btn_registrar
            // 
            this.btn_registrar.Location = new System.Drawing.Point(103, 159);
            this.btn_registrar.Name = "btn_registrar";
            this.btn_registrar.Size = new System.Drawing.Size(177, 65);
            this.btn_registrar.TabIndex = 2;
            this.btn_registrar.Text = "REGISTRAR EXPEDIENTE";
            this.btn_registrar.UseVisualStyleBackColor = true;
            this.btn_registrar.Click += new System.EventHandler(this.btn_registrar_Click);
            // 
            // btn_gestionar
            // 
            this.btn_gestionar.Location = new System.Drawing.Point(333, 159);
            this.btn_gestionar.Name = "btn_gestionar";
            this.btn_gestionar.Size = new System.Drawing.Size(176, 65);
            this.btn_gestionar.TabIndex = 3;
            this.btn_gestionar.Text = "GESTIONAR EXPEDIENTES";
            this.btn_gestionar.UseVisualStyleBackColor = true;
            this.btn_gestionar.Click += new System.EventHandler(this.btn_gestionar_Click);
            // 
            // btn_salir
            // 
            this.btn_salir.Location = new System.Drawing.Point(104, 262);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(176, 65);
            this.btn_salir.TabIndex = 4;
            this.btn_salir.Text = "CERRAR SESION";
            this.btn_salir.UseVisualStyleBackColor = true;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // btn_persoresgitradas
            // 
            this.btn_persoresgitradas.Location = new System.Drawing.Point(333, 262);
            this.btn_persoresgitradas.Name = "btn_persoresgitradas";
            this.btn_persoresgitradas.Size = new System.Drawing.Size(176, 65);
            this.btn_persoresgitradas.TabIndex = 5;
            this.btn_persoresgitradas.Text = "ADMINISTRAR USUARIOS";
            this.btn_persoresgitradas.UseVisualStyleBackColor = true;
            this.btn_persoresgitradas.Click += new System.EventHandler(this.btn_persoresgitradas_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(615, 451);
            this.Controls.Add(this.btn_persoresgitradas);
            this.Controls.Add(this.btn_salir);
            this.Controls.Add(this.btn_gestionar);
            this.Controls.Add(this.btn_registrar);
            this.Controls.Add(this.lbl_menu);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "FrmPrincipal";
            this.Text = "FrmPrincipal";
            this.Load += new System.EventHandler(this.FrmPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_titulo;
        private System.Windows.Forms.Label lbl_menu;
        private System.Windows.Forms.Button btn_registrar;
        private System.Windows.Forms.Button btn_gestionar;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.Button btn_persoresgitradas;
    }
}