namespace Practica3POOS2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Cuando cambia la figura seleccionada, mostramos u ocultamos campos
        private void cboFigura_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Ocultamos todos primero
            lblDato1.Visible = false;
            lblDato2.Visible = false;
            lblDato3.Visible = false;
            txtDato1.Visible = false;
            txtDato2.Visible = false;
            txtDato3.Visible = false;

            switch (cboFigura.SelectedIndex)
            {
                case 0: // Círculo
                    lblDato1.Text = "Radio:";
                    lblDato1.Visible = true;
                    txtDato1.Visible = true;
                    break;

                case 1: // Rectángulo
                    lblDato1.Text = "Base:";
                    lblDato2.Text = "Altura:";
                    lblDato1.Visible = true;
                    lblDato2.Visible = true;
                    txtDato1.Visible = true;
                    txtDato2.Visible = true;
                    break;

                case 2: // Triángulo
                    lblDato1.Text = "Lado A:";
                    lblDato2.Text = "Lado B:";
                    lblDato3.Text = "Lado C:";
                    lblDato1.Visible = true;
                    lblDato2.Visible = true;
                    lblDato3.Visible = true;
                    txtDato1.Visible = true;
                    txtDato2.Visible = true;
                    txtDato3.Visible = true;
                    break;
            }

            lblResultado.Text = "Resultado: ";
        }

        // Botón Calcular
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (cboFigura.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona una figura.");
                return;
            }

            double area = 0;
            double perimetro = 0;

            switch (cboFigura.SelectedIndex)
            {
                case 0: // Círculo
                    if (string.IsNullOrEmpty(txtDato1.Text)) { MessageBox.Show("Ingresa el radio."); return; }
                    Circulo circulo = new Circulo(double.Parse(txtDato1.Text));
                    circulo.MostrarNombre(); // Método void
                    area = circulo.CalcularArea();
                    perimetro = circulo.CalcularPerimetro();
                    break;

                case 1: // Rectángulo
                    if (string.IsNullOrEmpty(txtDato1.Text) || string.IsNullOrEmpty(txtDato2.Text)) { MessageBox.Show("Ingresa base y altura."); return; }
                    Rectangulo rectangulo = new Rectangulo(double.Parse(txtDato1.Text), double.Parse(txtDato2.Text));
                    rectangulo.MostrarNombre(); // Método void
                    area = rectangulo.CalcularArea();
                    perimetro = rectangulo.CalcularPerimetro();
                    break;

                case 2: // Triángulo
                    if (string.IsNullOrEmpty(txtDato1.Text) || string.IsNullOrEmpty(txtDato2.Text) || string.IsNullOrEmpty(txtDato3.Text)) { MessageBox.Show("Ingresa los 3 lados."); return; }
                    Triangulo triangulo = new Triangulo(double.Parse(txtDato1.Text), double.Parse(txtDato2.Text), double.Parse(txtDato3.Text));
                    triangulo.MostrarNombre(); // Método void
                    area = triangulo.CalcularArea();
                    perimetro = triangulo.CalcularPerimetro();
                    break;
            }

            lblResultado.Text = $"Área: {Math.Round(area, 2)}  |  Perímetro: {Math.Round(perimetro, 2)}";
        }

        // Botón Limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            cboFigura.SelectedIndex = -1;
            txtDato1.Clear();
            txtDato2.Clear();
            txtDato3.Clear();
            lblResultado.Text = "Resultado: ";

            lblDato1.Visible = false;
            lblDato2.Visible = false;
            lblDato3.Visible = false;
            txtDato1.Visible = false;
            txtDato2.Visible = false;
            txtDato3.Visible = false;
        }
    }
}