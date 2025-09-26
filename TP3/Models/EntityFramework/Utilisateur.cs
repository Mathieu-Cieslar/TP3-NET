using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP3.Models.EntityFramework;

[Table("t_e_utilisateur_utl")]
public class Utilisateur
{
    [Key]
    [Column("utl_id")]
    public int UtilisateurId { get; set; } 

    [Column("utl_nom"), StringLength(50)]
    public string? Nom { get; set; }

    [Column("utl_prenom"), StringLength(50)]
    public string? Prenom { get; set; }

    [Column("utl_mobile", TypeName = "char(10)")]
    [RegularExpression(@"^0[0-9]{9}$", ErrorMessage = "Le n° de mobile doit contenir 10 chiffres")]
    public string? Mobile { get; set; }

    [Required,StringLength(100, MinimumLength = 6, ErrorMessage = "La longueur d’un email doit être comprise entre 6 et 100 caractères.")]
    [EmailAddress(ErrorMessage = "Format d’email invalide")]
    [Column("utl_mail")]
    public string Mail { get; set; } = null!; 

    [Required, StringLength(64)]
    [Column("utl_pwd")]
    public string Pwd { get; set; } = null!;

    [Column("utl_rue"), StringLength(200)]
    public string? Rue { get; set; }

    [Column("utl_cp", TypeName = "char(5)")]
    public string? CodePostal { get; set; }

    [Column("utl_ville"), StringLength(50)]
    public string? Ville { get; set; }

    [Column("utl_pays"), StringLength(50)]
    public string? Pays { get; set; }

    [Column("utl_latitude")]
    public float? Latitude { get; set; }

    [Column("utl_longitude")]
    public float? Longitude { get; set; }

    [Required]
    [Column("utl_datecreation", TypeName = "date")]
    public DateTime DateCreation { get; set; } 

    
    public ICollection<Notation> NotesUtilisateur { get; set; } = new List<Notation>();
}

