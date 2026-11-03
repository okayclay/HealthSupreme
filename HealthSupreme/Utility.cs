using HealthSupreme.Models;

namespace HealthSupreme
{
    public class Utility
    {
        //hold all the different view models?
        private static ProfileViewModel profileViewModel = null;
        private static TrainingViewModel trainingViewModel = null;

        public static ProfileViewModel ProfileVM
        {
            get
            {
                if (profileViewModel == null)
                    profileViewModel = new ProfileViewModel();

                return profileViewModel;
            }
        }

        public static TrainingViewModel TrainingVM
        {
            get
            {
                if (trainingViewModel == null)
                    trainingViewModel = new TrainingViewModel();

                return trainingViewModel;
            }
        }
    }
}