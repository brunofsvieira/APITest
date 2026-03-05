namespace APITest.Domain.Constants;

/// <summary>
/// Centralized status code values returned by status evaluation rules.
/// </summary>
public static class OrderStatusCodes
{
    /// <summary>
    /// Order code is invalid.
    /// </summary>
    public const string CodigoPedidoInvalido = "CODIGO_PEDIDO_INVALIDO";

    /// <summary>
    /// Order was rejected.
    /// </summary>
    public const string Reprovado = "REPROVADO";

    /// <summary>
    /// Order was approved.
    /// </summary>
    public const string Aprovado = "APROVADO";

    /// <summary>
    /// Approved value is lower than order total.
    /// </summary>
    public const string AprovadoValorMenor = "APROVADO_VALOR_A_MENOR";

    /// <summary>
    /// Approved value is greater than order total.
    /// </summary>
    public const string AprovadoValorMaior = "APROVADO_VALOR_A_MAIOR";

    /// <summary>
    /// Approved quantity is lower than order quantity.
    /// </summary>
    public const string AprovadoQtdMenor = "APROVADO_QTD_A_MENOR";

    /// <summary>
    /// Approved quantity is greater than order quantity.
    /// </summary>
    public const string AprovadoQtdMaior = "APROVADO_QTD_A_MAIOR";

    /// <summary>
    /// Incoming status is not recognized.
    /// </summary>
    public const string StatusInvalido = "STATUS_INVALIDO";
}
