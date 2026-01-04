using GestionScolarite.ModelLayer;


namespace GestionScolarite.DataAccessLayer.DAO.Interfaces
{
    public interface ICoursDAO : IDao<Cours>
   
        Cours? GetByCode(string code); // Exemple
    }
}

