using System.ComponentModel.DataAnnotations;

namespace MiniAlertBot.Models;

public sealed class Recipient
{
    [Required, MinLength(1)]
    public string Id { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string Name { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public string Channel { get; set; } = string.Empty;
}
