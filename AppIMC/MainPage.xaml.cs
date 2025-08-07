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
                    classificacao = "Abaixo do peso";
                }
                else if (imc < 24.9)
                {
                    classificacao = "Peso normal";
                }
                else if (imc < 29.9)
                {
                    classificacao = "Sobrepeso";
                }
                else if (imc < 34.9)
                {
                    classificacao = "Obesidade Grau I";
                }
                else if (imc < 39.9)
                {
                    classificacao = "Obesidade Grau II";
                }
                else
                {
                    classificacao = "Obesidade Grau III (mórbida)";
                }

                string mensagem = $"Seu IMC é {imc:F2}.\nClassificação: {classificacao}";

                DisplayAlert("Resultado do IMC", mensagem, "OK");
            }
            catch (Exception ex)
            {
                DisplayAlert("Erro", "Dados errados. Verifique peso e altura informados.", "Fechar");
            }
        }

    }
}
