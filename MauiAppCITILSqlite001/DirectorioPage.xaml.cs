using MauiAppCITILSqlite001.Persistencia;

namespace MauiAppCITILSqlite001;

public partial class DirectorioPage : ContentPage
{
    private readonly CatalogoAcademico catalogo;
    private readonly RegistroAcademico? facultad;

    public DirectorioPage(CatalogoAcademico catalogo, RegistroAcademico? facultad = null)
    {
        InitializeComponent();
        this.catalogo = catalogo;
        this.facultad = facultad;
        Title = facultad == null ? "Campus" : "Facultad";
        Encabezado.Text = facultad?.Nombre ?? "Facultades";
        Nuevo.Text = facultad == null ? "+  Nueva facultad" : "+  Nueva carrera";
        if (facultad != null)
        {
            ToolbarItems.Add(new ToolbarItem("Editar facultad", null, async () =>
                await Navigation.PushAsync(new EditorAcademicoPage(catalogo, null, facultad))));
        }
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Encabezado.Text = facultad?.Nombre ?? "Facultades";
        var registros = catalogo.Listar(facultad?.Id);
        Seccion.Text = facultad == null ? $"Facultades registradas ({registros.Count})" : $"Carreras ({registros.Count})";
        Lista.ItemsSource = registros;
    }

    private async void AbrirRegistro(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not RegistroAcademico registro) return;
        Lista.SelectedItem = null;
        ContentPage pagina = facultad == null ? new DirectorioPage(catalogo, registro)
            : new EditorAcademicoPage(catalogo, facultad.Id, registro);
        await Navigation.PushAsync(pagina);
    }

    private async void Crear(object? sender, EventArgs e) =>
        await Navigation.PushAsync(new EditorAcademicoPage(catalogo, facultad?.Id, null));
}
