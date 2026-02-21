using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Contador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //definimos el evento del boton "contar" al hacer clic
        private void btnContar_Click(object sender, EventArgs e)
        {

            //definimos dos variables de tipo entero que almacenaran los valores de vocales y espacios
            int vocales = 0;
            int espacios = 0;

            //creamos una variable llamada Frase y le asignamos el contenido de la caja de texto
            String Frase = txtFrase.Text;

            //convertimos la variable Frase a un arreglo
            char[] frase = Frase.ToCharArray();

            //recorremos los elementos del arreglo usando un ciclo for
            for (int i = 0; i < frase.Length; i++)
            {

                char letra = char.ToLower(frase[i]);

                if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u')
                {
                    vocales++;
                }
                else if (letra == ' ')
                {
                    espacios++;
                }
            }

            //mostramos la informacion en pantalla
            lblVocales.Text = "El numero de vocales es: " + vocales;
            lblEspacios.Text = "El numero de espacios es: " +espacios;
        }
    }
}
