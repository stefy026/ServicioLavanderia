namespace ServicioLavanderia
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing == true && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCliente = new System.Windows.Forms.Label();
            this.lblTipoServicio = new System.Windows.Forms.Label();
            this.lblKilos = new System.Windows.Forms.Label();
            this.lblServicio = new System.Windows.Forms.Label();
            this.txtCliente = new System.Windows.Forms.TextBox();
            this.txtKilos = new System.Windows.Forms.TextBox();
            this.cmbServicio = new System.Windows.Forms.ComboBox();
            this.chckUrgente = new System.Windows.Forms.CheckBox();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.txtResultado = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // 
            // lblCliente
            // 
            this.lblCliente.AutoSize = true;
            this.lblCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblCliente.Location = new System.Drawing.Point(45, 45);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(128, 23);
            this.lblCliente.TabIndex = 0;
            this.lblCliente.Text = "Nombre cliente:";

            // 
            // lblTipoServicio
            // 
            this.lblTipoServicio.AutoSize = true;
            this.lblTipoServicio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTipoServicio.Location = new System.Drawing.Point(45, 120);
            this.lblTipoServicio.Name = "lblTipoServicio";
            this.lblTipoServicio.Size = new System.Drawing.Size(128, 23);
            this.lblTipoServicio.TabIndex = 1;
            this.lblTipoServicio.Text = "Tipo de servicio:";

            // 
            // lblKilos
            // 
            this.lblKilos.AutoSize = true;
            this.lblKilos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKilos.Location = new System.Drawing.Point(45, 195);
            this.lblKilos.Name = "lblKilos";
            this.lblKilos.Size = new System.Drawing.Size(49, 23);
            this.lblKilos.TabIndex = 2;
            this.lblKilos.Text = "Kilos:";

            // 
            // lblServicio
            // 
            this.lblServicio.AutoSize = true;
            this.lblServicio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblServicio.Location = new System.Drawing.Point(45, 285);
            this.lblServicio.Name = "lblServicio";
            this.lblServicio.Size = new System.Drawing.Size(169, 23);
            this.lblServicio.TabIndex = 3;
            this.lblServicio.Text = "Servicio adicional:";

            // 
            // txtCliente
            // 
            this.txtCliente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCliente.Location = new System.Drawing.Point(220, 42);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.Size = new System.Drawing.Size(300, 30);
            this.txtCliente.TabIndex = 4;

            // 
            // txtKilos
            // 
            this.txtKilos.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKilos.Location = new System.Drawing.Point(220, 192);
            this.txtKilos.Name = "txtKilos";
            this.txtKilos.Size = new System.Drawing.Size(160, 30);
            this.txtKilos.TabIndex = 5;

            // 
            // cmbServicio
            // 
            this.cmbServicio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbServicio.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbServicio.FormattingEnabled = true;
            this.cmbServicio.Location = new System.Drawing.Point(220, 117);
            this.cmbServicio.Name = "cmbServicio";
            this.cmbServicio.Size = new System.Drawing.Size(300, 31);
            this.cmbServicio.TabIndex = 6;

            // 
            // chckUrgente
            // 
            this.chckUrgente.AutoSize = true;
            this.chckUrgente.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.chckUrgente.Location = new System.Drawing.Point(220, 285);
            this.chckUrgente.Name = "chckUrgente";
            this.chckUrgente.Size = new System.Drawing.Size(159, 27);
            this.chckUrgente.TabIndex = 7;
            this.chckUrgente.Text = "Servicio urgente";
            this.chckUrgente.UseVisualStyleBackColor = true;

            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalcular.Location = new System.Drawing.Point(50, 370);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(130, 45);
            this.btnCalcular.TabIndex = 8;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);

            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.Location = new System.Drawing.Point(220, 370);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 45);
            this.btnLimpiar.TabIndex = 9;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // 
            // btnSalir
            // 
            this.btnSalir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.Location = new System.Drawing.Point(390, 370);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(130, 45);
            this.btnSalir.TabIndex = 10;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);

            // 
            // txtResultado
            // 
            this.txtResultado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtResultado.Location = new System.Drawing.Point(570, 42);
            this.txtResultado.Multiline = true;
            this.txtResultado.Name = "txtResultado";
            this.txtResultado.ReadOnly = true;
            this.txtResultado.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResultado.Size = new System.Drawing.Size(430, 373);
            this.txtResultado.TabIndex = 11;

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1040, 470);
            this.Controls.Add(this.txtResultado);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnCalcular);
            this.Controls.Add(this.chckUrgente);
            this.Controls.Add(this.cmbServicio);
            this.Controls.Add(this.txtKilos);
            this.Controls.Add(this.txtCliente);
            this.Controls.Add(this.lblServicio);
            this.Controls.Add(this.lblKilos);
            this.Controls.Add(this.lblTipoServicio);
            this.Controls.Add(this.lblCliente);
            this.Name = "Form1";
            this.Text = "Servicio de Lavandería - Métodos";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.Label lblTipoServicio;
        private System.Windows.Forms.Label lblKilos;
        private System.Windows.Forms.Label lblServicio;
        private System.Windows.Forms.TextBox txtCliente;
        private System.Windows.Forms.TextBox txtKilos;
        private System.Windows.Forms.ComboBox cmbServicio;
        private System.Windows.Forms.CheckBox chckUrgente;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.TextBox txtResultado;
    }
}