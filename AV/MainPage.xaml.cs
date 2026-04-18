namespace AV;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void TemperaturaInicialSlider_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        double valor = e.NewValue;
        TemperaturaInicialEntry.Text = valor.ToString("F");
    }
    private void ConverterCelsiusButton_Clicked(object sender, EventArgs e)
    {
        double temperaturaInicial = Convert.ToDouble(TemperaturaInicialEntry.Text);
        double resultado = (temperaturaInicial - 32) * 5 / 9;
        TemperaturaConvertidaLabel.Text = resultado.ToString("F");
        // se for quente
        if (resultado > 26){
            ClimaImagem.Source = "sunny.png";
        } else if (resultado > 10)
        // se estiver ameno
        {
            ClimaImagem.Source = "cloud.png";
        }
        else
        // se estiver frio
        {
            ClimaImagem.Source = "ice.png";
        }

    }
    private void ConverterFahrenheitButton_Clicked(object sender, EventArgs e)
    {
        double temperaturaInicial = Convert.ToDouble(TemperaturaInicialEntry.Text);
        double resultado = (temperaturaInicial * 9 / 5) + 32;
        TemperaturaConvertidaLabel.Text = temperaturaInicial.ToString("C");
        // se for quente
        if (resultado > 78)
        {
            ClimaImagem.Source = "sunny.png";
        }
        else if (resultado > 64)
        // se estiver ameno
        {
            ClimaImagem.Source = "cloud.png";
        }
        else
        // se estiver frio
        {
            ClimaImagem.Source = "ice.png";
        }
    }
}
