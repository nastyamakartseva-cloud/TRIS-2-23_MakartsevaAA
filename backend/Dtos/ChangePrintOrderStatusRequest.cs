using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class ChangePrintOrderStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}