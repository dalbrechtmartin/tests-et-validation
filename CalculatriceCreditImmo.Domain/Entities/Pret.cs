using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Domain.Entities
{
    public class Pret
    {
        public double Capital { get; private set; }
        public int DureeEnAnnees { get; private set; }
        public NiveauTaux NiveauTaux { get; private set; }
        public int DureeEnMois => DureeEnAnnees * 12;

        public Pret(double capital, int dureeeEnAnnees, NiveauTaux niveauTaux)
        {
            (bool EstValide, string MessageErreur) validationDuPret = ValidationDuPret(capital, dureeeEnAnnees);

            if (!validationDuPret.EstValide)
            {
                throw new ArgumentException(validationDuPret.MessageErreur);
            }
            else
            {
                Capital = capital;
                DureeEnAnnees = dureeeEnAnnees;
                NiveauTaux = niveauTaux;
            }
        }

        private static (bool, string) ValidationDuPret(double capital, int duree)
        {
            if (capital <= 50000)
            {
                return (false, "Le capital doit être supérieur à 50.000 euros.");
            }

            if (duree < 9 || duree > 25)
            {
                return (false, "La durée doit être comprise entre 9 et 25 ans.");
            }

            return (true, string.Empty);
        }

    }
}
