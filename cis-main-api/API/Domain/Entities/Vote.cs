using System;
using System.Collections.Generic;

namespace API.Domain.Entities;

public partial class Vote
{
    public string Id { get; set; } = null!;

    public string IdeaId { get; set; } = null!;

    public string UserId { get; set; } = null!;

    public string Status { get; set; } = null!;

    public virtual Idea Idea { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
