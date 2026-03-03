using CalculatriceCreditImmo.Domain.Builders;
using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.Enums;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;

namespace CalculatriceCreditImmo.Tests.Common.Fixtures.Strategies
{
    /// <summary>
    /// Scénario TP Séance 2 - Questions 1-5
    /// Emprunteur : Ingénieur informatique fumeur atteint de troubles cardiaques
    /// Capital : 175.000€
    /// Durée : 25 ans
    /// Taux : BonTaux
    /// 
    /// Questions associées :
    /// Q1 : Quel est le prix global de la mensualité ?
    /// Q2 : Quel est le montant de la cotisation mensuelle d'assurance ?
    /// Q3 : Quel est le montant total des intérêts remboursés ?
    /// Q4 : Quel est le montant total de l'assurance ?
    /// Q5 : Quel montant du capital a été remboursé au bout de 10 ans ?
    /// </summary>
    public class ScenarioTPS2Ingenieur : IScenario
    {
        public string Nom => "TP Séance 2 - Ingénieur (Q1-Q5)";

        public Pret CreerPret()
        {
            return new Pret(175000, 25, NiveauTaux.BonTaux);
        }

        public Emprunteur CreerEmprunteur()
        {
            return new EmprunteurBuilder()
                .AjouterProfession(new IngenieurInformatique())
                .AjouterCondition(new Fumeur())
                .AjouterCondition(new Cardiaque())
                .Build();
        }
    }

    /// <summary>
    /// Scénario TP Séance 2 - Questions 6-10
    /// Emprunteur : Pilote de chasse sportif en bonne santé
    /// Capital : 200.000€
    /// Durée : 15 ans
    /// Taux : TresBonTaux
    /// 
    /// Questions associées :
    /// Q6 : Quel est le prix global de la mensualité ?
    /// Q7 : Quel est le montant de la cotisation mensuelle d'assurance ?
    /// Q8 : Quel est le montant total des intérêts remboursés ?
    /// Q9 : Quel est le montant total de l'assurance ?
    /// Q10 : Quel montant du capital a été remboursé au bout de 10 ans ?
    /// </summary>
    public class ScenarioTPS2Pilote : IScenario
    {
        public string Nom => "TP Séance 2 - Pilote de chasse (Q6-Q10)";

        public Pret CreerPret()
        {
            return new Pret(200000, 15, NiveauTaux.TresBonTaux);
        }

        public Emprunteur CreerEmprunteur()
        {
            return new EmprunteurBuilder()
                .AjouterProfession(new PiloteDeChasse())
                .AjouterCondition(new Sportif())
                .Build();
        }
    }
}
