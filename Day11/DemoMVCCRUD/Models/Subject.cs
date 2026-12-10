using System;
using System.Collections.Generic;

namespace DemoMVCCRUD.Models;

public partial class Subject
{
    public int SubjectId { get; set; }

    public string SubjectName { get; set; } = null!;

    public virtual ICollection<Trainer> TrainersTrainers { get; set; } = new List<Trainer>();
}
