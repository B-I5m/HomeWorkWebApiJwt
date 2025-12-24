using WebApiJwt.Models.Entity;

namespace WebApiJwt.Models.Dtos;

public class TodoDto : BaseEntity
{
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public string UserId { get; set; } = null!;
}