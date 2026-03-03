using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Domain.Factories.BaremeTaux.Baremes
{
    public abstract class AbstractBaremeTauxBase : IBaremeTaux
    {
        protected Dictionary<(NiveauTaux, int), double> _bareme;

        public AbstractBaremeTauxBase()
        {
            _bareme = CreerBareme();
        }

        protected abstract Dictionary<(NiveauTaux, int), double> CreerBareme();

        public double ObtenirTaux(NiveauTaux niveau, int dureeEnAnnees)
        {
            if (_bareme.TryGetValue((niveau, dureeEnAnnees), out var taux))
            {
                return taux;
            }

            throw new ArgumentException($"Aucun taux trouvé pour le niveau '{niveau}' et la durée '{dureeEnAnnees}' ans.");
        }
    }
}
