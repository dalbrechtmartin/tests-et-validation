using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Domain.Factories.BaremeTaux.Baremes
{
    public class BaremeTaux2026 : AbstractBaremeTauxBase
    {
        protected override Dictionary<(NiveauTaux, int), double> CreerBareme()
        {
            return new Dictionary<(NiveauTaux, int), double>
            {
                // Bon taux
                { (NiveauTaux.BonTaux, 7), 3.21 },
                { (NiveauTaux.BonTaux, 10), 3.30 },
                { (NiveauTaux.BonTaux, 15), 3.45 },
                { (NiveauTaux.BonTaux, 20), 3.56 },
                { (NiveauTaux.BonTaux, 25), 3.61 },
                
                // Très bon taux
                { (NiveauTaux.TresBonTaux, 7), 3.00 },
                { (NiveauTaux.TresBonTaux, 10), 3.08 },
                { (NiveauTaux.TresBonTaux, 15), 3.22 },
                { (NiveauTaux.TresBonTaux, 20), 3.30 },
                { (NiveauTaux.TresBonTaux, 25), 3.40 },
                
                // Excellent taux
                { (NiveauTaux.ExcellentTaux, 7), 2.70 },
                { (NiveauTaux.ExcellentTaux, 10), 2.70 },
                { (NiveauTaux.ExcellentTaux, 15), 2.90 },
                { (NiveauTaux.ExcellentTaux, 20), 3.05 },
                { (NiveauTaux.ExcellentTaux, 25), 3.20 }
            };
        }
    }
}
