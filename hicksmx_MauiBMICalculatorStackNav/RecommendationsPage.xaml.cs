namespace hicksmx_MyFirstMauiApp
{
    public partial class RecommendationsPage : ContentPage
    {
        string category;
        string gender;

        public RecommendationsPage(string categoryValue, string genderValue)
        {
            InitializeComponent();
            category = categoryValue;
            gender = genderValue;

            RecommendationsLabel.Text = GenerateRecommendations(category, gender);
        }

        private string GenerateRecommendations(string category, string gender)
        {
            // Provide simple personalized recommendations based on category and gender
            if (category == "Underweight")
            {
                return gender == "Male"
                    ? "Underweight (male): Consider a calorie-dense diet, strength training, and consult a healthcare provider."
                    : "Underweight (female): Focus on nutrient-rich meals, strength training, and consult a healthcare provider.";
            }
            else if (category == "Normal")
            {
                return gender == "Male"
                    ? "Normal (male): Maintain a balanced diet, regular exercise, and monitor weight occasionally."
                    : "Normal (female): Maintain a balanced diet, regular exercise, and monitor weight occasionally.";
            }
            else if (category == "Overweight")
            {
                return gender == "Male"
                    ? "Overweight (male): Increase cardiovascular workouts, reduce calorie intake, and aim for gradual weight loss."
                    : "Overweight (female): Increase cardiovascular workouts, reduce calorie intake, and aim for gradual weight loss.";
            }
            else if (category == "Obese")
            {
                return gender == "Male"
                    ? "Obese (male): Seek medical advice, adopt structured diet and exercise plan, consider behavioral support."
                    : "Obese (female): Seek medical advice, adopt structured diet and exercise plan, consider behavioral support.";
            }

            return "No recommendations available.";
        }

        private async void OnBackToResultClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnBackToInputClicked(object sender, EventArgs e)
        {
            // Pop twice to return to MainPage (input)
            await Navigation.PopAsync();
            await Navigation.PopAsync();
        }
    }
}
