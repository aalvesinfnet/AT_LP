namespace AgenciaTurismoParte1.Services;

// Parte 1.1: o tipo do delegate define a assinatura da regra de desconto: recebe uma diária e devolve um valor em reais.
public delegate decimal CalculateDelegate(decimal preco);

public static class CalculosPacote
{
    // Pagar 90% da diária equivale a descontar 10%. O arredondamento mantém duas casas decimais.
    public static readonly CalculateDelegate AplicarDesconto = preco =>
        Math.Round(preco * 0.90m, 2, MidpointRounding.AwayFromZero);

    // Parte 1.3: os dois int representam diárias e centavos. A divisão por 100m converte o preço para reais antes da multiplicação.
    public static readonly Func<int, int, decimal> CalcularTotal = (quantidadeDiarias, precoEmCentavos) =>
        quantidadeDiarias * (precoEmCentavos / 100m);
}
