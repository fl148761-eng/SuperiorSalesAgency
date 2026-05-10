namespace SuperiorSalesAgency.CapaPresentacion
{
    partial class FrmHistorialVentas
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listViewVentas = new System.Windows.Forms.ListView();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.listViewDetalle = new System.Windows.Forms.ListView();
            this.btnMenu = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listViewVentas);
            this.groupBox1.Location = new System.Drawing.Point(31, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(529, 191);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "VENTAS";
            // 
            // listViewVentas
            // 
            this.listViewVentas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewVentas.FullRowSelect = true;
            this.listViewVentas.GridLines = true;
            this.listViewVentas.HideSelection = false;
            this.listViewVentas.Location = new System.Drawing.Point(3, 16);
            this.listViewVentas.Name = "listViewVentas";
            this.listViewVentas.Size = new System.Drawing.Size(523, 172);
            this.listViewVentas.TabIndex = 0;
            this.listViewVentas.UseCompatibleStateImageBehavior = false;
            this.listViewVentas.View = System.Windows.Forms.View.Details;
            this.listViewVentas.SelectedIndexChanged += new System.EventHandler(this.listViewVentas_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(212, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 31);
            this.label1.TabIndex = 2;
            this.label1.Text = "HISTORIAL";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.listViewDetalle);
            this.groupBox2.Location = new System.Drawing.Point(31, 266);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(529, 191);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "DETALLE DE PRODUCTOS";
            // 
            // listViewDetalle
            // 
            this.listViewDetalle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listViewDetalle.FullRowSelect = true;
            this.listViewDetalle.GridLines = true;
            this.listViewDetalle.HideSelection = false;
            this.listViewDetalle.Location = new System.Drawing.Point(3, 16);
            this.listViewDetalle.Name = "listViewDetalle";
            this.listViewDetalle.Size = new System.Drawing.Size(523, 172);
            this.listViewDetalle.TabIndex = 0;
            this.listViewDetalle.UseCompatibleStateImageBehavior = false;
            this.listViewDetalle.View = System.Windows.Forms.View.Details;
            // 
            // btnMenu
            // 
            this.btnMenu.Location = new System.Drawing.Point(492, 12);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Size = new System.Drawing.Size(83, 23);
            this.btnMenu.TabIndex = 16;
            this.btnMenu.Text = "MENÚ";
            this.btnMenu.UseVisualStyleBackColor = true;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // FrmHistorialVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(588, 470);
            this.Controls.Add(this.btnMenu);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox1);
            this.Name = "FrmHistorialVentas";
            this.Text = "FrmHistorialVentas";
            this.Load += new System.EventHandler(this.FrmHistorialVentas_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ListView listViewVentas;
        private System.Windows.Forms.ListView listViewDetalle;
        private System.Windows.Forms.Button btnMenu;
    }
}