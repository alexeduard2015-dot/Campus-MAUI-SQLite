using MauiAppCITILSqlite001.Persistencia;

namespace MauiAppCITILSqlite001
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var catalogo = new CatalogoAcademico(Path.Combine(FileSystem.AppDataDirectory, "campus.db"));
            return new Window(new NavigationPage(new DirectorioPage(catalogo))
            {
                BarBackgroundColor = Color.FromArgb("#163F3A"),
                BarTextColor = Colors.White
            });
        }
    }
}
