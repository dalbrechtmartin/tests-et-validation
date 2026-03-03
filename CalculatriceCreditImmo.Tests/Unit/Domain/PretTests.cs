using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Tests.Unit.Domain
{
    public class PretTests
    {
        #region Tests de construction valide

        [Theory(DisplayName = "Construction - Paramètres valides avec tous les niveaux de taux")]
        [InlineData(175000, 25, NiveauTaux.BonTaux)]           // Q1-Q5 : Ingénieur
        [InlineData(200000, 15, NiveauTaux.TresBonTaux)]       // Q6-Q10 : Pilote
        [InlineData(50001, 9, NiveauTaux.ExcellentTaux)]       // Cas limites
        [InlineData(100000, 20, NiveauTaux.BonTaux)]           // Cas standard
        public void Constructor_AvecParametresValides_CreePretValide(double capital, int duree, NiveauTaux taux)
        {
            // ARRANGE & ACT
            var pret = new Pret(capital, duree, taux);

            // ASSERT - Vérifier tous les paramètres
            Assert.NotNull(pret);
            Assert.Equal(capital, pret.Capital);
            Assert.Equal(duree, pret.DureeEnAnnees);
            Assert.Equal(taux, pret.NiveauTaux);
            
            // ASSERT - Vérifier le calcul de DureeEnMois
            Assert.Equal(duree * 12, pret.DureeEnMois);
        }

        #endregion

        #region Tests de validation du capital

        [Theory(DisplayName = "Validation - Capital invalide (≤ 50000€)")]
        [InlineData(50000)]     // Limite exacte : doit échouer
        [InlineData(49999)]     // < Limite : doit échouer
        [InlineData(10000)]     // Bien < Limite : doit échouer
        [InlineData(0)]         // Cas extrême : doit échouer
        public void Constructor_AvecCapitalInvalide_LevelArgumentException(double capitalInvalide)
        {
            // ARRANGE & ACT & ASSERT
            var exception = Assert.Throws<ArgumentException>(
                () => new Pret(capitalInvalide, 15, NiveauTaux.BonTaux));
            
            // Vérifier le message d'erreur
            Assert.Contains("50.000", exception.Message);
        }

        [Fact(DisplayName = "Validation - Capital juste valide (50001€)")]
        public void Constructor_AvecCapitalJusteValide_CreePretValide()
        {
            // ARRANGE & ACT
            var pret = new Pret(50001, 15, NiveauTaux.BonTaux);

            // ASSERT
            Assert.NotNull(pret);
            Assert.Equal(50001, pret.Capital);
        }

        #endregion

        #region Tests de validation de la durée

        [Theory(DisplayName = "Validation - Durée invalide")]
        [InlineData(8)]         // < Limite inférieure : doit échouer
        [InlineData(6)]         // Bien < Limite : doit échouer
        [InlineData(26)]        // > Limite supérieure : doit échouer
        [InlineData(50)]        // Bien > Limite : doit échouer
        public void Constructor_AvecDureeInvalide_LevelArgumentException(int dureeInvalide)
        {
            // ARRANGE & ACT & ASSERT
            var exception = Assert.Throws<ArgumentException>(
                () => new Pret(100000, dureeInvalide, NiveauTaux.BonTaux));
            
            // Vérifier le message d'erreur
            Assert.Contains("entre 9 et 25 ans", exception.Message);
        }

        [Theory(DisplayName = "Validation - Durée aux limites (9 et 25 ans)")]
        [InlineData(9)]         // Limite inférieure : doit réussir
        [InlineData(25)]        // Limite supérieure : doit réussir
        public void Constructor_AvecDureeLimites_CreePretValide(int duree)
        {
            // ARRANGE & ACT
            var pret = new Pret(175000, duree, NiveauTaux.BonTaux);

            // ASSERT
            Assert.NotNull(pret);
            Assert.Equal(duree, pret.DureeEnAnnees);
            Assert.Equal(duree * 12, pret.DureeEnMois);
        }

        #endregion

        #region Tests de cas limites combinés

        [Fact(DisplayName = "Cas limites - Capital 50001€ et durée 9 ans")]
        public void Constructor_AvecCasLimitesInferieurs_CreePretValide()
        {
            // ARRANGE & ACT
            var pret = new Pret(50001, 9, NiveauTaux.BonTaux);

            // ASSERT
            Assert.NotNull(pret);
            Assert.Equal(50001, pret.Capital);
            Assert.Equal(9, pret.DureeEnAnnees);
            Assert.Equal(108, pret.DureeEnMois); // 9 * 12
        }

        [Fact(DisplayName = "Cas limites - Capital élevé et durée 25 ans")]
        public void Constructor_AvecCasLimitesSuperieur_CreePretValide()
        {
            // ARRANGE & ACT
            var pret = new Pret(500000, 25, NiveauTaux.ExcellentTaux);

            // ASSERT
            Assert.NotNull(pret);
            Assert.Equal(500000, pret.Capital);
            Assert.Equal(25, pret.DureeEnAnnees);
            Assert.Equal(300, pret.DureeEnMois); // 25 * 12
            Assert.Equal(NiveauTaux.ExcellentTaux, pret.NiveauTaux);
        }

        #endregion

        #region Tests de tous les niveaux de taux

        [Theory(DisplayName = "NiveauTaux - Tous les niveaux sont acceptés")]
        [InlineData(NiveauTaux.BonTaux)]
        [InlineData(NiveauTaux.TresBonTaux)]
        [InlineData(NiveauTaux.ExcellentTaux)]
        public void Constructor_AvecTousLesNiveauTaux_CreePretValide(NiveauTaux taux)
        {
            // ARRANGE & ACT
            var pret = new Pret(175000, 20, taux);

            // ASSERT
            Assert.NotNull(pret);
            Assert.Equal(taux, pret.NiveauTaux);
        }

        #endregion

        #region Tests de calcul DureeEnMois

        [Theory(DisplayName = "Calcul - DureeEnMois calculée correctement")]
        [InlineData(9, 108)]      // 9 * 12
        [InlineData(15, 180)]     // 15 * 12
        [InlineData(20, 240)]     // 20 * 12
        [InlineData(25, 300)]     // 25 * 12
        public void DureeEnMois_CalculeCorrectement(int dureeEnAnnees, int dureeEnMoisAttendue)
        {
            // ARRANGE & ACT
            var pret = new Pret(100000, dureeEnAnnees, NiveauTaux.BonTaux);

            // ASSERT
            Assert.Equal(dureeEnMoisAttendue, pret.DureeEnMois);
        }

        #endregion
    }
}
