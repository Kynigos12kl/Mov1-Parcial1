namespace Parcial1.Pages;

public partial class AddNewContactPage : ContentPage
{
	public AddNewContactPage()
	{
		InitializeComponent();
	}

    private async void OnCanceledClicked(object sender, EventArgs e)
    {
		await Shell.Current.GoToAsync("..");
    }
}