namespace CalculatriceCreditImmo.Domain.ValueObjects
{
    public class ResultatSimulation
    {
        public double MensualitePretHorsAssurance { get; set; }
        public double MontantMensuelAssurance { get; set; }
        public double PrixGlobalMensualite => MensualitePretHorsAssurance + MontantMensuelAssurance;

        public double MontantTotalInterets { get; set; }
        public double MontantTotalAssurance { get; set; }

        public double CapitalRembourseALaDateCible { get; set; }
    }
}
