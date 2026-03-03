using CalculatriceCreditImmo.Domain.Enums;
using CalculatriceCreditImmo.Tests.Common.Fixtures.Strategies;

namespace CalculatriceCreditImmo.Tests.Common.Fixtures
{
    public static class ScenarioTPFactory
    {
        public static Scenario CreerScenarioTPIngenieur(AnneeTaux anneeTaux = AnneeTaux.Taux2020)
        {
            ScenarioTPS2Ingenieur scenario = new();
            return new Scenario(scenario.Nom, scenario.CreerPret(), scenario.CreerEmprunteur(), anneeTaux);
        }

        public static Scenario CreerScenarioTPPilote(AnneeTaux anneeTaux = AnneeTaux.Taux2020)
        {
            ScenarioTPS2Pilote scenario = new();
            return new Scenario(scenario.Nom, scenario.CreerPret(), scenario.CreerEmprunteur(), anneeTaux);
        }

        public static IEnumerable<Scenario> CreerTousLesScenarioTP()
        {
            var annees = Enum.GetValues(typeof(AnneeTaux)).Cast<AnneeTaux>();

            foreach (var annee in annees)
            {
                yield return CreerScenarioTPIngenieur(annee);
                yield return CreerScenarioTPPilote(annee);
            }
        }

        public static IEnumerable<Scenario> CreerScenarioTPIngenieurPourToutesLesAnnees()
        {
            var annees = Enum.GetValues(typeof(AnneeTaux)).Cast<AnneeTaux>();

            foreach (var annee in annees)
            {
                yield return CreerScenarioTPIngenieur(annee);
            }
        }

        public static IEnumerable<Scenario> CreerScenarioTPPilotePourToutesLesAnnees()
        {
            var annees = Enum.GetValues(typeof(AnneeTaux)).Cast<AnneeTaux>();

            foreach (var annee in annees)
            {
                yield return CreerScenarioTPPilote(annee);
            }
        }

        public static IEnumerable<Scenario> CreerTousLesScenarioTPParAnnee(AnneeTaux anneeTaux)
        {
            yield return CreerScenarioTPIngenieur(anneeTaux);
            yield return CreerScenarioTPPilote(anneeTaux);
        }
    }
}
