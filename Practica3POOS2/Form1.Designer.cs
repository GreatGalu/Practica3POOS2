namespace Practica3POOS2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblFigura = new Label();
            cboFigura = new ComboBox();
            lblDato1 = new Label();
            lblDato2 = new Label();
            lblDato3 = new Label();
            txtDato1 = new TextBox();
            txtDato2 = new TextBox();
            txtDato3 = new TextBox();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            lblResultado = new Label();

            // ---- ComboBox Figura ----
            lblFigura.Text = "Selecciona figura:";
            lblFigura.Location = new Point(10, 15);
            lblFigura.Size = new Size(120, 20);

            cboFigura.Location = new Point(140, 12);
            cboFigura.Size = new Size(160, 23);
            cboFigura.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFigura.Items.Add("Círculo");
            cboFigura.Items.Add("Rectángulo");
            cboFigura.Items.Add("Triángulo");
            cboFigura.SelectedIndexChanged += new EventHandler(cboFigura_SelectedIndexChanged);

            // ---- Labels datos ----
            lblDato1.Text = "";
            lblDato1.Location = new Point(10, 55);
            lblDato1.Size = new Size(80, 20);
            lblDato1.Visible = false;

            lblDato2.Text = "";
            lblDato2.Location = new Point(10, 90);
            lblDato2.Size = new Size(80, 20);
            lblDato2.Visible = false;

            lblDato3.Text = "";
            lblDato3.Location = new Point(10, 125);
            lblDato3.Size = new Size(80, 20);
            lblDato3.Visible = false;

            // ---- TextBoxes datos ----
            txtDato1.Location = new Point(100, 52);
            txtDato1.Size = new Size(120, 23);
            txtDato1.Visible = false;

            txtDato2.Location = new Point(100, 87);
            txtDato2.Size = new Size(120, 23);
            txtDato2.Visible = false;

            txtDato3.Location = new Point(100, 122);
            txtDato3.Size = new Size(120, 23);
            txtDato3.Visible = false;

            // ---- Botones ----
            btnCalcular.Text = "Calcular";
            btnCalcular.Location = new Point(10, 165);
            btnCalcular.Size = new Size(90, 30);
            btnCalcular.Click += new EventHandler(btnCalcular_Click);

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(115, 165);
            btnLimpiar.Size = new Size(90, 30);
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);

            // ---- Label Resultado ----
            lblResultado.Text = "Resultado: ";
            lblResultado.Location = new Point(10, 215);
            lblResultado.Size = new Size(400, 25);
            lblResultado.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // ---- Form ----
            this.Text = "Figuras Geométricas - POO";
            this.Size = new Size(420, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(lblFigura);
            this.Controls.Add(cboFigura);
            this.Controls.Add(lblDato1);
            this.Controls.Add(lblDato2);
            this.Controls.Add(lblDato3);
            this.Controls.Add(txtDato1);
            this.Controls.Add(txtDato2);
            this.Controls.Add(txtDato3);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(btnLimpiar);
            this.Controls.Add(lblResultado);
        }

        // Declaración de controles
        private Label lblFigura, lblDato1, lblDato2, lblDato3, lblResultado;
        private ComboBox cboFigura;
        private TextBox txtDato1, txtDato2, txtDato3;
        private Button btnCalcular, btnLimpiar;
    }
}