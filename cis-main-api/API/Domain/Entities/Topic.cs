using System;
using System.Collections.Generic;

namespace API.Domain.Entities;

public partial class Topic
{
    public string Id { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public string UserId { get; set; } = null!;

    public string Status { get; set; } = null!;

    public bool? AllowComments { get; set; }

    public bool? AllowIdeas { get; set; }

    public bool IsAnonymous { get; set; }

    public bool IsSoftDeleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public virtual ICollection<Idea> Ideas { get; set; } = new List<Idea>();

    public virtual User User { get; set; } = null!;
}
