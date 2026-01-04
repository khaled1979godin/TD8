using System.Collections.Generic;
using GestionScolarite.ModelLayer;

namespace GestionScolarite.DataAccessLayer.DAO.Interfaces
{

    public interface IProfesseurDAO
    {
        List<Professeur> GetAll();
        Professeur? GetById(int id);
    }
}
