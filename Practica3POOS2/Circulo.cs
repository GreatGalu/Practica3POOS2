using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica3POOS2
{
    public class Circulo
    {
        public double Radio { get; set; }

        public Circulo(double radio)
        {
            Radio = radio;
        }

        // Método con parámetro que regresa valor
        public double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }

        public double CalcularPerimetro()
        {
            return 2 * Math.PI * Radio;
        }

        // Método vacío (void) que solo muestra un mensaje
        public void MostrarNombre()
        {
            MessageBox.Show("Figura: Círculo");
        }
    }
}