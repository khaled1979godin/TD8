using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;

namespace GestionScolarite.ControlLayer
{
    public class CoursControlleur
    {
        private readonly ICoursDAO coursDAO;
        private readonly CoursView view;

        public CoursControlleur(ICoursDAO coursDAO, CoursView view)
        {
            this.coursDAO = coursDAO;
            this.view = view;
        }

        public void GererMenuCours()
        {
            bool continuer = true;

            while (continuer)
            {
                int choix = view.AfficherMenuCours();

                switch (choix)
                {
                    case 1:
                        ListerCours();
                        break;
                    case 2:
                        AjouterCours();
                        break;
                    case 3:
                        ModifierCours();
                        break;
                    case 4:
                        SupprimerCours();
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

        private void ListerCours()
        {
            List<Cours> cours = coursDAO.GetAll();
            var liste = new List<(int id, string titre, string code)>();

            foreach (var c in cours)
                liste.Add((c.Id, c.Titre, c.Code));

            view.AfficherListe(liste);
        }

        private void AjouterCours()
        {
            (string titre, string code) = view.SaisirInfosCours();

            if (string.IsNullOrWhiteSpace(titre) || string.IsNullOrWhiteSpace(code))
            {
                view.AfficherMessage("Titre et code requis.");
                return;
            }

            var nouveau = new Cours(titre.Trim(), code.Trim());
            coursDAO.Ajouter(nouveau);
            view.AfficherMessage("Cours ajouté.");
        }

        private void ModifierCours()
        {
            int id = view.DemanderIdCours();
            var cours = coursDAO.GetById(id);

            if (cours == null)
            {
                view.AfficherMessage("Cours introuvable.");
                return;
            }

            (string titre, string code) = view.SaisirInfosCours();
            if (string.IsNullOrWhiteSpace(titre) || string.IsNullOrWhiteSpace(code))
            {
                view.AfficherMessage("Champs invalides.");
                return;
            }

            cours.Titre = titre.Trim();
            cours.Code = code.Trim();
            coursDAO.Modifier(cours);
            view.AfficherMessage("Cours modifié.");
        }

        private void SupprimerCours()
        {
            int id = view.DemanderIdCours();
            var cours = coursDAO.GetById(id);

            if (cours == null)
            {
                view.AfficherMessage("Cours introuvable.");
                return;
            }

            coursDAO.Supprimer(id);
            view.AfficherMessage("Cours supprimé.");
        }
    }
}
