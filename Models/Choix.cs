using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Choix
{
    public long Id { get; set; }

    public string Texte { get; set; } = null!;

    public bool EstCorrect { get; set; }

    public long QuestionId { get; set; }

    public virtual Question Question { get; set; } = null!;
}
