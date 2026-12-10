using System.ComponentModel.DataAnnotations;

namespace MES.API.Models;

public class Workstation
{
    [Key, MaxLength(30)]
    public string WorkstationCode { get; set; } = "";
    [Required, MaxLength(100)]
    public string WorkstationName { get; set; } = "";
    [MaxLength(100)]
    public string? Location { get; set; }
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
