using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EXAMEN_2DO_PARCIAL
{
    public partial class Form1 : Form
    {
        SerialPort ArduinoPort;
        delegate void SetTextDelegate(string v);

        public Form1()
        {
            InitializeComponent();

            ArduinoPort = new SerialPort("COM6", 9600, Parity.None, 8, StopBits.One);
            ArduinoPort.DataReceived += DataReceivedHandler;

            tbnombre.TextChanged += validarNombre;
            tbnombre.Leave += validarNombreLeave;
            tbfecha.TextChanged += validarFecha;
            tbfecha.Leave += validarFechaLeave;

            btnConectar.Click += btnConectar_Click;
            btnDesconectar.Click += btnDesconectar_Click;
            btnServo.Click += btnServo_Click;

            this.FormClosing += cerrarPuerto;
        }

        void validarNombre(object sender, EventArgs e)
        {
            TextBox tb = (TextBox)sender;
            if (tb.Text == "")
            {
                MessageBox.Show("Ingrese el nombre de usuario");
            }
        }

        void validarNombreLeave(object sender, EventArgs e)
        {
            if (tbnombre.Text == "")
            {
                MessageBox.Show("Ingrese un nombre");
                tbnombre.Focus();
            }
        }

        void validarFecha(object sender, EventArgs e)
        {
            if (tbfecha.Text == "")
            {
                MessageBox.Show("Ingrese una fecha");
            }
        }

        void validarFechaLeave(object sender, EventArgs e)
        {
            DateTime fecha;
            if (!DateTime.TryParse(tbfecha.Text, out fecha))
            {
                MessageBox.Show("Ingrese bien la fecha.");
                tbfecha.Focus();
            }
        }

        void DataReceivedHandler(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string dato = ArduinoPort.ReadLine();
                mostrarDatos(dato);
            }
            catch { }
        }

        void mostrarDatos(string dato)
        {
            if (InvokeRequired)
            {
                Invoke(new SetTextDelegate(mostrarDatos), dato);
            }
            else
            {
                int valor = 0;
                int.TryParse(dato.Trim(), out valor);
                double voltaje = valor * 5.0 / 1023.0;
                double celsius = voltaje * 100.0;
                double fahrenheit = (celsius * 9 / 5) + 32;
                lbRawValue.Text = valor.ToString();
                lbCelsius.Text = celsius.ToString("0.0");
                lbFahrenheit.Text = fahrenheit.ToString("0.0");
            }
        }

        void btnConectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ArduinoPort.IsOpen)
                {
                    ArduinoPort.Open();
                    lbConexion.Text = "Conectado";
                }
            }
            catch
            {
                MessageBox.Show("No se pudo abrir el puerto COM6");
            }
        }

        void btnDesconectar_Click(object sender, EventArgs e)
        {
            try
            {
                if (ArduinoPort.IsOpen)
                {
                    ArduinoPort.Close();
                    lbConexion.Text = "Desconectado";
                }
            }
            catch { }
        }

        void btnServo_Click(object sender, EventArgs e)
        {
            if (!ArduinoPort.IsOpen)
            {
                MessageBox.Show("Conecte el puerto");
                return;
            }

            if (lbServoEstado.Text == "Apagado")
            {
                ArduinoPort.WriteLine("1");
                lbServoEstado.Text = "Encendido";
            }
            else
            {
                ArduinoPort.WriteLine("0");
                lbServoEstado.Text = "Apagado";
            }
        }

        void cerrarPuerto(object sender, FormClosingEventArgs e)
        {
            try
            {
                if (ArduinoPort.IsOpen) ArduinoPort.Close();
            }
            catch { }
        }

        private void labelFecha_Click(object sender, EventArgs e)
        {

        }

        private void labelServo_Click(object sender, EventArgs e)
        {

        }

        private void lbServoEstado_Click(object sender, EventArgs e)
        {

        }

        private void btnServo_Click_1(object sender, EventArgs e)
        {

        }
    }
}



