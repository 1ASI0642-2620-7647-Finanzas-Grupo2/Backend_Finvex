using Finvex.Application;
using Finvex.Domain;

namespace Finvex.Tests;

public sealed class LimitesBcrpTests
{
    [Fact]
    public void TopesVigentes_ValidanMonedaTipoYFecha()
    {
        var fecha = new DateTime(2026, 12, 4);
        Assert.Null(LimitesBcrp.Validar(TipoTasa.Efectiva, Moneda.PEN, 1.1468m, 0.17202m, fecha));
        Assert.NotNull(LimitesBcrp.Validar(TipoTasa.Efectiva, Moneda.PEN, 1.14681m, 0m, fecha));
        Assert.NotNull(LimitesBcrp.Validar(TipoTasa.Efectiva, Moneda.USD, 0.36m, 0.15472m, fecha));
        Assert.NotNull(LimitesBcrp.Validar(TipoTasa.Nominal, Moneda.PEN, 1.0m, 0m, fecha));
        Assert.Null(LimitesBcrp.Validar(TipoTasa.Nominal, Moneda.PEN, 0.36m, 0.12m, fecha));
        Assert.NotNull(LimitesBcrp.Validar(TipoTasa.Efectiva, Moneda.PEN, 0.36m, 0.12m, new DateTime(2027, 5, 1)));
    }
}
