using Library.LMS.Models;
using Library.LMS.Services;
using MAUI.LMS.ViewModels;

namespace MAUI.LMS.Views;

[QueryProperty(nameof(CourseId), "courseId")]
public partial class EnrollStudentView : ContentPage
{
	public EnrollStudentView()
	{
        InitializeComponent();
	}

	public int CourseId { get; set; }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        if(CourseId == 0)
        {
            BindingContext = new CourseDetailViewModel();
        }
        else
        {
            var model = CourseServiceProxy.Current.Courses.FirstOrDefault(x => x.Id == CourseId);
            BindingContext = model is null ? new CourseDetailViewModel() : new CourseDetailViewModel(model);
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        AppShell.Current.GoToAsync($"//TeacherCourse?courseId={CourseId}");
    }

    private void OnEnrollClicked(object sender, EventArgs e)
    {
        var student = (BindingContext as CourseDetailViewModel).SelectedStudent;

        if(student is not null)
        {
            CourseServiceProxy.Current.EnrollStudent(CourseId, student.Id);
        }

        AppShell.Current.GoToAsync($"//TeacherCourse?courseId={CourseId}");
    }
}