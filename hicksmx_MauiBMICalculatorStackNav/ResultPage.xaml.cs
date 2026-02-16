namespace hicksmx_MyFirstMauiApp
{
    public partial class ResultPage : ContentPage
    {
        double bmi;
        string gender;
        string category = "-";

        public ResultPage(double bmiValue, string genderValue)
        {
            InitializeComponent();
            bmi = bmiValue;
            gender = genderValue;

            BmiLabel.Text = $"BMI: {bmi:F1}";
            category = GetCategory(bmi, gender);
            CategoryLabel.Text = $"Category: {category}";
        }

        private string GetCategory(double bmi, string gender)
        {
            // Example gender-based categories (simple variant):
            // Male: Underweight < 20, Normal 20-24.9, Overweight 25-29.9, Obese >=30
            // Female: Underweight < 19, Normal 19-24.9, Overweight 25-29.9, Obese >=30
            if (gender == "Male")
            {
                if (bmi < 20) return "Underweight";
                if (bmi < 25) return "Normal";
                if (bmi < 30) return "Overweight";
                return "Obese";
            }
            else
            {
                if (bmi < 19) return "Underweight";
                if (bmi < 25) return "Normal";
                if (bmi < 30) return "Overweight";
                return "Obese";
            }
        }

        private async void OnToRecommendationsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RecommendationsPage(category, gender));
        }

        private async void OnBackToInputClicked(object sender, EventArgs e)
        {
            // Pop back to input (MainPage)
            await Navigation.PopAsync();
        }
    }
}
