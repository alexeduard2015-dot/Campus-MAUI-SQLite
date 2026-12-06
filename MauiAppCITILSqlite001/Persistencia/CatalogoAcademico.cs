using Dapper;
using Microsoft.Data.Sqlite;

namespace MauiAppCITILSqlite001.Persistencia;

public sealed class RegistroAcademico
{
    public long Id { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public int Semestres { get; set; }
    public string Resumen => Semestres > 0 ? $"{Semestres} semestres"
        : Cantidad == 1 ? "1 carrera" : $"{Cantidad} carreras";
}

public sealed class CatalogoAcademico
{
    private readonly string conexion;

    public CatalogoAcademico(string archivo)
    {
        conexion = new SqliteConnectionStringBuilder { DataSource = archivo, ForeignKeys = true }.ToString();
        using var db = Abrir();
        using var tx = db.BeginTransaction();
        db.Execute("""
            CREATE TABLE IF NOT EXISTS Facultad (
                Id INTEGER PRIMARY KEY, Nombre TEXT NOT NULL COLLATE NOCASE UNIQUE);
            CREATE TABLE IF NOT EXISTS Carrera (
                Id INTEGER PRIMARY KEY, FacultadId INTEGER NOT NULL REFERENCES Facultad(Id) ON DELETE CASCADE,
                Nombre TEXT NOT NULL COLLATE NOCASE, Semestres INTEGER NOT NULL CHECK(Semestres BETWEEN 1 AND 30),
                UNIQUE(FacultadId, Nombre));
            """, transaction: tx);
        if (db.ExecuteScalar<int>("PRAGMA user_version", transaction: tx) == 0)
        {
            db.Execute("""
                INSERT INTO Facultad VALUES (1,'Ingeniería'),(2,'Ciencias de la Salud'),(3,'Humanidades');
                INSERT INTO Carrera VALUES (1,1,'Ingeniería de Sistemas',10),(2,1,'Ingeniería Civil',10),
                    (3,2,'Enfermería',10),(4,3,'Historia',10);
                PRAGMA user_version = 1;
                """, transaction: tx);
        }
        tx.Commit();
    }

    private SqliteConnection Abrir()
    {
        var db = new SqliteConnection(conexion);
        db.Open();
        return db;
    }

    public List<RegistroAcademico> Listar(long? facultadId)
    {
        using var db = Abrir();
        return facultadId.HasValue
            ? db.Query<RegistroAcademico>("SELECT Id, Nombre, Semestres FROM Carrera WHERE FacultadId=@facultadId ORDER BY Nombre COLLATE NOCASE", new { facultadId }).AsList()
            : db.Query<RegistroAcademico>("SELECT f.Id, f.Nombre, COUNT(c.Id) AS Cantidad FROM Facultad f LEFT JOIN Carrera c ON c.FacultadId=f.Id GROUP BY f.Id ORDER BY f.Nombre COLLATE NOCASE").AsList();
    }

    public void Guardar(long? facultadId, long? id, string nombre, int semestres)
    {
        using var db = Abrir();
        var sql = (facultadId.HasValue, id.HasValue) switch
        {
            (false, false) => "INSERT INTO Facultad (Nombre) VALUES (@nombre)",
            (false, true) => "UPDATE Facultad SET Nombre=@nombre WHERE Id=@id",
            (true, false) => "INSERT INTO Carrera (FacultadId,Nombre,Semestres) VALUES (@facultadId,@nombre,@semestres)",
            (true, true) => "UPDATE Carrera SET Nombre=@nombre, Semestres=@semestres WHERE FacultadId=@facultadId AND Id=@id"
        };
        if (db.Execute(sql, new { facultadId, id, nombre, semestres }) != 1)
            throw new InvalidOperationException("El registro ya no existe.");
    }

    public void Eliminar(long? facultadId, long id)
    {
        using var db = Abrir();
        db.Execute(facultadId.HasValue ? "DELETE FROM Carrera WHERE FacultadId=@facultadId AND Id=@id"
            : "DELETE FROM Facultad WHERE Id=@id", new { facultadId, id });
    }
}
