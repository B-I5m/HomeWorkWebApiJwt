namespace WebApiJwt.Models.Dtos;

public class TodoAddDto
{
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public string UserId { get; set; } = null!;
}