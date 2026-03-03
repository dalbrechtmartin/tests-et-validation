using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;

namespace CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types
{
    public class Fumeur : IConditionAssurance
    {
        public double ImpactSurTaux() => 0.15;
        public override string ToString() => "Fumeur";
    }
}
