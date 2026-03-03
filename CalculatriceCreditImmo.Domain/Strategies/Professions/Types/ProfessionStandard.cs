using CalculatriceCreditImmo.Domain.Strategies.Professions;

namespace CalculatriceCreditImmo.Domain.Strategies.Professions.Types
{
    public class ProfessionStandard : IProfession
    {
        public double ImpactSurPret() => 0.0;
        public override string ToString() => "Profession standard";
    }
}
