using System;
using System.Collections.Generic;

namespace DemoMVCCRUD.Models;

public partial class Trainer
{
    public int TrainerId { get; set; }

    public string TrainerName { get; set; } = null!;

    public virtual ICollection<Subject> SubjectsSubjects { get; set; } = new List<Subject>();
}
