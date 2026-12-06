using MauiAppCITILSqlite001.Persistencia;
using Microsoft.Data.Sqlite;

namespace MauiAppCITILSqlite001;

public partial class EditorAcademicoPage : ContentPage
{
    private readonly CatalogoAcademico catalogo;
    private readonly long? facultadId;
    private readonly RegistroAcademico? registro;
    private readonly string tipo;

    public EditorAcademicoPage(CatalogoAcademico catalogo, long? facultadId, RegistroAcademico? registro)
    {
        InitializeComponent();
        this.catalogo = catalogo;
        this.facultadId = facultadId;
        this.registro = registro;
        tipo = facultadId.HasValue ? "carrera" : "facultad";
        Title = "Campus";
        Titulo.Text = (registro == null ? "Nueva " : "Editar ") + tipo;
        Nombre.Text = registro?.Nombre;
        Duracion.IsVisible = facultadId.HasValue;
        Semestres.Text = registro?.Semestres.ToString();
        Borrar.Text = "Eliminar " + tipo;
        Borrar.IsVisible = registro != null;
    }

    private async void Guardar(object? sender, EventArgs e)
    {
        var nombre = Nombre.Text?.Trim() ?? "";
        int semestres = 0;
        if (nombre.Length == 0 || (facultadId.HasValue &&
            (!int.TryParse(Semestres.Text, out semestres) || semestres is < 1 or > 30)))
        {
            await DisplayAlertAsync("Revisa los datos", nombre.Length == 0 ? "Escribe un nombre." :
                "Introduce una duración entre 1 y 30 semestres.", "Aceptar");
            return;
        }
        IsEnabled = false;
        try
        {
            catalogo.Guardar(facultadId, registro?.Id, nombre, semestres);
            if (registro != null) registro.Nombre = nombre;
            await Navigation.PopAsync();
        }
        catch (SqliteException ex) when (ex.SqliteExtendedErrorCode == 2067)
        {
            await DisplayAlertAsync("Nombre en uso", $"Ya existe una {tipo} con ese nombre en esta lista.", "Aceptar");
        }
        finally { IsEnabled = true; }
    }

    private async void Eliminar(object? sender, EventArgs e)
    {
        if (registro == null) return;
        var mensaje = facultadId.HasValue ? $"Se eliminará «{registro.Nombre}»."
            : $"Se eliminará «{registro.Nombre}» junto con todas sus carreras.";
        if (!await DisplayAlertAsync("Eliminar " + tipo, mensaje, "Eliminar", "Cancelar")) return;
        IsEnabled = false;
        try
        {
            catalogo.Eliminar(facultadId, registro.Id);
            if (facultadId.HasValue) await Navigation.PopAsync();
            else await Navigation.PopToRootAsync();
        }
        finally { IsEnabled = true; }
    }
}
