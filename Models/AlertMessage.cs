using System.ComponentModel.DataAnnotations;

namespace MiniAlertBot.Models;

public sealed class AlertMessage
{
    [Required, MinLength(1)]
    public string Source { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string Server { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string Metric { get; set; } = string.Empty;

    [Range(0, 100)]
    public double Value { get; set; }

    [Required, MinLength(1)]
    public string Message { get; set; } = string.Empty;

    [Required, RegularExpression("INFO|WARNING|CRITICAL", ErrorMessage = "Severity doit être INFO, WARNING ou CRITICAL.")]
    public string Severity { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string RecipientId { get; set; } = string.Empty;
}
