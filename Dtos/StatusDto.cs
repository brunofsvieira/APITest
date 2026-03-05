using System.ComponentModel.DataAnnotations;

namespace APITest.Dtos;

/// <summary>
/// Input DTO for status evaluation.
/// </summary>
public class StatusDto
{
    /// <summary>
    /// Incoming status to evaluate.
    /// </summary>
    [Required]
    [MinLength(1)]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Number of approved items.
    /// </summary>
    [Range(0, int.MaxValue)]
    public int ItensAprovados { get; set; }

    /// <summary>
    /// Total approved value.
    /// </summary>
    [Range(0, double.MaxValue)]
    public decimal ValorAprovado { get; set; }

    /// <summary>
    /// Order code.
    /// </summary>
    [Required]
    [MinLength(1)]
    public string Pedido { get; set; } = string.Empty;
}
