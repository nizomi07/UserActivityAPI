using System.ComponentModel.DataAnnotations;

namespace UserActivityAPI.Entities;

public class BaseEntity
{
    [Key]
    public int Id { get; set; }
}