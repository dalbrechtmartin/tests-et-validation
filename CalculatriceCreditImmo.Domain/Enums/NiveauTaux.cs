namespace CalculatriceCreditImmo.Domain.Enums
{
    using System.ComponentModel;

    public enum NiveauTaux
    {
        [Description("Bon Taux")]
        BonTaux,

        [Description("Très Bon Taux")]
        TresBonTaux,

        [Description("Excellent Taux")]
        ExcellentTaux
    }
}
