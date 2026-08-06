using Library.LMS.Services;
using MAUI.LMS.ViewModels;
namespace MAUI.LMS.Views;

[QueryProperty(nameof(CourseId), "courseId")]
public partial class TeacherCourseView : ContentPage
{
	public TeacherCourseView()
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

    private void OnModulesClicked(object sender, EventArgs e)
    {
        (BindingContext as CourseDetailViewModel).IsModulesSelected = true;
        (BindingContext as CourseDetailViewModel).RefreshActivePage();
    }

    private void OnRosterClicked(object sender, EventArgs e)
    {
        (BindingContext as CourseDetailViewModel).IsModulesSelected = false;
        (BindingContext as CourseDetailViewModel).RefreshActivePage();
    }

    private void OnBackClicked(object sender, EventArgs e)
    {
        AppShell.Current.GoToAsync("//TeacherPage");
    }

    private void RefreshList(object sender, EventArgs e)
    {
        (BindingContext as CourseDetailViewModel).RefreshRoster();
    }

    private void OnEnrollClicked(object sender, EventArgs e)
    {
        AppShell.Current.GoToAsync($"//EnrollStudent?courseId={CourseId}");
    }

    private void Entry_Completed(object sender, EventArgs e)
    {
        if(sender is Entry entry && entry.BindingContext is ContentViewModel vm)
        {
            if(vm.FinishEdit.CanExecute(null))
                vm.FinishEdit.Execute(null);
        }
    }

    private void Entry_Unfocused(object sender, FocusEventArgs e)
    {
        if (sender is Entry entry && entry.BindingContext is ContentViewModel vm)
        {
            if (vm.FinishEdit.CanExecute(null))
                vm.FinishEdit.Execute(null);
        }
    }

    private void OnAddModuleClicked(object sender, EventArgs e)
    {
        (BindingContext as CourseDetailViewModel).AddNewModule();
    }

    private void OnDeleteModuleClicked(object sender, EventArgs e)
    {
        (BindingContext as CourseDetailViewModel).RefreshModules();
    }
}