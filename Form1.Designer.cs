using System;

namespace FinanzasIntereses
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblSaldoActual = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.fechaDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.lblMonto = new System.Windows.Forms.Label();
            this.montoTextBox = new System.Windows.Forms.TextBox();
            this.lblTipo = new System.Windows.Forms.Label();
            this.tipoComboBox = new System.Windows.Forms.ComboBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.descripcionTextBox = new System.Windows.Forms.TextBox();
            this.BtnInsertar = new System.Windows.Forms.Button();
            this.lblResultados = new System.Windows.Forms.Label();
            this.resultadosCalculoDataGridView = new System.Windows.Forms.DataGridView();
            this.dataTasas = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.resultadosCalculoDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataTasas)).BeginInit();
            this.SuspendLayout();
            // 
            // lblSaldoActual
            // 
            this.lblSaldoActual.AutoSize = true;
            this.lblSaldoActual.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblSaldoActual.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblSaldoActual.Location = new System.Drawing.Point(953, 0);
            this.lblSaldoActual.Name = "lblSaldoActual";
            this.lblSaldoActual.Size = new System.Drawing.Size(116, 25);
            this.lblSaldoActual.TabIndex = 1;
            this.lblSaldoActual.Text = "Saldo: L 0.00";
            this.lblSaldoActual.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Location = new System.Drawing.Point(22, 60);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(40, 13);
            this.lblFecha.TabIndex = 2;
            this.lblFecha.Text = "Fecha:";
            // 
            // fechaDateTimePicker
            // 
            this.fechaDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.fechaDateTimePicker.Location = new System.Drawing.Point(102, 60);
            this.fechaDateTimePicker.Name = "fechaDateTimePicker";
            this.fechaDateTimePicker.Size = new System.Drawing.Size(150, 22);
            this.fechaDateTimePicker.TabIndex = 3;
            // 
            // lblMonto
            // 
            this.lblMonto.AutoSize = true;
            this.lblMonto.Location = new System.Drawing.Point(302, 60);
            this.lblMonto.Name = "lblMonto";
            this.lblMonto.Size = new System.Drawing.Size(45, 13);
            this.lblMonto.TabIndex = 4;
            this.lblMonto.Text = "Monto:";
            // 
            // montoTextBox
            // 
            this.montoTextBox.Location = new System.Drawing.Point(382, 60);
            this.montoTextBox.Name = "montoTextBox";
            this.montoTextBox.Size = new System.Drawing.Size(100, 22);
            this.montoTextBox.TabIndex = 5;
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Location = new System.Drawing.Point(522, 60);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(32, 13);
            this.lblTipo.TabIndex = 6;
            this.lblTipo.Text = "Tipo:";
            // 
            // tipoComboBox
            // 
            this.tipoComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tipoComboBox.FormattingEnabled = true;
            this.tipoComboBox.Items.AddRange(new object[] {
            "APORTE",
            "RETIRO"});
            this.tipoComboBox.Location = new System.Drawing.Point(602, 60);
            this.tipoComboBox.Name = "tipoComboBox";
            this.tipoComboBox.Size = new System.Drawing.Size(100, 21);
            this.tipoComboBox.TabIndex = 7;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Location = new System.Drawing.Point(22, 100);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(70, 13);
            this.lblDescripcion.TabIndex = 8;
            this.lblDescripcion.Text = "Descripción:";
            // 
            // descripcionTextBox
            // 
            this.descripcionTextBox.Location = new System.Drawing.Point(102, 100);
            this.descripcionTextBox.Name = "descripcionTextBox";
            this.descripcionTextBox.Size = new System.Drawing.Size(380, 22);
            this.descripcionTextBox.TabIndex = 9;
            // 
            // BtnInsertar
            // 
            this.BtnInsertar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.BtnInsertar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnInsertar.ForeColor = System.Drawing.Color.White;
            this.BtnInsertar.Location = new System.Drawing.Point(522, 100);
            this.BtnInsertar.Name = "BtnInsertar";
            this.BtnInsertar.Size = new System.Drawing.Size(90, 25);
            this.BtnInsertar.TabIndex = 10;
            this.BtnInsertar.Text = "Insertar";
            this.BtnInsertar.UseVisualStyleBackColor = false;
            this.BtnInsertar.Click += new System.EventHandler(this.BtnInsertar_Click);
            // 
            // lblResultados
            // 
            this.lblResultados.AutoSize = true;
            this.lblResultados.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResultados.Location = new System.Drawing.Point(21, 137);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new System.Drawing.Size(163, 20);
            this.lblResultados.TabIndex = 12;
            this.lblResultados.Text = "Resultados del cálculo";
            // 
            // resultadosCalculoDataGridView
            // 
            this.resultadosCalculoDataGridView.AllowUserToAddRows = false;
            this.resultadosCalculoDataGridView.AllowUserToDeleteRows = false;
            this.resultadosCalculoDataGridView.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.resultadosCalculoDataGridView.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.resultadosCalculoDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.resultadosCalculoDataGridView.Location = new System.Drawing.Point(20, 171);
            this.resultadosCalculoDataGridView.Name = "resultadosCalculoDataGridView";
            this.resultadosCalculoDataGridView.ReadOnly = true;
            this.resultadosCalculoDataGridView.RowHeadersVisible = false;
            this.resultadosCalculoDataGridView.Size = new System.Drawing.Size(818, 371);
            this.resultadosCalculoDataGridView.TabIndex = 13;
            // 
            // dataTasas
            // 
            this.dataTasas.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.dataTasas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dataTasas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataTasas.GridColor = System.Drawing.SystemColors.ControlLight;
            this.dataTasas.Location = new System.Drawing.Point(844, 171);
            this.dataTasas.Name = "dataTasas";
            this.dataTasas.RowHeadersVisible = false;
            this.dataTasas.Size = new System.Drawing.Size(211, 371);
            this.dataTasas.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1069, 572);
            this.Controls.Add(this.dataTasas);
            this.Controls.Add(this.lblSaldoActual);
            this.Controls.Add(this.lblFecha);
            this.Controls.Add(this.fechaDateTimePicker);
            this.Controls.Add(this.lblMonto);
            this.Controls.Add(this.montoTextBox);
            this.Controls.Add(this.lblTipo);
            this.Controls.Add(this.tipoComboBox);
            this.Controls.Add(this.lblDescripcion);
            this.Controls.Add(this.descripcionTextBox);
            this.Controls.Add(this.BtnInsertar);
            this.Controls.Add(this.lblResultados);
            this.Controls.Add(this.resultadosCalculoDataGridView);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Finanzas · Intereses Escalonados";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.resultadosCalculoDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataTasas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblSaldoActual;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker fechaDateTimePicker;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.TextBox montoTextBox;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.ComboBox tipoComboBox;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox descripcionTextBox;
        private System.Windows.Forms.Button BtnInsertar;
        private System.Windows.Forms.Label lblResultados;
        private System.Windows.Forms.DataGridView resultadosCalculoDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDias;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaldoAnterior;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTasaAplicada;
        private System.Windows.Forms.DataGridViewTextBoxColumn colInteresGenerado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMovimiento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSaldoFinal;
        private System.Windows.Forms.DataGridView dataTasas;
    }
}
