namespace SuperiorSalesAgency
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnCliente = new System.Windows.Forms.Button();
            this.btnProveedor = new System.Windows.Forms.Button();
            this.btnCategoria = new System.Windows.Forms.Button();
            this.btnProducto = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnHistorial = new System.Windows.Forms.Button();
            this.btnDireccionCliente = new System.Windows.Forms.Button();
            this.btnDireccionProveedor = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(136, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(260, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "MENÚ PRINCIPAL";
            // 
            // btnCliente
            // 
            this.btnCliente.Location = new System.Drawing.Point(57, 63);
            this.btnCliente.Name = "btnCliente";
            this.btnCliente.Size = new System.Drawing.Size(86, 23);
            this.btnCliente.TabIndex = 1;
            this.btnCliente.Text = "CLIENTE";
            this.btnCliente.UseVisualStyleBackColor = true;
            this.btnCliente.Click += new System.EventHandler(this.btnCliente_Click);
            // 
            // btnProveedor
            // 
            this.btnProveedor.Location = new System.Drawing.Point(57, 112);
            this.btnProveedor.Name = "btnProveedor";
            this.btnProveedor.Size = new System.Drawing.Size(86, 23);
            this.btnProveedor.TabIndex = 2;
            this.btnProveedor.Text = "PROVEEDOR";
            this.btnProveedor.UseVisualStyleBackColor = true;
            this.btnProveedor.Click += new System.EventHandler(this.btnProveedor_Click);
            // 
            // btnCategoria
            // 
            this.btnCategoria.Location = new System.Drawing.Point(57, 166);
            this.btnCategoria.Name = "btnCategoria";
            this.btnCategoria.Size = new System.Drawing.Size(86, 23);
            this.btnCategoria.TabIndex = 3;
            this.btnCategoria.Text = "CATEGORÍA";
            this.btnCategoria.UseVisualStyleBackColor = true;
            this.btnCategoria.Click += new System.EventHandler(this.btnCategoria_Click);
            // 
            // btnProducto
            // 
            this.btnProducto.Location = new System.Drawing.Point(218, 63);
            this.btnProducto.Name = "btnProducto";
            this.btnProducto.Size = new System.Drawing.Size(86, 23);
            this.btnProducto.TabIndex = 4;
            this.btnProducto.Text = "PRODUCTO";
            this.btnProducto.UseVisualStyleBackColor = true;
            this.btnProducto.Click += new System.EventHandler(this.btnProducto_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(218, 112);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(86, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "VENTA";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnHistorial
            // 
            this.btnHistorial.Location = new System.Drawing.Point(218, 166);
            this.btnHistorial.Name = "btnHistorial";
            this.btnHistorial.Size = new System.Drawing.Size(86, 23);
            this.btnHistorial.TabIndex = 6;
            this.btnHistorial.Text = "HISTORIAL";
            this.btnHistorial.UseVisualStyleBackColor = true;
            this.btnHistorial.Click += new System.EventHandler(this.btnHistorial_Click);
            // 
            // btnDireccionCliente
            // 
            this.btnDireccionCliente.Location = new System.Drawing.Point(372, 63);
            this.btnDireccionCliente.Name = "btnDireccionCliente";
            this.btnDireccionCliente.Size = new System.Drawing.Size(86, 43);
            this.btnDireccionCliente.TabIndex = 7;
            this.btnDireccionCliente.Text = "DIRECCIÓN DEL CLIENTE";
            this.btnDireccionCliente.UseVisualStyleBackColor = true;
            this.btnDireccionCliente.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnDireccionProveedor
            // 
            this.btnDireccionProveedor.Location = new System.Drawing.Point(372, 112);
            this.btnDireccionProveedor.Name = "btnDireccionProveedor";
            this.btnDireccionProveedor.Size = new System.Drawing.Size(86, 48);
            this.btnDireccionProveedor.TabIndex = 8;
            this.btnDireccionProveedor.Text = "DIRECCIÓN DEL PROVEEDOR";
            this.btnDireccionProveedor.UseVisualStyleBackColor = true;
            this.btnDireccionProveedor.Click += new System.EventHandler(this.btnDireccionProveedor_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(372, 166);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(86, 37);
            this.button2.TabIndex = 9;
            this.button2.Text = "TELÉFONO DEL CLIENTE";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(528, 223);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnDireccionProveedor);
            this.Controls.Add(this.btnDireccionCliente);
            this.Controls.Add(this.btnHistorial);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnProducto);
            this.Controls.Add(this.btnCategoria);
            this.Controls.Add(this.btnProveedor);
            this.Controls.Add(this.btnCliente);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCliente;
        private System.Windows.Forms.Button btnProveedor;
        private System.Windows.Forms.Button btnCategoria;
        private System.Windows.Forms.Button btnProducto;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnHistorial;
        private System.Windows.Forms.Button btnDireccionCliente;
        private System.Windows.Forms.Button btnDireccionProveedor;
        private System.Windows.Forms.Button button2;
    }
}

