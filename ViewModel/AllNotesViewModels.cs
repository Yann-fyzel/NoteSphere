using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NoteSphere.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NoteSphere.ViewModel
{
    internal class AllNotesViewModels : ObservableObject
    {
        public ObservableCollection<Notes> notes { get; set; }
        private string path = FileSystem.AppDataDirectory;
        public ICommand AddNoteCommand { get; }
        public ICommand RefreshCommand { get; }

        private void LoadNotes()
        {
            notes.Clear();
            string[] result = Directory.GetFiles(path,"*.f2y1");
            foreach(string items in result)
            {
                notes.Add(new Notes(items));
            }
        }

        public AllNotesViewModels()
        {
            notes = new ObservableCollection<Notes>();
            AddNoteCommand = new AsyncRelayCommand(AddNote);
            RefreshCommand = new RelayCommand(LoadNotes);
            LoadNotes();
        }


        private async Task AddNote()
        {
            await Shell.Current.GoToAsync("EditNote");
        }
    }
}
