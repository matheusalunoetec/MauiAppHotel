namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();
    }

    // A assinatura precisa ser exatamente "async void" + "object sender, EventArgs e"
    private async void OnVisualizarSobreClicked(object sender, EventArgs e)
    {
        // Como as duas telas estão na pasta Views, chamamos apenas "new Sobre()"
        await Navigation.PushAsync(new Sobre());
    }
}