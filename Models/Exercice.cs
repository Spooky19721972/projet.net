using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Exercice
{
    public long Id { get; set; }

    public string Titre { get; set; } = null!;

    public string Description { get; set; } = null!;

    public DateTime DatePublication { get; set; }

    public DateTime DateLimite { get; set; }

    public long ProfesseurId { get; set; }

    public long GroupeId { get; set; }

    public virtual Groupe Groupe { get; set; } = null!;

    public virtual Professeur Professeur { get; set; } = null!;

    public virtual ICollection<Choix> Choix { get; set; } = new List<Choix>();
    
    public virtual ICollection<Question> Questions { get; set; } = new List<Question>();

    public virtual ICollection<Soumission> Soumissions { get; set; } = new List<Soumission>();
}
