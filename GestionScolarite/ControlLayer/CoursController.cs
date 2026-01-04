using System.Collections.Generic;
using GestionScolarite.DataAccessLayer.DAO.Interfaces;
using GestionScolarite.ModelLayer;
using GestionScolarite.ViewLayer;

namespace GestionScolarite.ControlLayer
{
  
    public class CoursController
    {
        private readonly ICoursDAO coursDAO;
        private readonly ICoursView view;

        public CoursController(ICoursDAO coursDAO, ICoursView view)
        {
            this.coursDAO = coursDAO;
            this.view = view;
        }

        public void ListerCours()
        {
            List<Cours> cours = coursDAO.GetAll();
            view.AfficherListeCours(cours);
        }
    }
}
