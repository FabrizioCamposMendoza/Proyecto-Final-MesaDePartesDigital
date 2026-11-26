namespace Proyecto_WF_EF_
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbl_titulo = new System.Windows.Forms.Label();
            this.lbl_usu = new System.Windows.Forms.Label();
            this.txtbox_usu = new System.Windows.Forms.TextBox();
            this.lbl_contra = new System.Windows.Forms.Label();
            this.txtbox_contra = new System.Windows.Forms.TextBox();
            this.btn_ingresar = new System.Windows.Forms.Button();
            this.btn_salir = new System.Windows.Forms.Button();
            this.btn_nuevo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_titulo
            // 
            this.lbl_titulo.AutoSize = true;
            this.lbl_titulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_titulo.Location = new System.Drawing.Point(70, 24);
            this.lbl_titulo.Name = "lbl_titulo";
            this.lbl_titulo.Size = new System.Drawing.Size(535, 58);
            this.lbl_titulo.TabIndex = 0;
            this.lbl_titulo.Text = "Mesa De Partes Digital";
            // 
            // lbl_usu
            // 
            this.lbl_usu.AutoSize = true;
            this.lbl_usu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_usu.Location = new System.Drawing.Point(142, 112);
            this.lbl_usu.Name = "lbl_usu";
            this.lbl_usu.Size = new System.Drawing.Size(79, 24);
            this.lbl_usu.TabIndex = 1;
            this.lbl_usu.Text = "Usuario:";
            // 
            // txtbox_usu
            // 
            this.txtbox_usu.Location = new System.Drawing.Point(146, 139);
            this.txtbox_usu.Name = "txtbox_usu";
            this.txtbox_usu.Size = new System.Drawing.Size(362, 22);
            this.txtbox_usu.TabIndex = 2;
            // 
            // lbl_contra
            // 
            this.lbl_contra.AutoSize = true;
            this.lbl_contra.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_contra.Location = new System.Drawing.Point(142, 197);
            this.lbl_contra.Name = "lbl_contra";
            this.lbl_contra.Size = new System.Drawing.Size(111, 24);
            this.lbl_contra.TabIndex = 3;
            this.lbl_contra.Text = "Contraseña:";
            // 
            // txtbox_contra
            // 
            this.txtbox_contra.Location = new System.Drawing.Point(146, 224);
            this.txtbox_contra.Name = "txtbox_contra";
            this.txtbox_contra.Size = new System.Drawing.Size(362, 22);
            this.txtbox_contra.TabIndex = 4;
            this.txtbox_contra.UseSystemPasswordChar = true;
            // 
            // btn_ingresar
            // 
            this.btn_ingresar.Location = new System.Drawing.Point(203, 267);
            this.btn_ingresar.Name = "btn_ingresar";
            this.btn_ingresar.Size = new System.Drawing.Size(264, 59);
            this.btn_ingresar.TabIndex = 5;
            this.btn_ingresar.Text = "INGRESAR";
            this.btn_ingresar.UseVisualStyleBackColor = true;
            this.btn_ingresar.Click += new System.EventHandler(this.btn_ingresar_Click);
            // 
            // btn_salir
            // 
            this.btn_salir.Location = new System.Drawing.Point(203, 421);
            this.btn_salir.Name = "btn_salir";
            this.btn_salir.Size = new System.Drawing.Size(264, 59);
            this.btn_salir.TabIndex = 6;
            this.btn_salir.Text = "SALIR";
            this.btn_salir.UseVisualStyleBackColor = true;
            this.btn_salir.Click += new System.EventHandler(this.btn_salir_Click);
            // 
            // btn_nuevo
            // 
            this.btn_nuevo.Location = new System.Drawing.Point(203, 342);
            this.btn_nuevo.Name = "btn_nuevo";
            this.btn_nuevo.Size = new System.Drawing.Size(264, 59);
            this.btn_nuevo.TabIndex = 7;
            this.btn_nuevo.Text = "REGISTRAR USUARIO NUEVO";
            this.btn_nuevo.UseVisualStyleBackColor = true;
            this.btn_nuevo.Click += new System.EventHandler(this.btn_nuevo_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(673, 508);
            this.Controls.Add(this.btn_nuevo);
            this.Controls.Add(this.btn_salir);
            this.Controls.Add(this.btn_ingresar);
            this.Controls.Add(this.txtbox_contra);
            this.Controls.Add(this.lbl_contra);
            this.Controls.Add(this.txtbox_usu);
            this.Controls.Add(this.lbl_usu);
            this.Controls.Add(this.lbl_titulo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_titulo;
        private System.Windows.Forms.Label lbl_usu;
        private System.Windows.Forms.TextBox txtbox_usu;
        private System.Windows.Forms.Label lbl_contra;
        private System.Windows.Forms.TextBox txtbox_contra;
        private System.Windows.Forms.Button btn_ingresar;
        private System.Windows.Forms.Button btn_salir;
        private System.Windows.Forms.Button btn_nuevo;
    }
}

