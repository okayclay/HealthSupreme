namespace HealthSupreme.Pages;
using HealthSupreme.Models;

public partial class TrainingDetails : ContentPage
{
	public TrainingDetails(ViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}