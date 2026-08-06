using Library.LMS.Models;
using Library.LMS.Services;
using MAUI.LMS.ViewModels;

namespace MAUI.LMS.Views;

[QueryProperty(nameof(CourseId), "courseId")]
public partial class EditCoursePage : ContentPage
{
    public int CourseId { get; set; }

    public Course? courseBackup { get; set; }
    public EditCoursePage()
    {
        InitializeComponent();
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        if (CourseId == 0)
        {
            BindingContext = new CourseViewModel();
        }
        else
        {
            var model = CourseServiceProxy.Current.Courses.FirstOrDefault(x => x.Id == CourseId);
            // Back up the initial state of the course
            courseBackup = model is null ? new() : new(model);
            BindingContext = model is null ? new CourseViewModel() : new CourseViewModel(model);
        }
    }

    private void ConfirmClicked(object sender, EventArgs e)
    {
        var course = (BindingContext as CourseViewModel);
        CourseServiceProxy.Current.AddOrUpdate(course.Model);
        if (course is not null)
        {
            Shell.Current.GoToAsync("//TeacherPage");
        }
    }

    private void CancelClicked(object sender, EventArgs e)
    {
        // Roll back any changes
        if(courseBackup?.Id != 0)
        {
            CourseServiceProxy.Current.AddOrUpdate(courseBackup);
        }
        Shell.Current.GoToAsync("//TeacherPage");
    }

    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;
        string asNumeric = new([.. e.NewTextValue.Where(Char.IsDigit)]);
        if (asNumeric != e.NewTextValue)
        {
            entry.Text = asNumeric;
        }
    }
}