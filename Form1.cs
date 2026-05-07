using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FinanzasIntereses
{
    public partial class Form1 : Form
    {
        private readonly Repositorio _repo;
        private List<ResultadoCalculo> _resultados = new List<ResultadoCalculo>();
        private List<TasaEscalonada> _tasasEscalonadas = new List<TasaEscalonada>();

        public Form1()
        {
            InitializeComponent();

            try
            {
                // El nombre debe coincidir exactamente con el de App.config
                string conn = ConfigurationManager
                    .ConnectionStrings["FinanzasIntereses"]
                    .ConnectionString;

                _repo = new Repositorio(conn);
            }
            catch
            {
                // En tiempo de diseño, esto puede fallar. No hacer nada.
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            load();
        }


        // ── Insertar ───────────────────────────────────────────────────

        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            if (_repo == null)
            {
                MessageBox.Show("Error: El repositorio no está inicializado.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(montoTextBox.Text, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido (número positivo).",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = tipoComboBox.Text;
            if (tipo != "APORTE" && tipo != "RETIRO")
            {
                MessageBox.Show("Seleccione el tipo: APORTE o RETIRO.",
                                "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Los retiros se guardan como valor negativo en la BD
            decimal montoFinal = tipo == "RETIRO" ? -monto : monto;

            var mov = new Movimiento
            {
                Fecha = fechaDateTimePicker.Value.Date,
                Monto = montoFinal,
                Tipo = tipo,
                Descripcion = descripcionTextBox.Text
            };

            try
            {
                // Guardar en base de datos
                _repo.InsertarMovimiento(mov);

                load(); 

                // Limpiar campos
                montoTextBox.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar movimiento:\n{ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void load()
        {

            tipoComboBox.Text = "APORTE"; // Valor por defecto
            montoTextBox.Focus();

            // Opción A: ejecutar el stored procedure (calcula y guarda en ResultadosCalculo)
            _repo.EjecutarCalculoSP();
            _resultados = _repo.ObtenerResultados();

            resultadosCalculoDataGridView.DataSource = null;
            resultadosCalculoDataGridView.DataSource = _resultados;

            resultadosCalculoDataGridView.RowPrePaint += (s, e) =>
            {
                var row = resultadosCalculoDataGridView.Rows[e.RowIndex];
                if (row.DataBoundItem is ResultadoCalculo r)
                {
                    if (r.Fecha > DateTime.Today)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 252, 235); // amarillo suave = proyección
                    else if (r.Tipo == "INTERES")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(235, 250, 242); // verde suave = interés acreditado
                    else
                        row.DefaultCellStyle.BackColor = Color.White;
                }
            };

            _tasasEscalonadas = _repo.ObtenerTasas();
            dataTasas.DataSource = null;
            dataTasas.DataSource = _tasasEscalonadas;

            ActualizarSaldoHeader();
        }


        private void ActualizarSaldoHeader()
        {
            if (_resultados == null || _resultados.Count == 0) return;

            var ultimo = _resultados
                .Where(r => r.Fecha <= DateTime.Today)
                .OrderByDescending(r => r.Fecha)
                .FirstOrDefault();

            if (ultimo != null)
                lblSaldoActual.Text = $"Saldo actual:  L {ultimo.SaldoFinal:N2}";
        }

    }
}