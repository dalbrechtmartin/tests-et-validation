using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;
using CalculatriceCreditImmo.Domain.Strategies.Professions;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;

namespace CalculatriceCreditImmo.Domain.Builders
{
    public class EmprunteurBuilder
    {
        private IProfession _profession = new ProfessionStandard();
        private readonly List<IConditionAssurance> _conditions = new();

        public EmprunteurBuilder AjouterProfession(IProfession profession)
        {
            _profession = profession;
            return this;
        }

        public EmprunteurBuilder AjouterCondition(IConditionAssurance condition)
        {
            _conditions.Add(condition);
            return this;
        }

        public Emprunteur Build()
        {
            return new Emprunteur(_profession, _conditions);
        }
    }
}
