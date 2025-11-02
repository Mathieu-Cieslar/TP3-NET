using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace TP3.Models.Repository;

public interface IDataRepository<TEntity>
{
    ActionResult<IEnumerable<TEntity>>  GetAll();
    ActionResult<TEntity> GetById(int id);
    ActionResult<TEntity> GetByString(string str);
    void Add(TEntity entity);
    void Update(TEntity entityToUpdate, TEntity entity);
    void Delete(TEntity entity);
    // Méthodes asynchrones ajoutées (on garde les anciennes pour les tests existants)
    Task<ActionResult<TEntity>> GetByStringAsync(string str);
    Task AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entityToUpdate, TEntity entity);
    Task DeleteAsync(TEntity entity);
    
}