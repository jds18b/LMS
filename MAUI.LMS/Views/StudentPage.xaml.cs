namespace MAUI.LMS.Views;

public partial class StudentPage : ContentPage
{
	public StudentPage()
	{
		InitializeComponent();
	}

    private void ReturnToMenuClicked(object sender, EventArgs e)
    {
        AppShell.Current.GoToAsync("//MainPage");
    }
}