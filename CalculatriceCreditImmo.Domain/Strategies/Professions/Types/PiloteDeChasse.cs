using CalculatriceCreditImmo.Domain.Strategies.Professions;

namespace CalculatriceCreditImmo.Domain.Strategies.Professions.Types
{
    public class PiloteDeChasse : IProfession
    {
        public double ImpactSurPret() => 0.15;
        public override string ToString() => "Pilote de chasse";
    }
}
