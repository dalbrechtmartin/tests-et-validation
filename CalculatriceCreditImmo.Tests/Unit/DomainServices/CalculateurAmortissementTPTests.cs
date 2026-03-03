using CalculatriceCreditImmo.Domain.DomainServices;
using CalculatriceCreditImmo.Domain.Factories.BaremeTaux;
using CalculatriceCreditImmo.Tests.Common.Fixtures;
using Xunit.Abstractions;

namespace CalculatriceCreditImmo.Tests.Unit.DomainServices
{
    public class CalculateurAmortissementTPTests
    {
        private readonly ITestOutputHelper _output;

        public CalculateurAmortissementTPTests(ITestOutputHelper output)
        {
            _output = output;
        }

        #region Données de test paramétrées

        /// <summary>
        /// Fournit les scénarios Ingénieur pour TOUTES les années.
        /// </summary>
        public static IEnumerable<object[]> ObtenirScenariosIngenieurParAnnee()
            => ScenarioTPFactory.CreerScenarioTPIngenieurPourToutesLesAnnees()
                .Select(scenario => new object[] { scenario });

        /// <summary>
        /// Fournit les scénarios Pilote pour TOUTES les années.
        /// </summary>
        public static IEnumerable<object[]> ObtenirScenariosPiloteParAnnee()
            => ScenarioTPFactory.CreerScenarioTPPilotePourToutesLesAnnees()
                .Select(scenario => new object[] { scenario });

        #endregion

        #region Tests Q1-Q5 : Scénario Ingénieur

        /// <summary>
        /// Test paramétrisé pour les questions Q1-Q5 (Scénario Ingénieur)
        /// </summary>
        [Theory(DisplayName = "Q1-Q5 : Scénario Ingénieur - Vérifier tous les montants")]
        [MemberData(nameof(ObtenirScenariosIngenieurParAnnee))]
        public void Q1_A_Q5_IngenieurCalculs_RetourneMontantsValides(Scenario scenario)
        {
            // ARRANGE
            var baremeTaux = BaremeTauxFactory.CreerBareme(scenario.AnneeTaux);
            var calculateur = new CalculateurAmortissement(baremeTaux);

            // ACT
            var resultat = calculateur.Calculer(scenario.Pret, scenario.Emprunteur);
            var resultat10Ans = calculateur.Calculer(scenario.Pret, scenario.Emprunteur, anneesCibles: 10);

            // ASSERT - Q1 : Mensualité globale
            Assert.True(resultat.PrixGlobalMensualite > 0, "Q1 : Mensualité doit être positive");

            // ASSERT - Q2 : Assurance mensuelle
            Assert.True(resultat.MontantMensuelAssurance > 0, "Q2 : Assurance mensuelle doit être positive");

            // ASSERT - Q3 : Total intérêts
            Assert.True(resultat.MontantTotalInterets > 0, "Q3 : Total intérêts doit être positive");

            // ASSERT - Q4 : Total assurance
            Assert.True(resultat.MontantTotalAssurance > 0, "Q4 : Total assurance doit être positive");

            // ASSERT - Q5 : Capital remboursé à 10 ans
            Assert.True(resultat10Ans.CapitalRembourseALaDateCible > 0, "Q5 : Capital remboursé doit être positif");
            Assert.True(resultat10Ans.CapitalRembourseALaDateCible < scenario.Pret.Capital, 
                "Q5 : Capital remboursé doit être < capital initial");

            _output.WriteLine($"=== {scenario} ===");
            _output.WriteLine($"Q1 - Mensualité globale: {resultat.PrixGlobalMensualite:F2}€/mois");
            _output.WriteLine($"Q2 - Assurance mensuelle: {resultat.MontantMensuelAssurance:F2}€/mois");
            _output.WriteLine($"Q3 - Total intérêts: {resultat.MontantTotalInterets:F2}€");
            _output.WriteLine($"Q4 - Total assurance: {resultat.MontantTotalAssurance:F2}€");
            _output.WriteLine($"Q5 - Capital remboursé (10 ans): {resultat10Ans.CapitalRembourseALaDateCible:F2}€");
        }

        #endregion

        #region Tests Q6-Q10 : Scénario Pilote

        /// <summary>
        /// Test paramétrisé pour les questions Q6-Q10 (Scénario Pilote)
        /// </summary>
        [Theory(DisplayName = "Q6-Q10 : Scénario Pilote - Vérifier tous les montants")]
        [MemberData(nameof(ObtenirScenariosPiloteParAnnee))]
        public void Q6_A_Q10_PiloteCalculs_RetourneMontantsValides(Scenario scenario)
        {
            // ARRANGE
            var baremeTaux = BaremeTauxFactory.CreerBareme(scenario.AnneeTaux);
            var calculateur = new CalculateurAmortissement(baremeTaux);

            // ACT
            var resultat = calculateur.Calculer(scenario.Pret, scenario.Emprunteur);
            var resultat10Ans = calculateur.Calculer(scenario.Pret, scenario.Emprunteur, anneesCibles: 10);

            // ASSERT - Q6 : Mensualité globale
            Assert.True(resultat.PrixGlobalMensualite > 0, "Q6 : Mensualité doit être positive");

            // ASSERT - Q7 : Assurance mensuelle
            Assert.True(resultat.MontantMensuelAssurance > 0, "Q7 : Assurance mensuelle doit être positive");

            // ASSERT - Q8 : Total intérêts
            Assert.True(resultat.MontantTotalInterets > 0, "Q8 : Total intérêts doit être positive");

            // ASSERT - Q9 : Total assurance
            Assert.True(resultat.MontantTotalAssurance > 0, "Q9 : Total assurance doit être positive");

            // ASSERT - Q10 : Capital remboursé à 10 ans
            Assert.True(resultat10Ans.CapitalRembourseALaDateCible > 0, "Q10 : Capital remboursé doit être positif");
            Assert.True(resultat10Ans.CapitalRembourseALaDateCible < scenario.Pret.Capital, 
                "Q10 : Capital remboursé doit être < capital initial");

            _output.WriteLine($"=== {scenario} ===");
            _output.WriteLine($"Q6 - Mensualité globale: {resultat.PrixGlobalMensualite:F2}€/mois");
            _output.WriteLine($"Q7 - Assurance mensuelle: {resultat.MontantMensuelAssurance:F2}€/mois");
            _output.WriteLine($"Q8 - Total intérêts: {resultat.MontantTotalInterets:F2}€");
            _output.WriteLine($"Q9 - Total assurance: {resultat.MontantTotalAssurance:F2}€");
            _output.WriteLine($"Q10 - Capital remboursé (10 ans): {resultat10Ans.CapitalRembourseALaDateCible:F2}€");
        }

        #endregion
    }
}
