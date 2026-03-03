using CalculatriceCreditImmo.Domain.Enums;

namespace CalculatriceCreditImmo.Domain.Factories
{
    public interface IBaremeTaux
    {
        double ObtenirTaux(NiveauTaux niveau, int dureeEnAnnees);
    }
}
