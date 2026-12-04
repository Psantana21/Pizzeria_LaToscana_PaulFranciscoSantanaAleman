namespace Pizzeria_LaToscana_PaulFranciscoSantanaAleman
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
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.grpTamano = new System.Windows.Forms.GroupBox();
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.grpEntrega = new System.Windows.Forms.GroupBox();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.rbPersonal = new System.Windows.Forms.RadioButton();
            this.rbMediana = new System.Windows.Forms.RadioButton();
            this.rbFamiliar = new System.Windows.Forms.RadioButton();
            this.chkQueso = new System.Windows.Forms.CheckBox();
            this.chkPepperoni = new System.Windows.Forms.CheckBox();
            this.chkVegetales = new System.Windows.Forms.CheckBox();
            this.rbLocal = new System.Windows.Forms.RadioButton();
            this.rbDomicilio = new System.Windows.Forms.RadioButton();
            this.rbLlevar = new System.Windows.Forms.RadioButton();
            this.lblTextoSubtotal = new System.Windows.Forms.Label();
            this.lblTextoDescuento = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblTextoRecargo = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblTextoTotal = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            this.grpTamano.SuspendLayout();
            this.grpExtras.SuspendLayout();
            this.grpEntrega.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.BackColor = System.Drawing.Color.Maroon;
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(15, 15);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(750, 85);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // grpCliente
            // 
            this.grpCliente.Controls.Add(this.nudCantidad);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblCantidad);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Location = new System.Drawing.Point(15, 115);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(750, 100);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del pedido";
            // 
            // grpTamano
            // 
            this.grpTamano.Controls.Add(this.rbFamiliar);
            this.grpTamano.Controls.Add(this.rbMediana);
            this.grpTamano.Controls.Add(this.rbPersonal);
            this.grpTamano.Location = new System.Drawing.Point(15, 230);
            this.grpTamano.Name = "grpTamano";
            this.grpTamano.Size = new System.Drawing.Size(240, 145);
            this.grpTamano.TabIndex = 2;
            this.grpTamano.TabStop = false;
            this.grpTamano.Text = "Tamaño";
            // 
            // grpExtras
            // 
            this.grpExtras.Controls.Add(this.chkVegetales);
            this.grpExtras.Controls.Add(this.chkPepperoni);
            this.grpExtras.Controls.Add(this.chkQueso);
            this.grpExtras.Location = new System.Drawing.Point(270, 230);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Size = new System.Drawing.Size(240, 145);
            this.grpExtras.TabIndex = 3;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Extras";
            // 
            // grpEntrega
            // 
            this.grpEntrega.Controls.Add(this.rbLlevar);
            this.grpEntrega.Controls.Add(this.rbDomicilio);
            this.grpEntrega.Controls.Add(this.rbLocal);
            this.grpEntrega.Location = new System.Drawing.Point(525, 230);
            this.grpEntrega.Name = "grpEntrega";
            this.grpEntrega.Size = new System.Drawing.Size(240, 145);
            this.grpEntrega.TabIndex = 4;
            this.grpEntrega.TabStop = false;
            this.grpEntrega.Text = "Entrega";
            // 
            // pnlResumen
            // 
            this.pnlResumen.BackColor = System.Drawing.Color.Linen;
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblTextoTotal);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblTextoRecargo);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblTextoDescuento);
            this.pnlResumen.Controls.Add(this.lblTextoSubtotal);
            this.pnlResumen.Location = new System.Drawing.Point(15, 390);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(750, 130);
            this.pnlResumen.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Gainsboro;
            this.panel1.Controls.Add(this.btnLimpiar);
            this.panel1.Controls.Add(this.btnSalir);
            this.panel1.Controls.Add(this.btnCalcular);
            this.panel1.Location = new System.Drawing.Point(15, 535);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(750, 55);
            this.panel1.TabIndex = 6;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(200, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(330, 40);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "PIZZERÍA LA TOSCANA";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(300, 50);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(148, 21);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Registro de pedidos";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(6, 26);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(93, 13);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(6, 67);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(52, 13);
            this.lblTelefono.TabIndex = 1;
            this.lblTelefono.Text = "Teléfono:";
            // 
            // lblCantidad
            // 
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(301, 67);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(52, 13);
            this.lblCantidad.TabIndex = 2;
            this.lblCantidad.Text = "Cantidad:";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(105, 23);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(516, 20);
            this.txtNombre.TabIndex = 3;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(64, 64);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(231, 20);
            this.txtTelefono.TabIndex = 4;
            // 
            // nudCantidad
            // 
            this.nudCantidad.Location = new System.Drawing.Point(359, 65);
            this.nudCantidad.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(136, 20);
            this.nudCantidad.TabIndex = 5;
            this.nudCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // rbPersonal
            // 
            this.rbPersonal.AutoSize = true;
            this.rbPersonal.Location = new System.Drawing.Point(15, 30);
            this.rbPersonal.Name = "rbPersonal";
            this.rbPersonal.Size = new System.Drawing.Size(66, 17);
            this.rbPersonal.TabIndex = 0;
            this.rbPersonal.TabStop = true;
            this.rbPersonal.Text = "Personal";
            this.rbPersonal.UseVisualStyleBackColor = true;
            // 
            // rbMediana
            // 
            this.rbMediana.AutoSize = true;
            this.rbMediana.Location = new System.Drawing.Point(15, 65);
            this.rbMediana.Name = "rbMediana";
            this.rbMediana.Size = new System.Drawing.Size(66, 17);
            this.rbMediana.TabIndex = 1;
            this.rbMediana.TabStop = true;
            this.rbMediana.Text = "Mediana";
            this.rbMediana.UseVisualStyleBackColor = true;
            // 
            // rbFamiliar
            // 
            this.rbFamiliar.AutoSize = true;
            this.rbFamiliar.Location = new System.Drawing.Point(15, 100);
            this.rbFamiliar.Name = "rbFamiliar";
            this.rbFamiliar.Size = new System.Drawing.Size(60, 17);
            this.rbFamiliar.TabIndex = 2;
            this.rbFamiliar.TabStop = true;
            this.rbFamiliar.Text = "Familiar";
            this.rbFamiliar.UseVisualStyleBackColor = true;
            // 
            // chkQueso
            // 
            this.chkQueso.AutoSize = true;
            this.chkQueso.Location = new System.Drawing.Point(15, 30);
            this.chkQueso.Name = "chkQueso";
            this.chkQueso.Size = new System.Drawing.Size(83, 17);
            this.chkQueso.TabIndex = 0;
            this.chkQueso.Text = "Queso extra";
            this.chkQueso.UseVisualStyleBackColor = true;
            // 
            // chkPepperoni
            // 
            this.chkPepperoni.AutoSize = true;
            this.chkPepperoni.Location = new System.Drawing.Point(15, 65);
            this.chkPepperoni.Name = "chkPepperoni";
            this.chkPepperoni.Size = new System.Drawing.Size(74, 17);
            this.chkPepperoni.TabIndex = 1;
            this.chkPepperoni.Text = "Pepperoni";
            this.chkPepperoni.UseVisualStyleBackColor = true;
            // 
            // chkVegetales
            // 
            this.chkVegetales.AutoSize = true;
            this.chkVegetales.Location = new System.Drawing.Point(15, 100);
            this.chkVegetales.Name = "chkVegetales";
            this.chkVegetales.Size = new System.Drawing.Size(73, 17);
            this.chkVegetales.TabIndex = 2;
            this.chkVegetales.Text = "Vegetales";
            this.chkVegetales.UseVisualStyleBackColor = true;
            // 
            // rbLocal
            // 
            this.rbLocal.AutoSize = true;
            this.rbLocal.Location = new System.Drawing.Point(15, 100);
            this.rbLocal.Name = "rbLocal";
            this.rbLocal.Size = new System.Drawing.Size(74, 17);
            this.rbLocal.TabIndex = 0;
            this.rbLocal.TabStop = true;
            this.rbLocal.Text = "En el local";
            this.rbLocal.UseVisualStyleBackColor = true;
            // 
            // rbDomicilio
            // 
            this.rbDomicilio.AutoSize = true;
            this.rbDomicilio.Location = new System.Drawing.Point(15, 65);
            this.rbDomicilio.Name = "rbDomicilio";
            this.rbDomicilio.Size = new System.Drawing.Size(75, 17);
            this.rbDomicilio.TabIndex = 1;
            this.rbDomicilio.TabStop = true;
            this.rbDomicilio.Text = "A domicilio";
            this.rbDomicilio.UseVisualStyleBackColor = true;
            // 
            // rbLlevar
            // 
            this.rbLlevar.AutoSize = true;
            this.rbLlevar.Location = new System.Drawing.Point(15, 30);
            this.rbLlevar.Name = "rbLlevar";
            this.rbLlevar.Size = new System.Drawing.Size(75, 17);
            this.rbLlevar.TabIndex = 2;
            this.rbLlevar.TabStop = true;
            this.rbLlevar.Text = "Para llevar";
            this.rbLlevar.UseVisualStyleBackColor = true;
            // 
            // lblTextoSubtotal
            // 
            this.lblTextoSubtotal.AutoSize = true;
            this.lblTextoSubtotal.Location = new System.Drawing.Point(20, 15);
            this.lblTextoSubtotal.Name = "lblTextoSubtotal";
            this.lblTextoSubtotal.Size = new System.Drawing.Size(49, 13);
            this.lblTextoSubtotal.TabIndex = 0;
            this.lblTextoSubtotal.Text = "Subtotal:";
            // 
            // lblTextoDescuento
            // 
            this.lblTextoDescuento.AutoSize = true;
            this.lblTextoDescuento.Location = new System.Drawing.Point(20, 45);
            this.lblTextoDescuento.Name = "lblTextoDescuento";
            this.lblTextoDescuento.Size = new System.Drawing.Size(62, 13);
            this.lblTextoDescuento.TabIndex = 1;
            this.lblTextoDescuento.Text = "Descuento:";
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(160, 15);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(53, 13);
            this.lblSubtotal.TabIndex = 2;
            this.lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblDescuento
            // 
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(160, 45);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(53, 13);
            this.lblDescuento.TabIndex = 3;
            this.lblDescuento.Text = "RD$ 0.00";
            // 
            // lblTextoRecargo
            // 
            this.lblTextoRecargo.AutoSize = true;
            this.lblTextoRecargo.Location = new System.Drawing.Point(20, 75);
            this.lblTextoRecargo.Name = "lblTextoRecargo";
            this.lblTextoRecargo.Size = new System.Drawing.Size(51, 13);
            this.lblTextoRecargo.TabIndex = 4;
            this.lblTextoRecargo.Text = "Recargo:";
            // 
            // lblRecargo
            // 
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Location = new System.Drawing.Point(160, 75);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(53, 13);
            this.lblRecargo.TabIndex = 5;
            this.lblRecargo.Text = "RD$ 0.00";
            // 
            // lblTextoTotal
            // 
            this.lblTextoTotal.AutoSize = true;
            this.lblTextoTotal.Location = new System.Drawing.Point(380, 45);
            this.lblTextoTotal.Name = "lblTextoTotal";
            this.lblTextoTotal.Size = new System.Drawing.Size(95, 13);
            this.lblTextoTotal.TabIndex = 6;
            this.lblTextoTotal.Text = "TOTAL A PAGAR:";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.Maroon;
            this.lblTotal.Location = new System.Drawing.Point(560, 45);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(118, 32);
            this.lblTotal.TabIndex = 7;
            this.lblTotal.Text = "RD$ 0.00";
            // 
            // btnCalcular
            // 
            this.btnCalcular.Location = new System.Drawing.Point(10, 7);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(230, 40);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular pedido";
            this.btnCalcular.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            this.btnSalir.Location = new System.Drawing.Point(510, 7);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(230, 40);
            this.btnSalir.TabIndex = 1;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(260, 7);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(230, 40);
            this.btnLimpiar.TabIndex = 2;
            this.btnLimpiar.Text = "Nuevo pedido";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(784, 611);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.grpEntrega);
            this.Controls.Add(this.grpExtras);
            this.Controls.Add(this.grpTamano);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.pnlEncabezado);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "La Toscana - Pedidos";
            this.pnlEncabezado.ResumeLayout(false);
            this.pnlEncabezado.PerformLayout();
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            this.grpTamano.ResumeLayout(false);
            this.grpTamano.PerformLayout();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            this.grpEntrega.ResumeLayout(false);
            this.grpEntrega.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.GroupBox grpTamano;
        private System.Windows.Forms.GroupBox grpExtras;
        private System.Windows.Forms.GroupBox grpEntrega;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.RadioButton rbFamiliar;
        private System.Windows.Forms.RadioButton rbMediana;
        private System.Windows.Forms.RadioButton rbPersonal;
        private System.Windows.Forms.CheckBox chkVegetales;
        private System.Windows.Forms.CheckBox chkPepperoni;
        private System.Windows.Forms.CheckBox chkQueso;
        private System.Windows.Forms.RadioButton rbLlevar;
        private System.Windows.Forms.RadioButton rbDomicilio;
        private System.Windows.Forms.RadioButton rbLocal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTextoTotal;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTextoRecargo;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblTextoDescuento;
        private System.Windows.Forms.Label lblTextoSubtotal;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Button btnCalcular;
    }
}

