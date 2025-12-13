using System;
using System.Collections.Generic;

namespace Project_v.Models;

public partial class Soumission
{
    public long Id { get; set; }

    public DateTime DateSoumission { get; set; }

    public string FichierPath { get; set; } = null!;

    public int Statut { get; set; }

    public double? NoteObtenue { get; set; }

    public long ExerciceId { get; set; }

    public long EtudiantId { get; set; }

    public virtual Etudiant Etudiant { get; set; } = null!;

    public virtual Exercice Exercice { get; set; } = null!;

    public virtual StatutSoumission StatutNavigation { get; set; } = null!;
}
