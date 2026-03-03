using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;
using CalculatriceCreditImmo.Domain.Strategies.Professions;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;

namespace CalculatriceCreditImmo.Domain.Entities
{
    public class Emprunteur
    {
        public IProfession Profession { get; }
        public IReadOnlyList<IConditionAssurance> ConditionsEmprunteur { get; }
        public double TauxAssurance => ObtenirTauxAssurance();

        public Emprunteur(IProfession profession, IEnumerable<IConditionAssurance> conditions)
        {
            Profession = profession ?? new ProfessionStandard();
            ConditionsEmprunteur = conditions?.ToList().AsReadOnly() ?? new List<IConditionAssurance>().AsReadOnly();
        }

        public double ObtenirTauxAssurance()
        {
            double taux = 0.30;

            taux += Profession.ImpactSurPret();

            foreach (var condition in ConditionsEmprunteur)
            {
                taux += condition.ImpactSurTaux();
            }

            return Math.Max(taux, 0);
        }
    }
}
