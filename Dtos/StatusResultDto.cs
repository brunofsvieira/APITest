namespace APITest.Dtos;

/// <summary>
/// Output DTO for status evaluation response.
/// </summary>
public class StatusResultDto
{
    /// <summary>
    /// Evaluated order code.
    /// </summary>
    public string Pedido { get; set; } = string.Empty;

    /// <summary>
    /// Resulting statuses produced by business rules.
    /// </summary>
    public List<string> Status { get; set; } = [];
}
