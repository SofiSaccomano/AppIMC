namespace AppIMC
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {
                double peso = Convert.ToDouble(txt_peso.Text);
                double altura = Convert.ToDouble(txt_altura.Text);

                double imc = peso / (altura * altura);

                string classificacao = "";

                if (imc < 18.5)
                {
                    classificacao = "Abaixo do Peso";
                }

                else if (imc < 25)
                {
                    classificacao = "Peso ideal (parabéns)";
                }
                else if (imc < 30)
                {
                    classificacao = "Levemente acima do peso";
                }
                else if (imc < 35)
                {
                    classificacao = "Obesidade Grau I";
                }
                else if (imc < 40)
                {
                    classificacao = "Obesidade Grau II";
                }

                else
                {
                    classificacao = "Obesidade Grau III";
                }
                DisplayAlert("Resultado", $"Seu IMC é {imc:F2}\nClassificação: {classificacao}", "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Erro", "Digite valores válidos para peso e altura.", "Fechar");
            }
        }
    }

}
