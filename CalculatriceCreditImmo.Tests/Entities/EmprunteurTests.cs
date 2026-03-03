using CalculatriceCreditImmo.Domain.Builders;
using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;
using System.ComponentModel.DataAnnotations;

namespace CalculatriceCreditImmo.Tests.Entities
{
    public class EmprunteurTests
    {
        [Fact(DisplayName = "Taux d'assurance - Cumul de conditions calcule le bon taux")]
        public void TauxAssurance_CumulConditions_CalculeLeBonTaux()
        {
            // ARRANGE
            EmprunteurBuilder builder = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Cardiaque());

            // ACT
            Emprunteur emprunteur = builder.Build();

            // ASSERT
            // Base (0.30) + Fumeur (0.15) + Cardiaque (0.30) - Ingenieur (0.05) = 0.70%
            Assert.Equal(0.70, emprunteur.TauxAssurance, 2);
        }

        [Fact(DisplayName = "Taux d'assurance - Profil standard retourne le taux de base")]
        public void TauxAssurance_ProfilStandard_RetourneTauxDeBase()
        {
            // ARRANGE
            var emprunteur = new EmprunteurBuilder().Build();

            // ASSERT
            Assert.Equal(0.30, emprunteur.TauxAssurance, 2);
        }

        [Fact(DisplayName = "Taux d'assurance - Cumul de bonus ne retourne jamais un taux négatif")]
        public void TauxAssurance_CumulBonus_RetourneZeroPasNegatif()
        {
            // ARRANGE : Forcer cumul négatif
            var emprunteur = new EmprunteurBuilder()
                .AjouterCondition(new Sportif()) // -0.05
                .AjouterCondition(new Sportif()) 
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .Build();

            // ASSERT
            Assert.True(emprunteur.TauxAssurance >= 0, "Le taux d'assurance ne doit jamais être négatif.");
        }
    }
}
