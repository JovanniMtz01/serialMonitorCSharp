using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace p5_SerialVisual
{//segundo cambio 3/
    public partial class Form1 : Form//inicia la definicion de la clase
    {
        public Form1() // constructor
        {
            InitializeComponent();
           
            CheckForIllegalCrossThreadCalls = false;

            string[] puertos = SerialPort.GetPortNames();
            comboBox1.Items.AddRange(puertos);

            
            button1.Enabled = false;


        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cadena = textBox1.Text;
            cadena += "\0";
            serialPort1.Write(cadena);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (serialPort1.IsOpen)
                serialPort1.Close();
        }

        private void serialPort1_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string cadena = serialPort1.ReadExisting();
            textBox2.Text = cadena;
        }

        private void BtnConneted_Click(object sender, EventArgs e)
        {
            try
            {

                if (!serialPort1.IsOpen)
                {
                    serialPort1.Open();
                    if (serialPort1.IsOpen)
                    {
                        BtnConneted.Text = "Conectado";
                        BtnConneted.ForeColor = Color.Green;
                        button1.Enabled = true;

                    }

                }
                else {
                    
                        serialPort1.Close();
                    BtnConneted.Text = "Desnectado";
                    BtnConneted.ForeColor = Color.Red;
                    button1.Enabled = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir el puerto serial, posiblemente esta  otro programa: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string puerto = comboBox1.SelectedItem.ToString();
            serialPort1.PortName = puerto; // Ejemplo: "COM7"
            serialPort1.BaudRate = 115200;   // Debe coincidir con el NodeMCU
            serialPort1.Encoding = System.Text.Encoding.UTF8;


        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Si la tecla presionada es Enter
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true; // evita que se inserte el salto de línea en el TextBox

                // Llamar a la función que quieras
                button1_Click(sender, e);   // ejemplo: reutilizar el botón de enviar

                // O puedes llamar a otra función propia
                // EnviarCadena();
            }
        }

    }
}
