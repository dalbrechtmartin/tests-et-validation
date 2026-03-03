using CalculatriceCreditImmo.Domain.Builders;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types;
using CalculatriceCreditImmo.Domain.Strategies.Professions;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;

namespace CalculatriceCreditImmo.Tests.Unit.Builders
{
    public class EmprunteurBuilderTests
    {
        #region Tests de fluent interface - Tous les retours de méthode

        [Fact(DisplayName = "Builder fluent - AjouterProfession retourne this")]
        public void AjouterProfession_RetourneMeme()
        {
            // ARRANGE
            var builder = new EmprunteurBuilder();

            // ACT
            var result = builder.AjouterProfession(new IngenieurInformatique());

            // ASSERT
            Assert.NotNull(result);
            Assert.Same(builder, result); // Même instance pour chaînage
        }

        [Fact(DisplayName = "Builder fluent - AjouterCondition retourne this")]
        public void AjouterCondition_RetourneMeme()
        {
            // ARRANGE
            var builder = new EmprunteurBuilder();

            // ACT
            var result = builder.AjouterCondition(new Fumeur());

            // ASSERT
            Assert.NotNull(result);
            Assert.Same(builder, result); // Même instance pour chaînage
        }

        #endregion

        #region Tests de chaînage - Fluent interface complète

        [Fact(DisplayName = "Fluent - Chaîner AjouterProfession + AjouterCondition × 2 + Build")]
        public void Builder_ChainerAppels_CreEmprunteurValide()
        {
            // ARRANGE & ACT - Chaînage fluent complet
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Cardiaque())
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.NotNull(emprunteur.Profession);
            Assert.Equal(2, emprunteur.ConditionsEmprunteur.Count);
        }

