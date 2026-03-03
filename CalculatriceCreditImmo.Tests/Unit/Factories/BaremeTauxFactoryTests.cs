using CalculatriceCreditImmo.Domain.Enums;
using CalculatriceCreditImmo.Domain.Factories;
using CalculatriceCreditImmo.Domain.Factories.BaremeTaux;
using CalculatriceCreditImmo.Domain.Factories.BaremeTaux.Baremes;

namespace CalculatriceCreditImmo.Tests.Unit.Factories
{
    public class BaremeTauxFactoryTests
    {
        #region Tests de création par année - Validation des types

        [Theory(DisplayName = "CreerBareme - Toutes les années supportées retournent le type correct")]
        [InlineData(AnneeTaux.Taux2020, typeof(BaremeTaux2020))]
        [InlineData(AnneeTaux.Taux2026, typeof(BaremeTaux2026))]
        public void CreerBareme_AvecAnneeValide_RetourneBaremeCorrect(AnneeTaux annee, Type typeAttendu)
        {
            // ACT
            var bareme = BaremeTauxFactory.CreerBareme(annee);

            // ASSERT
            Assert.NotNull(bareme);
            Assert.IsType(typeAttendu, bareme);
        }

        #endregion

        #region Tests de non-nullité

        [Theory(DisplayName = "CreerBareme - Aucun barème retourné n'est null")]
        [InlineData(AnneeTaux.Taux2020)]
        [InlineData(AnneeTaux.Taux2026)]
        public void CreerBareme_RetourneJamaisNull(AnneeTaux annee)
        {
            // ACT
            var bareme = BaremeTauxFactory.CreerBareme(annee);

            // ASSERT
            Assert.NotNull(bareme);
        }

        #endregion

        #region Tests d'interface IBaremeTaux

        [Theory(DisplayName = "CreerBareme - Tous les barèmes implémentent IBaremeTaux")]
        [InlineData(AnneeTaux.Taux2020)]
        [InlineData(AnneeTaux.Taux2026)]
        public void CreerBareme_ImplementeInterfaceIBaremeTaux(AnneeTaux annee)
        {
            // ACT
            var bareme = BaremeTauxFactory.CreerBareme(annee);

            // ASSERT
            Assert.IsAssignableFrom<IBaremeTaux>(bareme);
        }

        #endregion
    }
}
