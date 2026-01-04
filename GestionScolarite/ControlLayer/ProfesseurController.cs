using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ViewLayer;

namespace GestionScolarite.ControlLayer
{

    public class ProfesseurController
    {
        private readonly IProfesseurDAO professeurDAO;
        private readonly IProfesseurView view;

        public ProfesseurController(IProfesseurDAO professeurDAO, IProfesseurView view)
        {
            this.professeurDAO = professeurDAO;
            this.view = view;
        }

        public void ListerProfesseurs()
        {
            var professeurs = professeurDAO.GetAll();
            view.AfficherListeProfesseurs(professeurs);
        }
    }
}
