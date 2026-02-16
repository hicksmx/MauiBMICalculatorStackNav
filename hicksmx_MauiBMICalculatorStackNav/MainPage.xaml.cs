namespace hicksmx_MyFirstMauiApp
{
    public partial class MainPage : ContentPage
    {
        // Defaults
        double weight = 90; // lbs
        double height = 50; // inches
        string gender = "Unknown"; // "Male" or "Female"

        public MainPage()
        {
            InitializeComponent();

            WeightSlider.Value = weight;
            HeightSlider.Value = height;
            WeightLabel.Text = $"{(int)weight} lbs";
            HeightLabel.Text = $"{(int)height} in";

            UpdateGenderSelectionVisuals();
        }

        private void OnWeightChanged(object sender, ValueChangedEventArgs e)
        {
            weight = e.NewValue;
            WeightLabel.Text = $"{(int)weight} lbs";
        }

        private void OnHeightChanged(object sender, ValueChangedEventArgs e)
        {
            height = e.NewValue;
            HeightLabel.Text = $"{(int)height} in";
        }

        private void OnMaleTapped(object sender, EventArgs e)
        {
            gender = "Male";
            UpdateGenderSelectionVisuals();
        }

        private void OnFemaleTapped(object sender, EventArgs e)
        {
            gender = "Female";
            UpdateGenderSelectionVisuals();
        }

        private void UpdateGenderSelectionVisuals()
        {
            if (gender == "Male")
            {
                MaleFrame.BackgroundColor = Colors.LightBlue;
                FemaleFrame.BackgroundColor = Colors.Transparent;
            }
            else if (gender == "Female")
            {
                FemaleFrame.BackgroundColor = Colors.LightPink;
                MaleFrame.BackgroundColor = Colors.Transparent;
            }
            else
            {
                MaleFrame.BackgroundColor = Colors.Transparent;
                FemaleFrame.BackgroundColor = Colors.Transparent;
            }
        }

        private async void OnCalculateClicked(object sender, EventArgs e)
        {
            ValidationLabel.IsVisible = false;

            if (height <= 0 || weight <= 0)
            {
                ValidationLabel.Text = "Please enter non-zero weight and height.";
                ValidationLabel.IsVisible = true;
                return;
            }

            if (gender == "Unknown")
            {
                ValidationLabel.Text = "Please select a gender.";
                ValidationLabel.IsVisible = true;
                return;
            }

            // Calculate BMI: BMI = (weight in kg) / (height in m)^2
            // Convert: lbs to kg = lbs * 0.453592, inches to meters = inches * 0.0254
            double weightKg = weight * 0.453592;
            double heightM = height * 0.0254;
            double bmi = weightKg / (heightM * heightM);

            // Navigate to ResultPage with parameters
            await Navigation.PushAsync(new ResultPage(bmi, gender));
        }
    }
}
