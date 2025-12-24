using WebApiJwt.Models.Entity;

namespace WebApiJwt.Models.Entity;

public class Todo : BaseEntity
{
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public string UserId { get; set; } = null!;
}