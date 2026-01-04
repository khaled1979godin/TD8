using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using Microsoft.Data.SqlClient;
namespace GestionScolarite.DataAccessLayer.DAO.Implémentations;

public class CoursDAO : ICoursDAO
{

    private readonly SqlConnection connection;

    public CoursDAO(SqlConnection connection)
    {
        this.connection = connection;
    }

    public void Ajouter(Cours cours)
    {
        var requete = "INSERT INTO Cours (Titre, Code) VALUES (@Titre, @Code)";
        using (var cmd = new SqlCommand(requete, connection))
        {
            cmd.Parameters.AddWithValue("@Titre", cours.Titre);
            cmd.Parameters.AddWithValue("@Code", cours.Code);
            cmd.ExecuteNonQuery();
        }
    }

    public void Modifier(Cours cours)
    {
        var requete = "UPDATE Cours SET Titre = @Titre, Code = @Code WHERE Id = @Id";
        using (var cmd = new SqlCommand(requete, connection))
        {
            cmd.Parameters.AddWithValue("@Titre", cours.Titre);
            cmd.Parameters.AddWithValue("@Code", cours.Code);
            cmd.Parameters.AddWithValue("@Id", cours.Id);
            cmd.ExecuteNonQuery();
        }
    }

    public void Supprimer(int id)
    {
        var requete = "DELETE FROM Cours WHERE Id = @Id";
        using (var cmd = new SqlCommand(requete, connection))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.ExecuteNonQuery();
        }
    }

    public Cours? GetById(int id)
    {
        Cours? cours = null;
        var requete = "SELECT * FROM Cours WHERE Id = @Id";
        using (var cmd = new SqlCommand(requete, connection))
        {
            cmd.Parameters.AddWithValue("@Id", id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    cours = new Cours(
                        (int)reader["Id"],
                        (string)reader["Titre"],
                        (string)reader["Code"]
                    );
                }
            }
        }

        return cours;
    }

    public List<Cours> GetAll()
    {
        var liste = new List<Cours>();

        var requete = "SELECT * FROM Cours";
        using (var cmd = new SqlCommand(requete, connection))
        using (var reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                liste.Add(new Cours(
                    (int)reader["Id"],
                    (string)reader["Titre"],
                    (string)reader["Code"]
                ));
            }
        }

        return liste;
    }

    public Cours? GetByCode(string code)
    {
        Cours? cours = null;
        var requete = "SELECT * FROM Cours WHERE Code = @Code";
        using (var cmd = new SqlCommand(requete, connection))
        {
            cmd.Parameters.AddWithValue("@Code", code);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    cours = new Cours(
                        (int)reader["Id"],
                        (string)reader["Titre"],
                        (string)reader["Code"]
                    );
                }
            }
        }

        return cours;
    }

}

