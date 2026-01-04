using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;

namespace GestionScolarite.ControlLayer
{
    public class InscriptionControlleur
    {
        private readonly IInscriptionDAO inscriptionDAO;
        private readonly InscriptionView view;
        private readonly IDao<Etudiant> etudiantDAO;
        private readonly IDao<Cours> coursDAO;

        public InscriptionControlleur(IInscriptionDAO inscriptionDAO, InscriptionView view, IDao<Etudiant> etudiantDAO, IDao<Cours> coursDAO)
        {
            this.inscriptionDAO = inscriptionDAO;
            this.view = view;
            this.etudiantDAO = etudiantDAO;
            this.coursDAO = coursDAO;
        }

        public void GererMenuInscription()
        {
            bool continuer = true;

            while (continuer)
            {
                int choix = view.AfficherMenuInscription();

                switch (choix)
                {
                    case 1:
                        ListerParEtudiant();
                        break;
                    case 2:
                        ListerParCours();
                        break;
                    case 3:
                        AjouterInscription();
                        break;
                    case 4:
                        SupprimerInscription();
                        break;
                    case 0:
                        continuer = false;
                        break;
                    default:
                        view.AfficherMessage("Choix invalide.");
                        break;
                }
            }
        }

        private void ListerParEtudiant()
        {
            int etuId = view.DemanderIdEtudiant();
            var listeObj = inscriptionDAO.GetInscriptionsParEtudiant(etuId);
            var liste = new List<(int etudiantId, string etudiantNom, int coursId, string coursTitre, string session, int? note)>();

            foreach (var ins in listeObj)
            {
                string nomEtu = $"{ins.Etudiant.Prenom} {ins.Etudiant.Nom}";
                liste.Add((ins.Etudiant.Id, nomEtu, ins.Cours.Id, ins.Cours.Titre, ins.Session, ins.Note));
            }

            view.AfficherListe(liste);
        }

        private void ListerParCours()
        {
            int coursId = view.DemanderIdCours();
            var listeObj = inscriptionDAO.GetInscriptionsParCours(coursId);
            var liste = new List<(int etudiantId, string etudiantNom, int coursId, string coursTitre, string session, int? note)>();

            foreach (var ins in listeObj)
            {
                string nomEtu = $"{ins.Etudiant.Prenom} {ins.Etudiant.Nom}";
                liste.Add((ins.Etudiant.Id, nomEtu, ins.Cours.Id, ins.Cours.Titre, ins.Session, ins.Note));
            }

            view.AfficherListe(liste);
        }

        private void AjouterInscription()
        {
            int etuId = view.DemanderIdEtudiant();
            int coursId = view.DemanderIdCours();
            string session = view.DemanderSession();
            int? note = view.DemanderNoteOptionnelle();

            if (string.IsNullOrWhiteSpace(session))
            {
                view.AfficherMessage("Session requise.");
                return;
            }

            var etu = etudiantDAO.GetById(etuId);
            if (etu == null)
            {
                view.AfficherMessage("Étudiant introuvable.");
                return;
            }

            var cours = coursDAO.GetById(coursId);
            if (cours == null)
            {
                view.AfficherMessage("Cours introuvable.");
                return;
            }

            var inscription = new Inscription(etu, cours, session, note);
            inscriptionDAO.Ajouter(inscription);
            view.AfficherMessage("Inscription ajoutée.");
        }

        private void SupprimerInscription()
        {
            int etuId = view.DemanderIdEtudiant();
            int coursId = view.DemanderIdCours();
            string session = view.DemanderSession();

            if (string.IsNullOrWhiteSpace(session))
            {
                view.AfficherMessage("Session requise.");
                return;
            }

            inscriptionDAO.Supprimer(etuId, coursId, session);
            view.AfficherMessage("Inscription supprimée (si elle existait).");
        }
    }
}
