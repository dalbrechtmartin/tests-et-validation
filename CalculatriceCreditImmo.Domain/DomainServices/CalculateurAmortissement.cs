using CalculatriceCreditImmo.Domain.Factories;
using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.ValueObjects;
using CalculatriceCreditImmo.Domain.Factories.BaremeTaux;

namespace CalculatriceCreditImmo.Domain.DomainServices
{
    public class CalculateurAmortissement
    {
        private readonly IBaremeTaux _baremeTaux;

        public CalculateurAmortissement(IBaremeTaux baremeTaux)
        {
            _baremeTaux = baremeTaux ?? throw new ArgumentNullException(nameof(baremeTaux));
        }

        public ResultatSimulation Calculer(Pret pret, Emprunteur emprunteur, int anneesCibles = 10)
        {
            double tauxNominalAnnuel = _baremeTaux.ObtenirTaux(pret.NiveauTaux, pret.DureeEnAnnees);
            return CalculerAvecTaux(pret, emprunteur, tauxNominalAnnuel, anneesCibles);
        }

        public ResultatSimulation CalculerAvecTaux(Pret pret, Emprunteur emprunteur, double tauxNominalAnnuel, int anneesCibles = 10)
        {
            double tauxMensuelPret = CalculerTauxMensuel(tauxNominalAnnuel);
            double tauxAnnuelAssurance = emprunteur.TauxAssurance / 100;

            double mensualiteAssurance = CalculerMensualiteAssurance(pret.Capital, tauxAnnuelAssurance);
            double mensualitePret = CalculerMensualitePret(pret.Capital, tauxMensuelPret, pret.DureeEnMois);

            return new ResultatSimulation
            {
                MensualitePretHorsAssurance = mensualitePret,
                MontantMensuelAssurance = mensualiteAssurance,
                MontantTotalAssurance = mensualiteAssurance * pret.DureeEnMois,
                MontantTotalInterets = CalculerTotalInterets(mensualitePret, pret.DureeEnMois, pret.Capital),

                CapitalRembourseALaDateCible = SimulerAmortissement(pret, tauxMensuelPret, mensualitePret, anneesCibles)
            };
        }

        private static double CalculerTauxMensuel(double tauxNominalAnnuel)
        {
            return (tauxNominalAnnuel / 100) / 12;
        }

        private static double CalculerMensualiteAssurance(double capital, double tauxAnnuelAssurance)
        {
            return (capital * tauxAnnuelAssurance) / 12;
        }

        private static double CalculerMensualitePret(double capital, double tauxMensuel, int dureeEnMois)
        {
            double denominateur = 1 - Math.Pow(1 + tauxMensuel, -dureeEnMois);
            return (capital * tauxMensuel) / denominateur;
        }

        private static double CalculerTotalInterets(double mensualite, int dureeEnMois, double capitalDeDepart)
        {
            return (mensualite * dureeEnMois) - capitalDeDepart;
        }

        private static double SimulerAmortissement(Pret pret, double tauxMensuel, double mensualite, int anneesCibles)
        {
            double capitalRestant = pret.Capital;
            double capitalRembourseTotal = 0;
            int moisCibles = anneesCibles * 12;

            for (int mois = 1; mois <= moisCibles; mois++)
            {
                double interetsDuMois = capitalRestant * tauxMensuel;
                double partCapitalRembourse = mensualite - interetsDuMois;

                capitalRembourseTotal += partCapitalRembourse;
                capitalRestant -= partCapitalRembourse;

                if (capitalRestant <= 0)
                {
                    break;
                }
            }

            return capitalRembourseTotal;
        }
    }
}
