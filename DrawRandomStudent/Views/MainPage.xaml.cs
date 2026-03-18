namespace DrawRandomStudent.Views
{

    using DrawRandomStudent.Models;
    using DrawRandomStudent.Services;
    public partial class MainPage : ContentPage
    {
        private readonly DataManager _dataManager;

        public MainPage()
        {
            InitializeComponent();
            _dataManager = new DataManager();
            LoadClasses();
        }

        private void LoadClasses()
        {
            var classes = _dataManager.GetAvailableClasses();
            ClassPicker.ItemsSource = classes;
        }

        private async void OnNewClassClicked(object sender, EventArgs e)
        {
            string className = await DisplayPromptAsync("Nowa klasa", "Podaj nazwę klasy:", "OK", "Anuluj");
            if (!string.IsNullOrWhiteSpace(className))
            {
                _dataManager.CreateClass(className);
                LoadClasses();
            }
        }

        private void OnClassSelected(object sender, EventArgs e)
        {
            if (ClassPicker.SelectedItem != null)
            {
                _dataManager.LoadClass(ClassPicker.SelectedItem.ToString());
                ManageBtn.IsEnabled = true;
                DrawBtn.IsEnabled = true;
            }
        }

        private async void OnManageClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClassListPage(_dataManager));
        }

        private async void OnDrawClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DrawingPage(_dataManager));
        }
    }
}
