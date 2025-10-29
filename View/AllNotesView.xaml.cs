using System.Threading.Tasks;

namespace NoteSphere.View;

public partial class AllNotesView : ContentPage
{
    public AllNotesView()
	{
		InitializeComponent();
	}

    private async void myNotesCollections_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Models.Notes notes)
        {
            await Navigation.PushAsync(new NoteView(notes));
            ((CollectionView)sender).SelectedItem = null;
            /*var navigationParameter = new Dictionary<string, object>
            {
                { "note", notes }
            };
            if (navigationParameter != null)
            {
                await Shell.Current.GoToAsync($"EditNote", navigationParameter);
            }*/
        }
    }
}