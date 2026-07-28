using System.ComponentModel;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;
using HealthSupreme.Pages;

namespace HealthSupreme.Models
{
    public class Exercise
    {
        public string Name { get; set; }
        public int Repetitions { get; set; }
        public int Sets { get; set; }
        //in pounds
        public double Weight { get; set; }
        //in miles
        public double Distance { get; set; }
        //kinda like speed
        public TimeOnly Time { get; set; }

        public Exercise(string name, double weight = 0, int sets = 4, int repetitions = 4, double distance = 0, TimeOnly time = default)
        {
            Name = name;
            Repetitions = repetitions;
            Sets = sets;
            Weight = weight;
            Distance = distance;
            Time = time;
        }
    }

    public partial class TrainingViewModel : ViewModel
    {
        public ObservableCollection<Exercise> Exercises { get; set; }

        public TrainingViewModel()
        {
            Exercises = new ObservableCollection<Exercise>();
            AddDefaultExercises();
        }

        public void AddDefaultExercises()
        {
            Exercises.Add(new Exercise("Deadlifts", 165, 4, 5));
            Exercises.Add(new Exercise("Squats", 165, 4, 5));
            Exercises.Add(new Exercise("Hip Adduction", 100, 4, 8));
            Exercises.Add(new Exercise("Leg Press", 190, 4, 5));
            Exercises.Add(new Exercise("Hip Abduction", 100, 4, 5));
            Exercises.Add(new Exercise("Standing Calf Raises", 125, 4, 10));
            Exercises.Add(new Exercise("Leg Extensions", 75, 4, 8));
            Exercises.Add(new Exercise("Leg Curls", 65, 4, 8));
            Exercises.Add(new Exercise("Walking Lunges", 20, 4, 16));
            Exercises.Add(new Exercise("Skull Crushers", 20, 4, 8));
            Exercises.Add(new Exercise("Bicep Curls", 30, 4, 8));
            Exercises.Add(new Exercise("Lat Pulldown", 70, 4, 8));
            Exercises.Add(new Exercise("Bent Over Row", 65, 4, 6));
            Exercises.Add(new Exercise("Seated Row", 60, 4, 8));
            Exercises.Add(new Exercise("Bulgarian Split Squat", 10, 4, 8));
            Exercises.Add(new Exercise("Seated Calf Raises", 70, 4, 8));
            Exercises.Add(new Exercise("Tricep Extension", 65, 4, 8));
            Exercises.Add(new Exercise("Superman Curls", 15, 4, 8));
            Exercises.Add(new Exercise("Overhead Press", 35, 4, 8));
            Exercises.Add(new Exercise("Crunches", 0, 4, 12));
            Exercises.Add(new Exercise("Hip Thrusts", 50, 4, 12));
            Exercises.Add(new Exercise("Russian Twists", 0, 4, 12));
            Exercises.Add(new Exercise("Situps", 0, 4, 12));
            Exercises.Add(new Exercise("Leg Raises", 0, 4, 12));
            Exercises.Add(new Exercise("Pull-ups", 0, 4, 5));
            Exercises.Add(new Exercise("Dips", 0, 4, 4));
            Exercises.Add(new Exercise("Run", distance: 3.1, time: new TimeOnly(0, 32, 0)));
            Exercises.Add(new Exercise("Run", distance: 6.2, time: new TimeOnly(1, 06, 0)));
        }

        [RelayCommand]
        async Task SwitchToDetails(string s)
        {
            try
            {
                await Shell.Current.GoToAsync(nameof(TrainingDetails));
            }
            catch (Exception ex)
            {
                Debug.WriteLine(string.Format("Error - TrainingViewModel - SwitchTo\nMessage: {0} - Inner Exception: {1}", ex.Message, ex.InnerException));
            }
        }
    }
}