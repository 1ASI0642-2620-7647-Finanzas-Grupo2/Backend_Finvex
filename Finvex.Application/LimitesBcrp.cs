using Finvex.Domain;

namespace Finvex.Application;

// CORRECCION 7: topes BCRP para operaciones entre personas ajenas al sistema financiero.
// CODIGO ANTERIOR: no existia validacion de topes.
// Circular 0008-2021-BCRP, secciones I.A.3, I.C.2, II.A.3 y II.C.2.
// Actualizar esta tabla cada mayo y noviembre; no extrapolar periodos desconocidos.
public static class LimitesBcrp
{
    public static string? Validar(TipoTasa tipo, Moneda moneda, decimal compensatoria, decimal moratoria, DateTime fecha)
    {
        var dia = fecha.Date;
        decimal maxComp;
        if (dia >= new DateTime(2026, 5, 1) && dia < new DateTime(2026, 11, 1))
            maxComp = moneda == Moneda.PEN ? 1.1413m : 0.9984m;
        else if (dia >= new DateTime(2026, 11, 1) && dia < new DateTime(2027, 5, 1))
            maxComp = moneda == Moneda.PEN ? 1.1468m : 1.0314m;
        else
            return "No hay topes BCRP configurados para la fecha indicada. Actualice la tabla de vigencias.";

        var maxMora = maxComp * 0.15m;
        // Para TNA con capitalizacion mensual, comparar su equivalente efectivo anual.
        // Comparar en el dominio nominal evita desbordar al elevar tasas excesivas a una potencia.
        decimal LimitePactado(decimal maxTea) => tipo == TipoTasa.Nominal
            ? (decimal)(Math.Pow((double)(1m + maxTea), 1d / 12d) - 1d) * 12m
            : maxTea;
        if (compensatoria > LimitePactado(maxComp))
            return $"La tasa compensatoria supera el tope BCRP de {maxComp:P4} TEA para {moneda}.";
        if (moratoria > LimitePactado(maxMora))
            return $"La tasa moratoria supera el tope BCRP de {maxMora:P4} TEA para {moneda}.";
        return null;
    }
}
