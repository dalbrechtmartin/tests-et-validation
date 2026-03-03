using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;

namespace CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types
{
    public class Cardiaque : IConditionAssurance
    {
        public double ImpactSurTaux() => 0.30;
        public override string ToString() => "Problèmes cardiaques";
    }
}
