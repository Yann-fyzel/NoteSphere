using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace NoteSphere.ViewModel
{
    internal class NotesViewModel : ObservableObject
    {
        private Models.Notes _note;
        private string _titre;
        private readonly string _extension;
        private bool _isSaved;
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ShareCommand { get; }
        public ICommand EncryptCommand { get; }
        public string Titre
        {
            get => _titre;
            set
            {
                if (value != _titre && !string.IsNullOrWhiteSpace(value))
                {
                    SetProperty(ref _titre,value);
                }
            }
        }

        public string Contenu
        {
            get => _note.Contenu;
            set
            {
                if (value != _note.Contenu && !string.IsNullOrWhiteSpace(value))
                {
                    _note.Contenu = value;
                }
            }
        }

        public string Extension
        {
            get => _extension;
        }

        public DateTime Date
        {
            get => _note.Date;
        }

        public NotesViewModel()
        {
            this._note = new Models.Notes();
            this._extension = string.Empty;
            this._titre = this._note.Titre;
            this._isSaved = false;
            SaveCommand = new AsyncRelayCommand(Save);
            DeleteCommand = new AsyncRelayCommand(Delete);
            EncryptCommand = new AsyncRelayCommand(Encrypt);
            ShareCommand = new RelayCommand(ShareText);
        }

        public NotesViewModel(Models.Notes notes)
        {
            this._note = notes;
            this._titre = this._note.Titre;
            this._extension = Path.GetExtension(notes.Filename);
            this._isSaved = true;
            SaveCommand = new AsyncRelayCommand(Save);
            DeleteCommand = new AsyncRelayCommand(Delete);
            EncryptCommand = new AsyncRelayCommand(Encrypt);
            ShareCommand = new RelayCommand(ShareText);
        }



        private async Task Save()
        {
            if (_isSaved)
            {
                await File.WriteAllTextAsync(this._note.Filename, this._note.Contenu);
            }
            else
            {
                string result = await Shell.Current.DisplayPromptAsync("Creation de fichier", "Veuillez entrer un titre comme nom de votre fichier", "OK", "Cancel", placeholder: "Notes");

                // Aucun titre envoyé par l'utilisateur 
                if (string.IsNullOrEmpty(result))
                {
                    await Shell.Current.DisplayAlert("Erreur", "Creation du fichier annule.\t Veuillez recommencer", "OK");
                }
                // Un titre est envoyé
                else
                {
                    // le fichier avec le meme titre dans le repertoire de l'app existe déjà
                    // Penser a mettre une surcharge(logique) pour écraser le contenu du fichier avec celui de l'actuel

                    if (File.Exists(Path.Combine(this._note.Path_File, result, ".f2y1")))
                    {
                        await Shell.Current.DisplayAlert("Fichier existant", "Veuillez recommencer avec un nom de fichier different", "OK");
                    }
                    // Le fichier avec le titre mentionne n'existe pas (on le crée)
                    else
                    {
                        string destination = Path.Combine(this._note.Path_File, result+".f2y1");
                        await File.WriteAllTextAsync(destination, this._note.Contenu);
                        _isSaved = true;
                        _note = new Models.Notes(destination);
                        this.Titre = this._note.Titre;
                    }
                }
            }
        }


        private async Task Delete()
        {
            if (File.Exists(this._note.Filename))
            {
                File.Delete(this._note.Filename);
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                await Shell.Current.DisplayAlert("Operation Annulée", "Cause : \tFichier introuvable\nLe fichier mentionne n'a pas pu être trouve dans le repertoire indique", "OK");
                await Shell.Current.GoToAsync("..");
            }
        }


        private async Task<string> Encrypt()
        {
            if (this._note.Secure)
            {
                // Contenu sécurisé
                if(await Shell.Current.DisplayAlert("Demande", "Voulez-vous désactiver la sécurité sur ce fichier ?", "Yes", "No"))
                {
                    // Logique pour désactiver la sécurité sur le fichier
                }
                else
                {
                    // On maintient la sécurité telle qu'elle est
                }
                return string.Empty;
            }
            else
            {
                string result = await Shell.Current.DisplayPromptAsync("Données Requises", "Veuillez saisir un mot de passe pour sécuriser vos données");
                if (!string.IsNullOrEmpty(result)) {
                    // Logique pour la verification de mot de passe fort
                    if (result.Length < 4)
                    {
                        await Shell.Current.GoToAsync("..");
                    }
                    else
                    {
                        // Logique de chiffrement du contenu
                        string encryptChaine = "";  // Generation de la cle de chiffrement
                        // Chiffrement du contenu du texte
                        //string textCrypte = encryptFonction(this._note.Contenu);
                    }
                }
                return string.Empty;
            }
        }



        

        private async void ShareText()
        {
            string text = "Hello the world!";
            await Share.Default.RequestAsync(new ShareTextRequest
            {
                Text = text,
                Title = "Share Text"
            });
        }

        /*public async Task ShareUri(string uri, IShare share)
        {
            await share.RequestAsync(new ShareTextRequest
            {
                Uri = uri,
                Title = "Share Web Link"
            });
        }

        public async Task ShareFile()
        {
            string fn = "Attachment.txt";
            string file = Path.Combine(FileSystem.CacheDirectory, fn);

            File.WriteAllText(file, "Hello World");

            await Share.Default.RequestAsync(new ShareFileRequest
            {
                Title = "Share text file",
                File = new ShareFile(file)
            });
        }

        public async Task ShareMultipleFiles()
        {
            string file1 = Path.Combine(FileSystem.CacheDirectory, "Attachment1.txt");
            string file2 = Path.Combine(FileSystem.CacheDirectory, "Attachment2.txt");

            File.WriteAllText(file1, "Content 1");
            File.WriteAllText(file2, "Content 2");

            await Share.Default.RequestAsync(new ShareMultipleFilesRequest
            {
                Title = "Share multiple files",
                Files = new List<ShareFile> { new ShareFile(file1), new ShareFile(file2) }
            });
        }*/
    }
}
