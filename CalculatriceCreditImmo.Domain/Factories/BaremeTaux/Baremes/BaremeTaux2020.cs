using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Domain.Factories.BaremeTaux.Baremes
{
    public class BaremeTaux2020 : AbstractBaremeTauxBase
    {
        protected override Dictionary<(NiveauTaux, int), double> CreerBareme()
        {
            return new Dictionary<(NiveauTaux, int), double>
            {
                // Bon taux
                { (NiveauTaux.BonTaux, 7), 0.62 },
                { (NiveauTaux.BonTaux, 10), 0.67 },
                { (NiveauTaux.BonTaux, 15), 0.85 },
                { (NiveauTaux.BonTaux, 20), 1.04 },
                { (NiveauTaux.BonTaux, 25), 1.27 },
                
                // Très bon taux
                { (NiveauTaux.TresBonTaux, 7), 0.43 },
                { (NiveauTaux.TresBonTaux, 10), 0.55 },
                { (NiveauTaux.TresBonTaux, 15), 0.73 },
                { (NiveauTaux.TresBonTaux, 20), 0.91 },
                { (NiveauTaux.TresBonTaux, 25), 1.15 },
                
                // Excellent taux
                { (NiveauTaux.ExcellentTaux, 7), 0.35 },
                { (NiveauTaux.ExcellentTaux, 10), 0.45 },
                { (NiveauTaux.ExcellentTaux, 15), 0.58 },
                { (NiveauTaux.ExcellentTaux, 20), 0.75 },
                { (NiveauTaux.ExcellentTaux, 25), 0.98 }
            };
        }
    }
}
