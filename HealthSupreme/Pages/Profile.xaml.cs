namespace HealthSupreme;

public partial class Profile : ContentPage
{
	public Profile()
	{
		InitializeComponent();
	}

    private void ContentPage_Loaded(object sender, EventArgs e)
    {
		this.BindingContext = new Models.ProfileViewModel();
    }
}