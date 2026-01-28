using System;
using System.Collections.Generic;

namespace Q1_HE180094.Models;

public partial class Topic
{
    public int TopicId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
}
