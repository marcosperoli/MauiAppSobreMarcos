using System;

namespace MauiAppSobreMarcos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnCalcularClicked(object sender, EventArgs e)
    {
        if (pkTipoQuarto.SelectedIndex == -1)
        {
            await DisplayAlert("Atenção", "Selecione o tipo de quarto.", "OK");
            return;
        }

        string tipoQuarto = pkTipoQuarto.SelectedItem?.ToString() ?? "Standard";
        int hospedes = (int)stpHospedes.Value;
        DateTime data = dpData.Date;

        decimal valorDiaria = tipoQuarto switch
        {
            "Standard" => 180m,
            "Luxo" => 260m,
            "Master" => 350m,
            _ => 200m
        };

        decimal valorTotal = valorDiaria * hospedes;

        lblResultado.Text =
            $"Reserva em {data:dd/MM/yyyy} para {hospedes} hóspede(s) em quarto {tipoQuarto}." +
            $"{Environment.NewLine}Valor estimado: R$ {valorTotal:N2}";
    }
}
