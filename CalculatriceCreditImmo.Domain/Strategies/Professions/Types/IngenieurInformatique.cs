using CalculatriceCreditImmo.Domain.Strategies.Professions;

namespace CalculatriceCreditImmo.Domain.Strategies.Professions.Types
{
    public class IngenieurInformatique : IProfession
    {
        public double ImpactSurPret() => -0.05;
        public override string ToString() => "Ingénieur informatique";
    }
}
