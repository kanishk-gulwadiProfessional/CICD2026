using System.ComponentModel.DataAnnotations;

namespace CiCd.Models;

public sealed class CreateBankAccountRequest
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string AccountHolderName { get; set; } = string.Empty;
}
