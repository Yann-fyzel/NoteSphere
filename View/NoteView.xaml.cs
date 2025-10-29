using NoteSphere.Models;
using NoteSphere.ViewModel;

namespace NoteSphere.View;



[QueryProperty(nameof(notes), "note")]
public partial class NoteView : ContentPage
{
	private Notes _myNotes;

	internal Notes notes
	{
		get => _myNotes;
		set
		{
			if (_myNotes != value)
			{
				_myNotes = value;
				OnPropertyChanged();
				OnPropertyChanged(nameof(Notes));
			}
		}
	}
	public NoteView()
	{
		InitializeComponent();
        _myNotes = new Notes();
        BindingContext = new NotesViewModel();

    }
    internal NoteView(Notes notes)
	{
		InitializeComponent();
		_myNotes = notes;
		NotesViewModel notesView;
		if(notes == null)
		{
			notesView = new NotesViewModel();
		}else {
			notesView = new NotesViewModel(notes);
		}
		BindingContext = notesView;
	}
}
