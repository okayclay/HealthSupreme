namespace HealthSupreme;

public partial class Profile : ContentPage
{
    Models.ProfileViewModel vm;

	public Profile()
	{
		InitializeComponent();
	}

    private void ContentPage_Loaded(object sender, EventArgs e)
    {
        vm = Utility.ProfileVM;
        this.BindingContext = vm;

		SetLimits();
        vm.LoadProfile();
    }

	private void SetLimits()
	{
		int maxYear = DateTime.Today.Year - 100;
		int minYear = DateTime.Today.Year - 18;

		datePicker.MinimumDate = new DateTime(maxYear, DateTime.Today.Month, DateTime.Today.Day);
        datePicker.MaximumDate = new DateTime(minYear, DateTime.Today.Month, DateTime.Today.Day);
    }

    private void Entry_Focused(object sender, FocusEventArgs e)
    {
		datePicker.IsVisible = true;
        birthdateTxt.Unfocus();
    }

    private void datePicker_OkButtonClicked(object sender, EventArgs e)
    {
        if (sender != null && sender == datePicker)
        {
            vm.Birthdate = datePicker.SelectedDate;
        }
        
        datePicker_CancelButtonClicked(null, null);   //to close
    }

    private void datePicker_CancelButtonClicked(object sender, EventArgs e)
    {
        datePicker.IsVisible = false;
    }

    private void ContentPage_Disappearing(object sender, EventArgs e)
    {
        Utility.ProfileVM.SaveProfile();
    }
}