        [Fact(DisplayName = "Fluent - Ajouter plusieurs conditions successivement")]
        public void Builder_AjouterMultiplesConditions_CreEmprunteurValide()
        {
            // ARRANGE
            var builder = new EmprunteurBuilder()
                .AjouterProfession(new PiloteDeChasse());

            // ACT - Ajouter conditions après avoir créé le builder
            var emprunteur = builder
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Fumeur())
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.Equal(2, emprunteur.ConditionsEmprunteur.Count);
        }

        #endregion

        #region Tests de construction - Cas valides

        [Fact(DisplayName = "Construction - Profession seule (sans conditions)")]
        public void Builder_UniquementProfession_CreEmprunteurValide()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new ProfessionStandard())
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.NotNull(emprunteur.Profession);
            Assert.Empty(emprunteur.ConditionsEmprunteur);
        }

        [Fact(DisplayName = "Construction - Profession par défaut (sans appel AjouterProfession)")]
        public void Builder_SansProfessionExplicite_UtiliseProfessionParDefaut()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.NotNull(emprunteur.Profession);
            Assert.IsType<ProfessionStandard>(emprunteur.Profession);
            Assert.Empty(emprunteur.ConditionsEmprunteur);
        }

        #endregion

        #region Tests de remplacement - Comportement du builder

        [Fact(DisplayName = "Remplacement - Deuxième AjouterProfession remplace la première")]
        public void AjouterProfession_Deux_Remplace()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterProfession(new PiloteDeChasse())
                .Build();

            // ASSERT - La deuxième profession remplace la première
            Assert.IsType<PiloteDeChasse>(emprunteur.Profession);
            Assert.NotEqual(typeof(IngenieurInformatique).Name, emprunteur.Profession.GetType().Name);
        }

        [Fact(DisplayName = "Accumulation - Les conditions s'accumulent (ne se remplacent pas)")]
        public void AjouterCondition_Plusieurs_Accumulent()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Cardiaque())
                .AjouterCondition(new Sportif())
                .Build();

            // ASSERT - Les trois conditions sont présentes
            Assert.Equal(3, emprunteur.ConditionsEmprunteur.Count);
        }

        #endregion

        #region Tests d'ordre - Conditions préservées

        [Fact(DisplayName = "Ordre - L'ordre des conditions est préservé")]
        public void AjouterCondition_Ordre_PreserveOrdre()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Cardiaque())
                .AjouterCondition(new Sportif())
                .Build();

            // ASSERT - Vérifier l'ordre exact
            Assert.IsType<Fumeur>(emprunteur.ConditionsEmprunteur[0]);
            Assert.IsType<Cardiaque>(emprunteur.ConditionsEmprunteur[1]);
            Assert.IsType<Sportif>(emprunteur.ConditionsEmprunteur[2]);
        }

        [Fact(DisplayName = "Accumulation - Même condition ajoutée 2 fois")]
        public void AjouterCondition_Dupliquee_Ajoute2Fois()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Fumeur())
                .Build();

            // ASSERT - Les deux instances de Fumeur sont présentes
            Assert.Equal(2, emprunteur.ConditionsEmprunteur.Count);
            Assert.IsType<Fumeur>(emprunteur.ConditionsEmprunteur[0]);
            Assert.IsType<Fumeur>(emprunteur.ConditionsEmprunteur[1]);
        }

        #endregion

        #region Tests de réutilisabilité - Builder réutilisable

        [Fact(DisplayName = "Réutilisabilité - Builder réutilisable après Build")]
        public void Builder_Reutilisable_ApresMultipleBuild()
        {
            // ARRANGE
            var builder = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur());

            // ACT - Build deux fois
            var emprunteur1 = builder.Build();
            var emprunteur2 = builder.Build();

            // ASSERT - Les deux emprunteurs sont valides
            Assert.NotNull(emprunteur1);
            Assert.NotNull(emprunteur2);
            Assert.Single(emprunteur1.ConditionsEmprunteur);
            Assert.Single(emprunteur2.ConditionsEmprunteur);
        }

        [Fact(DisplayName = "Instances - Build crée de nouvelles instances distinctes")]
        public void Builder_Build_CreNouvelleInstance()
        {
            // ARRANGE
            var builder = new EmprunteurBuilder()
                .AjouterProfession(new ProfessionStandard());

            // ACT
            var emprunteur1 = builder.Build();
            var emprunteur2 = builder.Build();

            // ASSERT - Instances différentes
            Assert.NotSame(emprunteur1, emprunteur2);
        }

        #endregion

        #region Tests des professions variées

        [Theory(DisplayName = "Professions - Toutes les professions acceptées")]
        [InlineData(typeof(IngenieurInformatique))]
        [InlineData(typeof(PiloteDeChasse))]
        [InlineData(typeof(ProfessionStandard))]
        public void AjouterProfession_ProfessionsVariees_CreEmprunteurValide(Type professionType)
        {
            // ARRANGE & ACT
            var profession = (IProfession)Activator.CreateInstance(professionType)!;
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(profession)
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.Equal(professionType.Name, emprunteur.Profession.GetType().Name);
        }

        #endregion

        #region Tests des conditions variées

        [Theory(DisplayName = "Conditions - Toutes les conditions acceptées")]
        [InlineData(typeof(Fumeur))]
        [InlineData(typeof(Cardiaque))]
        [InlineData(typeof(Sportif))]
        public void AjouterCondition_ConditionsVariees_CreEmprunteurValide(Type conditionType)
        {
            // ARRANGE & ACT
            var condition = (IConditionAssurance)Activator.CreateInstance(conditionType)!;
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new ProfessionStandard())
                .AjouterCondition(condition)
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.Single(emprunteur.ConditionsEmprunteur);
            Assert.Equal(conditionType.Name, emprunteur.ConditionsEmprunteur[0].GetType().Name);
        }

        #endregion

        #region Tests de cas complexes

        [Fact(DisplayName = "Cas complexe - Remplacement profession + ajout conditions")]
        public void Builder_CasComplexe_Remplacement_Et_Accumulation()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .AjouterProfession(new PiloteDeChasse())  // Remplace Ingénieur par Pilote
                .AjouterCondition(new Cardiaque())        // Ajoute condition
                .Build();

            // ASSERT
            Assert.IsType<PiloteDeChasse>(emprunteur.Profession);
            Assert.Equal(2, emprunteur.ConditionsEmprunteur.Count);
            Assert.IsType<Fumeur>(emprunteur.ConditionsEmprunteur[0]);
            Assert.IsType<Cardiaque>(emprunteur.ConditionsEmprunteur[1]);
        }

        #endregion
    }
}

