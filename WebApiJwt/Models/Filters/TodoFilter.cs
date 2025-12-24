using WebApiJwt.Models.Entity;

namespace WebApiJwt.Models.Filters;

public class TodoFilter
{
    public int? Id { get; set; }
    public string? Title { get; set; }
    public bool? IsCompleted { get; set; }
    public string? UserId { get; set; } 
}