using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Tests.Common.Fixtures
{
    public class Scenario
    {
        public string Nom { get; private set; }
        public Pret Pret { get; private set; }
        public Emprunteur Emprunteur { get; private set; }
        public AnneeTaux AnneeTaux { get; private set; }

        public Scenario(string nom, Pret pret, Emprunteur emprunteur, AnneeTaux anneeTaux = AnneeTaux.Taux2020)
        {
            Nom = nom ?? throw new ArgumentNullException(nameof(nom));
            Pret = pret ?? throw new ArgumentNullException(nameof(pret));
            Emprunteur = emprunteur ?? throw new ArgumentNullException(nameof(emprunteur));
            AnneeTaux = anneeTaux;
        }

        public override string ToString()
        {
            return $"{Nom} ({AnneeTaux})";
        }
    }
}
