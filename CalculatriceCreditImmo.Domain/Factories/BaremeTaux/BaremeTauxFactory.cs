namespace CalculatriceCreditImmo.Domain.Factories.BaremeTaux
{
    using Baremes;
    using CalculatriceCreditImmo.Domain.Enums;

    public static class BaremeTauxFactory
    {
        public static IBaremeTaux CreerBareme(AnneeTaux annee)
        {
            return annee switch
            {
                AnneeTaux.Taux2020 => new BaremeTaux2020(),
                AnneeTaux.Taux2026 => new BaremeTaux2026(),
                _ => throw new ArgumentException($"Année de barème non supportée: {annee}")
            };
        }
    }
}
