using System.Text.Json;
using CommunityToolkit.Mvvm.Input;

namespace HealthSupreme.Models
{
    public partial class ProfileViewModel : ViewModel
    {
        public int ID { get; set; }

        //user information
        public enum Gender
        {
            Male,
            Female,
            NonBinary
        }

        string _name;
        public string Name { get { return _name; } set { _name = value; OnPropertyChanged("Name"); } }

        Gender _gender;
        public Gender UserGender { get { return _gender; } set { _gender = value; OnPropertyChanged("Gender"); } }

        double _weight;
        public double Weight { get { return _weight; } set { _weight = value; OnPropertyChanged("Weight"); } }

        int _height; //all in inches, yay math
        public int Height { get { return _height; } set { _height = value; OnPropertyChanged("Height"); } }

        DateTime? _birthdate;
        public DateTime? Birthdate 
        { 
            get 
            { 
                return _birthdate; 
            } 
            set 
            { 
                SetDate(value); 
                OnPropertyChanged("Birthdate"); 
            } 
        }

        string _username;

        public string Username { get { return _username; } set { _username = value; OnPropertyChanged("Username"); } }

        //functionality
        bool _editGender = false;
        public bool EditingGender { get { return _editGender; } set { _editGender = value; OnPropertyChanged("EditGender"); } }

        public ProfileViewModel()
        {
        }

        [RelayCommand]
        public void SetDate(DateTime? date)
        {
            _birthdate = date;
        }

        public void LoadProfile()
        {
            string savedData = Preferences.Default.Get("key", string.Empty);
            if (!string.IsNullOrEmpty(savedData))
            {
                ProfileViewModel loaded = JsonSerializer.Deserialize<ProfileViewModel>(savedData);

                if(loaded != null)
                {
                    //set the data
                    Username = loaded._username;
                    Name = loaded._name;
                    UserGender = loaded._gender;
                    Birthdate = loaded._birthdate;
                    Weight = loaded._weight;
                    Height = loaded._height;
                }
            }
        }

        public void SaveProfile()
        {
            var profile = Utility.ProfileVM;
            string dataStr = JsonSerializer.Serialize(profile);
            Preferences.Default.Set("key", dataStr);
        }
    }
}