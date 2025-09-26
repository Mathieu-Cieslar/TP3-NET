
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP3.Models.EntityFramework;

[Table("t_j_notation_not")]
public class Notation
{
    [Column("utl_id")]
    public int UtilisateurId { get; set; }

    [Column("ser_id")]
    public int SerieId { get; set; }

    [Range(0, 5)]
    [Column("not_note")]
    public int Note { get; set; }

    
    public Utilisateur UtilisateurNotant { get; set; } = null!;
    public Serie SerieNotee { get; set; } = null!;
}
