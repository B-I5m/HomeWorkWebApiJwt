using System.ComponentModel.DataAnnotations;

namespace WebApiJwt.Models.Entity;

public class BaseEntity
{
    [Key]
    public int Id { get; set; }
}