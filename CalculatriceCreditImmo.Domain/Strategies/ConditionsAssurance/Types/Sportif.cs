using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;

namespace CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types
{
    public class Sportif : IConditionAssurance
    {
        public double ImpactSurTaux() => -0.05;
        public override string ToString() => "Sportif";
    }
}
