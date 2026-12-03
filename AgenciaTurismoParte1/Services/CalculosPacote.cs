namespace AgenciaTurismoParte1.Services;

public delegate decimal CalculateDelegate(decimal preco);

public static class CalculosPacote
{
    public static readonly CalculateDelegate AplicarDesconto = preco =>
        Math.Round(preco * 0.90m, 2, MidpointRounding.AwayFromZero);

    public static readonly Func<int, int, decimal> CalcularTotal = (quantidadeDiarias, precoEmCentavos) =>
        quantidadeDiarias * (precoEmCentavos / 100m);
}
