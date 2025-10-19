namespace _4JLSC.EdgarRamos.Act11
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
            this.lbCampo = new System.Windows.Forms.Label();
            this.tbGuardar = new System.Windows.Forms.TextBox();
            this.tbBusqueda = new System.Windows.Forms.Button();
            this.btTodo = new System.Windows.Forms.Button();
            this.dgvRegistros = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistros)).BeginInit();
            this.SuspendLayout();
            // 
            // lbCampo
            // 
            this.lbCampo.AutoSize = true;
            this.lbCampo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCampo.Location = new System.Drawing.Point(22, 38);
            this.lbCampo.Name = "lbCampo";
            this.lbCampo.Size = new System.Drawing.Size(67, 18);
            this.lbCampo.TabIndex = 0;
            this.lbCampo.Text = "Campo:";
            // 
            // tbGuardar
            // 
            this.tbGuardar.Location = new System.Drawing.Point(123, 38);
            this.tbGuardar.Name = "tbGuardar";
            this.tbGuardar.Size = new System.Drawing.Size(134, 20);
            this.tbGuardar.TabIndex = 1;
            // 
            // tbBusqueda
            // 
            this.tbBusqueda.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tbBusqueda.Location = new System.Drawing.Point(403, 16);
            this.tbBusqueda.Name = "tbBusqueda";
            this.tbBusqueda.Size = new System.Drawing.Size(127, 57);
            this.tbBusqueda.TabIndex = 2;
            this.tbBusqueda.Text = "Buscar";
            this.tbBusqueda.UseVisualStyleBackColor = true;
            // 
            // btTodo
            // 
            this.btTodo.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTodo.Location = new System.Drawing.Point(585, 16);
            this.btTodo.Name = "btTodo";
            this.btTodo.Size = new System.Drawing.Size(127, 57);
            this.btTodo.TabIndex = 3;
            this.btTodo.Text = "Mostrar Todo";
            this.btTodo.UseVisualStyleBackColor = true;
            // 
            // dgvRegistros
            // 
            this.dgvRegistros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRegistros.Location = new System.Drawing.Point(47, 105);
            this.dgvRegistros.Name = "dgvRegistros";
            this.dgvRegistros.Size = new System.Drawing.Size(653, 228);
            this.dgvRegistros.TabIndex = 4;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(759, 373);
            this.Controls.Add(this.dgvRegistros);
            this.Controls.Add(this.btTodo);
            this.Controls.Add(this.tbBusqueda);
            this.Controls.Add(this.tbGuardar);
            this.Controls.Add(this.lbCampo);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistros)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbCampo;
        private System.Windows.Forms.TextBox tbGuardar;
        private System.Windows.Forms.Button tbBusqueda;
        private System.Windows.Forms.Button btTodo;
        private System.Windows.Forms.DataGridView dgvRegistros;
    }
}

