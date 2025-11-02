using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TP3.Models.EntityFramework;
using TP3.Models.Repository;
using System.Threading.Tasks;
using TP3.Models.DTO; // ajout DTO

namespace TP3.Models.DataManager;

public class UtilisateurManager : IDataRepository<Utilisateur>
{
    readonly SeriesDbContext? seriesDbContext;
    public UtilisateurManager() { }
    public UtilisateurManager(SeriesDbContext context)
    {
        seriesDbContext = context;
    }
   

public ActionResult<IEnumerable<Utilisateur>>  GetAll()
{
    return seriesDbContext.Utilisateurs.ToList();
}

public ActionResult<Utilisateur> GetById(int id){
    return seriesDbContext.Utilisateurs.FirstOrDefault(u => u.UtilisateurId == id);

}


public ActionResult<Utilisateur> GetByString(string mail)
{
    return seriesDbContext.Utilisateurs.FirstOrDefault(u =>
        u.Mail.ToUpper() == mail.ToUpper());
}

public void Add(Utilisateur entity){
    seriesDbContext.Utilisateurs.Add(entity);
    seriesDbContext.SaveChanges();
}

    public void Update(Utilisateur utilisateur, Utilisateur entity){
    seriesDbContext.Entry(utilisateur).State = EntityState.Modified;
    utilisateur.UtilisateurId = entity.UtilisateurId;
    utilisateur.Nom = entity.Nom;
    utilisateur.Prenom = entity.Prenom;
    utilisateur.Mail = entity.Mail;
    utilisateur.Rue = entity.Rue;
    utilisateur.CodePostal = entity.CodePostal;
    utilisateur.Ville = entity.Ville;
    utilisateur.Pays = entity.Pays;
    utilisateur.Latitude = entity.Latitude;
    utilisateur.Longitude = entity.Longitude;
    utilisateur.Pwd = entity.Pwd;
    utilisateur.Mobile = entity.Mobile;
    utilisateur.NotesUtilisateur = entity.NotesUtilisateur;
    seriesDbContext.SaveChanges();
}

    public void Delete(Utilisateur utilisateur){
    seriesDbContext.Utilisateurs.Remove(utilisateur);
    seriesDbContext.SaveChanges();
}

// ===================== Méthodes asynchrones ajoutées =====================
public async Task<ActionResult<Utilisateur>> GetByStringAsync(string mail)
{
    return await seriesDbContext.Utilisateurs.FirstOrDefaultAsync(u => u.Mail.ToUpper() == mail.ToUpper());
}

public async Task AddAsync(Utilisateur entity)
{
    await seriesDbContext.Utilisateurs.AddAsync(entity);
    await seriesDbContext.SaveChangesAsync();
}

public async Task UpdateAsync(Utilisateur utilisateur, Utilisateur entity)
{
    seriesDbContext.Entry(utilisateur).State = EntityState.Modified;
    utilisateur.UtilisateurId = entity.UtilisateurId;
    utilisateur.Nom = entity.Nom;
    utilisateur.Prenom = entity.Prenom;
    utilisateur.Mail = entity.Mail;
    utilisateur.Rue = entity.Rue;
    utilisateur.CodePostal = entity.CodePostal;
    utilisateur.Ville = entity.Ville;
    utilisateur.Pays = entity.Pays;
    utilisateur.Latitude = entity.Latitude;
    utilisateur.Longitude = entity.Longitude;
    utilisateur.Pwd = entity.Pwd;
    utilisateur.Mobile = entity.Mobile;
    utilisateur.NotesUtilisateur = entity.NotesUtilisateur;
    await seriesDbContext.SaveChangesAsync();
}

public async Task DeleteAsync(Utilisateur utilisateur)
{
    seriesDbContext.Utilisateurs.Remove(utilisateur);
    await seriesDbContext.SaveChangesAsync();
}

// Méthode DTO pour projection légère
public async Task<IEnumerable<UtilisateurDTO>> GetAllDtoAsync()
{
    return await seriesDbContext!.Utilisateurs
        .Select(u => new UtilisateurDTO
        {
            Id = u.UtilisateurId,
            Nom = u.Nom,
            Prenom = u.Prenom,
            // Utilisation de la navigation pour calculer la moyenne; Average sur séquence nullable => null si vide
            NoteMoyenne = u.NotesUtilisateur
                .Select(n => (double?)n.Note)
                .Average() ?? 0.0
        })
        .ToListAsync();
}

// Méthode DTO pour récupérer toutes les notations
public async Task<IEnumerable<NotationDTO>> GetAllNotationsDtoAsync()
{
    return await seriesDbContext!.Utilisateurs
        .SelectMany(u => u.NotesUtilisateur
            .Select(n => new NotationDTO
            {
                NomUtilisateur = u.Nom,
                TitreSerie = n.SerieNotee.Titre,
                Note = n.Note
            }))
        .ToListAsync();
}
// ========================================================================
}