using NoteSphere.View;

namespace NoteSphere
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("EditNote", typeof(NoteView));
        }
    }
}
