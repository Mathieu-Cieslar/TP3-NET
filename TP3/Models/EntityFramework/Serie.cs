using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TP3.Models.EntityFramework;

[Table("t_e_serie_ser")]
public class Serie
{
    [Key]
    [Column("ser_id")]
    public int SerieId { get; set; } 

    [Required, StringLength(100)]
    [Column("ser_titre")]
    public string Titre { get; set; } = null!; 

    [Column("ser_resume", TypeName = "text")]
    public string? Resume { get; set; }

    [Column("ser_nbsaisons")]
    public int? NbSaisons { get; set; }

    [Column("ser_nbepisodes")]
    public int? NbEpisodes { get; set; }

    [Column("ser_anneecreation")]
    public int? AnneeCreation { get; set; }

    [Column("ser_network"), StringLength(50)]
    public string? Network { get; set; }

    
    public ICollection<Notation> NotesSerie { get; set; } = new List<Notation>();
}

