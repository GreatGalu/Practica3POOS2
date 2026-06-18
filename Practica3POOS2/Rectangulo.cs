using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practica3POOS2
{
    public class Rectangulo
    {
        public double Base { get; set; }
        public double Altura { get; set; }

        public Rectangulo(double base_, double altura)
        {
            Base = base_;
            Altura = altura;
        }

        public double CalcularArea()
        {
            return Base * Altura;
        }

        public double CalcularPerimetro()
        {
            return 2 * (Base + Altura);
        }

        public void MostrarNombre()
        {
            MessageBox.Show("Figura: Rectángulo");
        }
    }
}