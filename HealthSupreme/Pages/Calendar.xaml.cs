using HealthSupreme.Models;
using System.Windows.Input;

namespace HealthSupreme;

public partial class Calendar
{
	private DateTime _bufferDate;
	public static readonly BindableProperty WeeksProperty = BindableProperty.Create(nameof(Weeks), typeof(ObservableDictionary<int, List<CalendarModel>>), typeof(Calendar));

	public static readonly BindableProperty SelectedDateProperty = BindableProperty.Create(
		nameof(SelectedDate), typeof(DateTime), typeof(Calendar), DateTime.Now, BindingMode.TwoWay, propertyChanged: SelectedDatePropertyChanged);

	public static readonly BindableProperty SelectedDateCommandProperty = BindableProperty.Create(
		nameof(SelectedDateCommand), typeof(ICommand), typeof(Calendar));

	//Commands
	public ICommand SelectedDateCommand
	{
		get => (ICommand)GetValue(SelectedDateCommandProperty);
		set => SetValue(SelectedDateCommandProperty, value);
	}

	public ICommand CurrentDateCommand => new Command<CalendarModel>((currentDate) =>
	{
		_bufferDate = currentDate.Date;
		SelectedDate = currentDate.Date;
		SelectedDateCommand?.Execute(currentDate.Date);
	});

	public ICommand NextMonthCommand => new Command(() =>
	{
		_bufferDate = _bufferDate.AddMonths(1);
		BindDates(_bufferDate);
	});

	public ICommand PreviousMonthCommand => new Command (() =>
	{
		_bufferDate = _bufferDate.AddMonths(-1);
		BindDates(_bufferDate);
	})

	public Calendar()
	{
		InitializeComponent();
		BindingContext = this;
	}

	public ObservableDictionary<int, List<CalendarModel>> Weeks
	{
		get => (ObservableDictionary<int, List<CalendarModel>>)GetValue(WeeksProperty);
		set => SetValue(WeeksProperty, value);
	}

	public DateTime SelectedDate
	{
		get => (DateTime)GetValue(SelectedDateProperty);
		set => SetValue(SelectedDateProperty, value);
	}

	private static void SelectedDatePropertyChanged(BindableObject bindable, object oldValue, object newValue)
	{
		var controls = (Calendar)bindable;
		if(newValue != null)
		{
			var newDate = (DateTime)newValue;
			if(controls._bufferDate.Month == newDate.Month && controls._bufferDate.Year == newDate.Year)
			{
				var curDate = controls.Weeks.FirstOrDefault(f => f.Value.FirstOrDefault(x => x.Date == newDate.Date) != null).Value.FirstOrDefault(f => f.Date == newDate.Date);
				if(curDate != null)
				{
					controls.Weeks.ToList().ForEach(x => x.Value.ToList().ForEach(y => y.IsCurrentDate = false));   //reset everything
					curDate.IsCurrentDate = true;
				}
            }
			else
			{
				controls.BindDates(newDate);
			}
		}
	}

	public void BindDates(DateTime date)
	{
		SetWeeks(date);
		var chosenDate = Weeks.SelectMany(x => x.Value).FirstOrDefault(f => f.Date.Date == date.Date);
		if(chosenDate != null)
		{
			chosenDate.IsCurrentDate = true;
			_bufferDate = chosenDate.Date;
			SelectedDate = chosenDate.Date;
		}
	}

	private void SetWeeks(DateTime date)
	{
		DateTime firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
		int daysInMonth = DateTime.DaysInMonth(date.Year, date.Month);
		int weekNumber = 1;

		if(Weeks is null)
		{
			Weeks = new ObservableDictionary<int, List<CalendarModel>>();
		}
		else
		{
			Weeks.Clear();
		}

        // Add days from previous month to first week
        for (int i = 0; i < (int)firstDayOfMonth.DayOfWeek; i++)
		{
			DateTime firstDate = firstDayOfMonth.AddDays(-((int)firstDayOfMonth.DayOfWeek - i));
			if(!Weeks.ContainsKey(weekNumber))
			{
				Weeks.Add(weekNumber, new List<CalendarModel>());
			}
			Weeks[weekNumber].Add(new CalendarModel { Date = firstDate });
		}

        // Add days from current month
		for(int day = 1; day <= daysInMonth; day++)
		{
			DateTime dateInMonth = new DateTime(date.Year, date.Month, day);
			if(dateInMonth.DayOfWeek == DayOfWeek.Sunday && day != 1)
			{
				weekNumber++;
			}

			if(!Weeks.ContainsKey(weekNumber))
			{
				Weeks.Add(weekNumber, new List<CalendarModel>());
			}
			Weeks[weekNumber].Add(new CalendarModel { Date = dateInMonth });
		}

		// Add days from next month to last week
		DateTime lastDayOfMonth = new DateTime(date.Year, date.Month, daysInMonth);
		for(int i = 1; i <= 6 - (int)lastDayOfMonth.DayOfWeek; i++)
		{
			DateTime lastDate = lastDayOfMonth.AddDays(i);
			if(!Weeks.ContainsKey(weekNumber))
			{
				Weeks.Add(weekNumber, new List<CalendarModel>());
			}
			Weeks[weekNumber].Add(new CalendarModel { Date = lastDate });
		}
    }
}