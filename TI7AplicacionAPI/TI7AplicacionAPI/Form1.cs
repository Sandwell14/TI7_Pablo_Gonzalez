//Utilizado Json
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TI7AplicacionAPI
{
    public partial class Form1 : Form
    {
        //Dato alcarar cada vez que quiera hacer un nuevo proyecto tengo que volver a instalar Newtonsoft.Json
        //desde el apartado de proyecto y administrar paquetes de NuGet para la solución
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //Los datos permitidos por el API, no permitia Queztales 
            cmbOrigen.Items.AddRange(new string[] { "USD", "EUR", "MXN", "COP", "ARS", "BRL", "GBP", "JPY", "CAD", "CHF" });
            cmbDestino.Items.AddRange(new string[] { "USD", "EUR", "MXN", "COP", "ARS", "BRL", "GBP", "JPY", "CAD", "CHF" });

            cmbOrigen.SelectedIndex = 0;
            cmbDestino.SelectedIndex = 1;

            DGVDatos.Columns.Clear();
            //Agregando los datos al datagridview
            DGVDatos.Columns.Add("Origen", "Origen");
            DGVDatos.Columns.Add("Destino", "Destino");
            DGVDatos.Columns.Add("Cantidad", "Cantidad");
            DGVDatos.Columns.Add("Resultado", "Resultado");
            DGVDatos.Columns.Add("Tasa", "Tasa");
            DGVDatos.Columns.Add("Fecha", "Fecha");

            DGVDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            //Actualizando la informacion y mostrandola por medio de los label
            lblResultado.Text = "Resultado:";
            lblTasa.Text = "Tasa:";
        }

        private async void btnConvertir_Click(object sender, EventArgs e)
        {
            try
            {
                //Verificando que no existan campos vacios
                if (cmbOrigen.SelectedItem == null || cmbDestino.SelectedItem == null)
                {
                    MessageBox.Show("Seleccione las monedas.");
                    return;
                }

                if (!double.TryParse(txtCantidad.Text, out double cantidad) || cantidad <= 0)
                {
                    MessageBox.Show("Ingrese una cantidad válida.");
                    return;
                }

                string origen = cmbOrigen.SelectedItem.ToString();
                string destino = cmbDestino.SelectedItem.ToString();

                if (origen == destino)
                {
                    MessageBox.Show("Seleccione monedas diferentes.");
                    return;
                }
                //Usando el URL para el API!!!!
                string url = $"https://api.frankfurter.dev/v2/rate/{origen}/{destino}";

                using (HttpClient cliente = new HttpClient())
                {
                    string json = await cliente.GetStringAsync(url);

                    Frankfurter datos = JsonConvert.DeserializeObject<Frankfurter>(json);

                    double resultado = cantidad * datos.rate;

                    lblResultado.Text = "Resultado: " + resultado.ToString("N2") + " " + destino;
                    lblTasa.Text = "Tasa: 1 " + origen + " = " + datos.rate.ToString("N4") + " " + destino;

                    DGVDatos.Rows.Add(
                        origen,
                        destino,
                        cantidad.ToString("N2"),
                        resultado.ToString("N2"),
                        datos.rate.ToString("N4"),
                        datos.date
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar la API: " + ex.Message);
            }
        }


    }
}
