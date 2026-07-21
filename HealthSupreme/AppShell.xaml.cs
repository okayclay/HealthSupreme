namespace HealthSupreme
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Pages.TrainingDetails), typeof(Pages.TrainingDetails));
        }
    }
}