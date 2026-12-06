using System;
using System.Collections.Generic;

namespace SkillBridge;

public partial class Course
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int Credits { get; set; }

    public int CategoryId { get; set; }

    public virtual Category Category { get; set; } = null!;
}
