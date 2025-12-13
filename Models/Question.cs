using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Question
{
    public long Id { get; set; }

    public string Texte { get; set; } = null!;

    public double Points { get; set; }

    public long ExerciceId { get; set; }

    public virtual Exercice Exercice { get; set; } = null!;

    public virtual ICollection<Choix> Choix { get; set; } = new List<Choix>();
}
