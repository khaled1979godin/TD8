using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using Microsoft.Data.SqlClient;
using System;


namespace GestionScolarite.DataAccessLayer.DAO.Implémentations
{
    public class InscriptionDAO : IInscriptionDAO
    {
        private readonly SqlConnection connection;
        private readonly IDao<Etudiant> etudiantDAO;
        private readonly IDao<Cours> coursDAO;


        public InscriptionDAO(SqlConnection connection, IDao<Etudiant> etudiantDAO, IDao<Cours> coursDAO)
        {
            this.connection = connection;
            this.etudiantDAO = etudiantDAO;
            this.coursDAO = coursDAO;
        }

        public void Ajouter(Inscription inscription)
        {
            var requete = "INSERT INTO Inscriptions (EtudiantId, CoursId, Session, Note) VALUES (@EtudiantId, @CoursId, @Session, @Note)";
            using (var cmd = new SqlCommand(requete, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", inscription.Etudiant.Id);
                cmd.Parameters.AddWithValue("@CoursId", inscription.Cours.Id);
                cmd.Parameters.AddWithValue("@Session", inscription.Session);
                if (inscription.Note.HasValue)
                    cmd.Parameters.AddWithValue("@Note", inscription.Note.Value);
                else
                    cmd.Parameters.AddWithValue("@Note", DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }

        public void Supprimer(Inscription inscription)
        {
            Supprimer(inscription.Etudiant.Id, inscription.Cours.Id, inscription.Session);
        }

        public List<Inscription> GetInscriptionsParEtudiant(int etudiantId)
        {
            var liste = new List<Inscription>();

            var etudiant = etudiantDAO.GetById(etudiantId);
            if (etudiant == null) return liste;

            var requete = "SELECT * FROM Inscriptions WHERE EtudiantId = @EtudiantId";
            using (var cmd = new SqlCommand(requete, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", etudiantId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int coursId = (int)reader["CoursId"];
                        string session = (string)reader["Session"];
                        int? note = reader["Note"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["Note"]);

                        // On ne peut pas appeler coursDAO dans le reader (même connexion) -> on collecte d'abord
                        // Donc on stocke temporairement dans des tuples
                        liste.Add(new Inscription(new Etudiant(etudiant.Id, etudiant.Nom, etudiant.Prenom), new Cours(coursId, "", ""), session, note));
                    }
                }
            }

            // Remplacer les cours "vides" par les vrais objets, en dehors du reader
            for (int i = 0; i < liste.Count; i++)
            {
                var ins = liste[i];
                var cours = coursDAO.GetById(ins.Cours.Id);
                if (cours != null)
                    ins.Cours = cours;
            }

            return liste;
        }

        public List<Inscription> GetInscriptionsParCours(int coursId)
        {
            var liste = new List<Inscription>();

            var cours = coursDAO.GetById(coursId);
            if (cours == null) return liste;

            var requete = "SELECT * FROM Inscriptions WHERE CoursId = @CoursId";
            using (var cmd = new SqlCommand(requete, connection))
            {
                cmd.Parameters.AddWithValue("@CoursId", coursId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int etudiantId = (int)reader["EtudiantId"];
                        string session = (string)reader["Session"];
                        int? note = reader["Note"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["Note"]);

                        liste.Add(new Inscription(new Etudiant(etudiantId, "", ""), new Cours(cours.Id, cours.Titre, cours.Code), session, note));
                    }
                }
            }

            // Remplacer les étudiants "vides" par les vrais objets, en dehors du reader
            for (int i = 0; i < liste.Count; i++)
            {
                var ins = liste[i];
                var etu = etudiantDAO.GetById(ins.Etudiant.Id);
                if (etu != null)
                    ins.Etudiant = etu;
            }

            return liste;
        }

        public void Supprimer(int etudiantId, int coursId, string session)
        {
            var requete = "DELETE FROM Inscriptions WHERE EtudiantId = @EtudiantId AND CoursId = @CoursId AND Session = @Session";
            using (var cmd = new SqlCommand(requete, connection))
            {
                cmd.Parameters.AddWithValue("@EtudiantId", etudiantId);
                cmd.Parameters.AddWithValue("@CoursId", coursId);
                cmd.Parameters.AddWithValue("@Session", session);
                cmd.ExecuteNonQuery();
            }
        }

    }

}



