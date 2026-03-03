using CalculatriceCreditImmo.Domain.Builders;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types;
using CalculatriceCreditImmo.Domain.Strategies.Professions;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;

namespace CalculatriceCreditImmo.Tests.Unit.Domain
{
    public class EmprunteurTests
    {
        #region Tests de construction valide avec professions variées

        [Theory(DisplayName = "Construction - Professions variées")]
        [InlineData(typeof(IngenieurInformatique), 0)]       // Profession seule
        [InlineData(typeof(PiloteDeChasse), 0)]              // Profession seule
        [InlineData(typeof(ProfessionStandard), 0)]          // Profession seule
        public void Constructor_AvecProfessionsVariees_CreEmprunteurValide(Type professionType, int conditionsCount)
        {
            // ARRANGE & ACT
            var profession = (IProfession)Activator.CreateInstance(professionType)!;
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(profession)
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur);
            Assert.NotNull(emprunteur.Profession);
            Assert.Equal(professionType.Name, emprunteur.Profession.GetType().Name);
            Assert.Equal(conditionsCount, emprunteur.ConditionsEmprunteur.Count);
            Assert.True(emprunteur.TauxAssurance > 0);
        }

        #endregion

        #region Tests de construction avec conditions variées

        [Theory(DisplayName = "Construction - Conditions variées")]
        [InlineData(typeof(Fumeur))]
        [InlineData(typeof(Cardiaque))]
        [InlineData(typeof(Sportif))]
        public void Constructor_AvecConditionsVariees_CreEmprunteurValide(Type conditionType)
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
            Assert.True(emprunteur.TauxAssurance > 0);
        }

        #endregion

        #region Tests de calcul du taux d'assurance - Valeurs exactes

        [Fact(DisplayName = "Taux d'assurance - Taux par défaut (ProfessionStandard)")]
        public void TauxAssurance_ProfessionStandard_RetourneTauxParDefaut()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new ProfessionStandard())
                .Build();

            // ASSERT
            Assert.Equal(0.30, emprunteur.TauxAssurance, 2);
        }

        [Fact(DisplayName = "Taux d'assurance - Ingénieur + Fumeur = 0.40")]
        public void TauxAssurance_IngenieurEtFumeur_RetourneTaux0_40()
        {
            // ARRANGE & ACT
            // Base (0.30) + Fumeur (0.15) - Ingenieur (0.05) = 0.40
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .Build();

            // ASSERT
            Assert.Equal(0.40, emprunteur.TauxAssurance, 2);
        }

        [Fact(DisplayName = "Taux d'assurance - Ingénieur + Fumeur + Cardiaque = 0.70")]
        public void TauxAssurance_IngenieurFumeurCardiaque_RetourneTaux0_70()
        {
            // ARRANGE & ACT
            // Base (0.30) + Fumeur (0.15) + Cardiaque (0.30) - Ingenieur (0.05) = 0.70
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Cardiaque())
                .Build();

            // ASSERT
            Assert.Equal(0.70, emprunteur.TauxAssurance, 2);
        }

        #endregion

        #region Tests de cas limites - Taux négatif → 0

        [Fact(DisplayName = "Taux d'assurance - Protection taux négatif")]
        public void TauxAssurance_CumulBonus_RetourneZeroPasNegatif()
        {
            // ARRANGE : Forcer cumul négatif
            // Base (0.30) - 6 × Sportif (-0.05 × 6 = -0.30) = 0.00
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new ProfessionStandard())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .AjouterCondition(new Sportif())
                .Build();

            // ASSERT
            Assert.True(emprunteur.TauxAssurance >= 0, "Le taux d'assurance ne doit jamais être négatif");
            Assert.Equal(0, emprunteur.TauxAssurance, 2); // Exactement 0
        }

        [Fact(DisplayName = "Taux d'assurance - Cas limite taux = 0")]
        public void TauxAssurance_CumulBonusLimite_RetourneTaux0()
        {
            // ARRANGE : Bonus juste suffisant pour atteindre 0
            // Base (0.30) - Ingenieur (0.05) - Sportif (0.05 × 5) = 0.30 - 0.05 - 0.25 = 0.00
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique()) // -0.05
                .AjouterCondition(new Sportif())                 // -0.05
                .AjouterCondition(new Sportif())                 // -0.05
                .AjouterCondition(new Sportif())                 // -0.05
                .AjouterCondition(new Sportif())                 // -0.05
                .AjouterCondition(new Sportif())                 // -0.05
                .Build();

            // ASSERT
            Assert.Equal(0, emprunteur.TauxAssurance, 2);
        }

        #endregion

        #region Tests de méthode ObtenirTauxAssurance

        [Fact(DisplayName = "ObtenirTauxAssurance - Cohérence avec propriété")]
        public void ObtenirTauxAssurance_RetourneMemeValeurQuePropriaete()
        {
            // ARRANGE
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .Build();

            // ACT
            var tauxMethode = emprunteur.ObtenirTauxAssurance();
            var tauxPropriete = emprunteur.TauxAssurance;

            // ASSERT
            Assert.Equal(tauxMethode, tauxPropriete);
            Assert.True(tauxMethode > 0);
            Assert.True(tauxMethode < 5);
        }

        #endregion

        #region Tests de construction - Cas spéciaux

        [Fact(DisplayName = "Construction - Sans profession explicite")]
        public void Constructor_SansProfessionExplicite_UtiliseProfessionParDefaut()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .Build();

            // ASSERT
            Assert.NotNull(emprunteur.Profession);
            Assert.IsType<ProfessionStandard>(emprunteur.Profession);
            Assert.Equal(0.30, emprunteur.TauxAssurance, 2);
        }

        [Fact(DisplayName = "Propriétés - Conditions immuables")]
        public void Proprietes_ConditionsImmuables()
        {
            // ARRANGE & ACT
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(new ProfessionStandard())
                .AjouterCondition(new Fumeur())
                .Build();

            // ASSERT - Les conditions sont une IReadOnlyList
            Assert.IsAssignableFrom<IReadOnlyList<IConditionAssurance>>(emprunteur.ConditionsEmprunteur);
            Assert.Single(emprunteur.ConditionsEmprunteur);
            
            // Vérifier qu'on ne peut pas modifier la liste
            Assert.Throws<NotSupportedException>(() => 
                ((IList<IConditionAssurance>)emprunteur.ConditionsEmprunteur).Add(new Cardiaque()));
        }

        [Fact(DisplayName = "Propriétés - Profession immuable")]
        public void Proprietes_ProfessionImmuable()
        {
            // ARRANGE & ACT
            var profession = new IngenieurInformatique();
            var emprunteur = new EmprunteurBuilder()
                .AjouterProfession(profession)
                .Build();

            // ASSERT
            Assert.Equal(profession.GetType(), emprunteur.Profession.GetType());
            // La propriété Profession n'a que un getter
            // Impossible de faire: emprunteur.Profession = new ProfessionStandard();
        }

        #endregion
    }
}
