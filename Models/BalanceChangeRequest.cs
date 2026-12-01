using System.ComponentModel.DataAnnotations;

namespace CiCd.Models;

public sealed class BalanceChangeRequest
{
    [Range(typeof(decimal), "0.01", "1000000000000.00")]
    public decimal Amount { get; set; }
}
