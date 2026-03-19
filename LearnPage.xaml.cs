namespace EngageAI_Math;

public partial class LearnPage : ContentPage
{
	public LearnPage()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        QuizResult.Text = "Correct! Distance = 20 meters ✅";
    }
}