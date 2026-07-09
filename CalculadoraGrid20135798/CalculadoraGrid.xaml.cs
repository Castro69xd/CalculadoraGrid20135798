namespace CalculadoraGrid20135798
{
    public partial class CalculadoraGrid : ContentPage
    {
        double numeroActual = 0;
        double numeroAnterior = 0;
        string operadorActual = "";
        bool nuevoNumero = true;

        public CalculadoraGrid()
        {
            InitializeComponent();
        }

        private void Numero_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            string valor = boton.Text;

            if (nuevoNumero)
            {
                ResultLabel.Text = valor == "." ? "0." : valor;
                nuevoNumero = false;
            }
            else
            {
                if (valor == "." && ResultLabel.Text.Contains('.'))
                    return;

                ResultLabel.Text += valor;
            }
        }

        private void Operador_Clicked(object sender, EventArgs e)
        {
            var boton = (Button)sender;
            numeroAnterior = double.Parse(ResultLabel.Text);
            operadorActual = boton.Text;
            nuevoNumero = true;
        }

        private void Igual_Clicked(object sender, EventArgs e)
        {
            numeroActual = double.Parse(ResultLabel.Text);
            double resultado = 0;

            switch (operadorActual)
            {
                case "+":
                    resultado = numeroAnterior + numeroActual;
                    break;
                case "-":
                    resultado = numeroAnterior - numeroActual;
                    break;
                case "*":
                    resultado = numeroAnterior * numeroActual;
                    break;
                case "/":
                    resultado = numeroActual != 0 ? numeroAnterior / numeroActual : 0;
                    break;
            }

            ResultLabel.Text = resultado.ToString();
            nuevoNumero = true;
        }
    }
}