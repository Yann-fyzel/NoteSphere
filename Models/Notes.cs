using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoteSphere.Models
{
    internal class Notes : ObservableObject
    {
        private readonly string path = FileSystem.AppDataDirectory;
        private readonly bool _isSecureFile;
        private string _filename;
        private string _titre;
        private string _contenu;
        private DateTime _date; 

        public string Path_File
        {
            get => path;
        }
        public string Filename
        {
            get => _filename;
            set => SetProperty(ref _filename, value);
        }
        public string Titre
        {
            get => _titre;
            set => SetProperty(ref _titre, value);
        }

        public string Contenu
        {
            get => _contenu;
            set => SetProperty(ref _contenu, value);
        }

        public DateTime Date
        {
            get => _date;
            set => SetProperty(ref _date, value);
        }
        public bool Secure
        {
            get => _isSecureFile;
        }

        public Notes( string filename)
        {
            if (File.Exists(filename))
            {
                _titre = Path.GetFileName(filename);
                _filename = filename;
                _contenu = string.Join(Environment.NewLine,File.ReadLines(filename).Take(3));
                _date = File.GetLastAccessTime(filename);
                _isSecureFile = (Path.GetExtension(filename) == "sf2y1");
            }
            else
            {
                _titre = "Untitled";
                _filename = Path.Combine(path, _titre);
                _contenu = string.Empty;
                _date = DateTime.Now;
                _isSecureFile = false;
            }
        }

        public Notes()
        {
            _titre = "Untitled";
            _filename = Path.Combine(path, _titre);
            _contenu = string.Empty;
            _isSecureFile = false;
        }
    }
}
