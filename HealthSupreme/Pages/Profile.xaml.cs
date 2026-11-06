using Syncfusion.Maui.Picker;
using System.Collections.ObjectModel;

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

		SetDateLimits();
        SetHeightLimits();
        vm.LoadProfile();
    }

    private void ContentPage_Disappearing(object sender, EventArgs e)
    {
        Utility.ProfileVM.SaveProfile();
    }

    private void SetDateLimits()
	{
		int maxYear = DateTime.Today.Year - 100;
		int minYear = DateTime.Today.Year - 18;

		datePicker.MinimumDate = new DateTime(maxYear, DateTime.Today.Month, DateTime.Today.Day);
        datePicker.MaximumDate = new DateTime(minYear, DateTime.Today.Month, DateTime.Today.Day);
    }

    private void SetHeightLimits()
    {
        ObservableCollection<string> footOptions = new ObservableCollection<string>();
        footOptions.Add("4");
        footOptions.Add("5");
        footOptions.Add("6");
        footOptions.Add("7");
        PickerColumn footColumn = new PickerColumn()
        {
            HeaderText = "Select Feet",
            ItemsSource = footOptions,
            SelectedIndex = 1,
        };

        ObservableCollection<string> inchOptions = new ObservableCollection<string>();
        inchOptions.Add("0");
        inchOptions.Add("1");
        inchOptions.Add("2");
        inchOptions.Add("3");
        inchOptions.Add("4");
        inchOptions.Add("5");
        inchOptions.Add("6");
        inchOptions.Add("7");
        inchOptions.Add("8");
        inchOptions.Add("9");
        inchOptions.Add("10");
        inchOptions.Add("11");
        PickerColumn inchColumn = new PickerColumn()
        {
            HeaderText = "Select inches",
            ItemsSource = inchOptions,
            SelectedIndex = 1,
        };
 
        this.heightPicker.Columns.Add(footColumn);
        this.heightPicker.Columns.Add(inchColumn);
    }

    private void birthdate_Focused(object sender, FocusEventArgs e)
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

    private void heightPicker_OkButtonClicked(object sender, EventArgs e)
    {
        if (sender != null && sender == heightPicker)
        {
            CalculateHeight();
        }

        heightPicker_CancelButtonClicked(null, null);   //to close
    }

    private void heightPicker_CancelButtonClicked(object sender, EventArgs e)
    {
        heightPicker.IsVisible = false;
    }

    private void height_Focused(object sender, FocusEventArgs e)
    {
        heightPicker.IsVisible = true;
        heightTxt.Unfocus();
    }

    private void CalculateHeight()
    {
        if(int.TryParse(heightPicker.Columns[0].SelectedItem.ToString(), out int num1) && int.TryParse(heightPicker.Columns[1].SelectedItem.ToString(), out int num2) )
        {
            //convert feet to inches
            vm.Height = (num1 * 12) + num2;
        }
    }
}