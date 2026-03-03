using CalculatriceCreditImmo.Domain.Entities;

namespace CalculatriceCreditImmo.Tests.Common.Fixtures.Strategies
{
    public interface IScenario
    {
        string Nom { get; }
        Pret CreerPret();
        Emprunteur CreerEmprunteur();
    }
}
