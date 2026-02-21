namespace BMICalc;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void OnCalculateClicked(object sender, EventArgs e)
    {
        if (!double.TryParse(HeightEntry.Text, out double heightCm) || heightCm <= 0)
        {
            DisplayAlert("Invalid Input", "Please enter a valid height in cm.", "OK");
            return;
        }

        if (!double.TryParse(WeightEntry.Text, out double weightKg) || weightKg <= 0)
        {
            DisplayAlert("Invalid Input", "Please enter a valid weight in kg.", "OK");
            return;
        }

        double heightM = heightCm / 100.0;
        double bmi = weightKg / (heightM * heightM);

        string category;
        Color categoryColor;
        string advice;

        if (bmi < 18.5)
        {
            category = "Underweight";
            categoryColor = Color.FromArgb("#89DCEB");
            advice = "Consider eating more nutrient-rich foods.";
        }
        else if (bmi < 25.0)
        {
            category = "Normal Weight";
            categoryColor = Color.FromArgb("#A6E3A1");
            advice = "Great job! Keep maintaining a healthy lifestyle.";
        }
        else if (bmi < 30.0)
        {
            category = "Overweight";
            categoryColor = Color.FromArgb("#FAB387");
            advice = "Consider more physical activity and a balanced diet.";
        }
        else
        {
            category = "Obese";
            categoryColor = Color.FromArgb("#F38BA8");
            advice = "Please consult a healthcare professional.";
        }

        BmiValueLabel.Text = bmi.ToString("F1");
        CategoryLabel.Text = category;
        CategoryLabel.TextColor = categoryColor;
        CategoryFrame.BackgroundColor = categoryColor.WithAlpha(0.15f);
        CategoryFrame.Stroke = new SolidColorBrush(categoryColor);
        AdviceLabel.Text = advice;
        ResultCard.IsVisible = true;
    }
}