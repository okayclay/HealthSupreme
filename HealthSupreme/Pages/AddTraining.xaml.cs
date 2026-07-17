namespace HealthSupreme;

public partial class AddTraining : ContentPage
{
	public AddTraining()
	{
		InitializeComponent();
	}

    private void ContentPage_Loaded(object sender, EventArgs e)
    {
		this.BindingContext = new Models.TrainingViewModel();
    }
}