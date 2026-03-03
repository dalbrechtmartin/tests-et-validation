using CalculatriceCreditImmo.Domain.Builders;
using CalculatriceCreditImmo.Domain.DomainServices;
using CalculatriceCreditImmo.Domain.Entities;
using CalculatriceCreditImmo.Domain.Enums;
using CalculatriceCreditImmo.Domain.Factories.BaremeTaux;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance;
using CalculatriceCreditImmo.Domain.Strategies.ConditionsAssurance.Types;
using CalculatriceCreditImmo.Domain.Strategies.Professions;
using CalculatriceCreditImmo.Domain.Strategies.Professions.Types;

namespace CalculatriceCreditImmo.UI
{
    public partial class SimulationCreditForm : Form
    {
        public SimulationCreditForm()
        {
            InitializeComponent();
            InitialiserListes();
            ConfigurerComboBoxes();
        }

        private void ConfigurerComboBoxes()
        {
            // Configurer l'affichage des enums avec descriptions
            cmbNiveauTaux.FormattingEnabled = true;
            cmbNiveauTaux.Format += (o, e) =>
            {
                if (e.ListItem is NiveauTaux niveau)
                    e.Value = niveau.GetDescription();
            };

            cmbAnnee.FormattingEnabled = true;
            cmbAnnee.Format += (o, e) =>
            {
                if (e.ListItem is AnneeTaux annee)
                    e.Value = annee.GetDescription();
            };
        }

        private void InitialiserListes()
        {
            // Remplissage des durées MoneyVox
            cmbDuree.Items.Clear();
            cmbDuree.Items.AddRange(new object[] { 7, 10, 15, 20, 25 });
            cmbDuree.SelectedIndex = 2; // 15 ans par défaut

            // Remplissage des années du barème
            cmbAnnee.Items.Clear();
            cmbAnnee.Items.Add(AnneeTaux.Taux2020);
            cmbAnnee.Items.Add(AnneeTaux.Taux2026);
            cmbAnnee.SelectedIndex = 1; // 2026 par défaut

            // Remplissage des niveaux de taux avec description
            cmbNiveauTaux.Items.Clear();
            cmbNiveauTaux.Items.Add(NiveauTaux.BonTaux);
            cmbNiveauTaux.Items.Add(NiveauTaux.TresBonTaux);
            cmbNiveauTaux.Items.Add(NiveauTaux.ExcellentTaux);
            cmbNiveauTaux.SelectedIndex = 0;

            // Remplissage des professions
            cmbProfession.Items.Clear();
            cmbProfession.Items.Add(new IngenieurInformatique());
            cmbProfession.Items.Add(new PiloteDeChasse());
            cmbProfession.Items.Add(new ProfessionStandard());
            cmbProfession.SelectedIndex = 2;

            // Remplissage des conditions (CheckedListBox) avec affichage du taux
            clbConditions.Items.Clear();
            clbConditions.Items.Add(new Fumeur(), false);          // +0.15%
            clbConditions.Items.Add(new Sportif(), false);         // -0.05%
            clbConditions.Items.Add(new Cardiaque(), false);       // +0.30%
            
            // Ajouter les tooltips pour voir l'impact sur le taux
            var toolTip = new ToolTip();
            toolTip.SetToolTip(clbConditions, 
                "Fumeur: +0.15% | Sportif: -0.05% | Cardiaque: +0.30%");
        }

        private void btnCalculer_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbDuree.SelectedItem == null || cmbNiveauTaux.SelectedItem == null || cmbAnnee.SelectedItem == null) return;

                int annees = (int)cmbDuree.SelectedItem;
                double capital = (double)numCapital.Value;
                var niveauTaux = (NiveauTaux)cmbNiveauTaux.SelectedItem;
                var anneeTaux = (AnneeTaux)cmbAnnee.SelectedItem;

                var pret = new Pret(capital, annees, niveauTaux);

                // Créer le calculateur avec le barème de l'année sélectionnée
                var baremeTaux = BaremeTauxFactory.CreerBareme(anneeTaux);
                var calculateur = new CalculateurAmortissement(baremeTaux);

                // Construction de l'emprunteur via le Builder
                var builder = new EmprunteurBuilder();
                builder.AjouterProfession((IProfession)cmbProfession.SelectedItem);

                foreach (var item in clbConditions.CheckedItems)
                {
                    builder.AjouterCondition((IConditionAssurance)item);
                }
                var emprunteur = builder.Build();

                // Calcul final - Durée complète du prêt
                var resultat = calculateur.Calculer(pret, emprunteur);
                
                // Calcul spécifique - Capital remboursé à 10 ans
                var resultat10Ans = calculateur.Calculer(pret, emprunteur, anneesCibles: 10);

                // Mise à jour des contrôles résultats avec formatage lisible
                txtMensualite.Text = FormatMontant(resultat.PrixGlobalMensualite) + " €/mois";
                txtAssuranceMens.Text = FormatMontant(resultat.MontantMensuelAssurance) + " €/mois";
                txtInterets.Text = FormatMontant(resultat.MontantTotalInterets) + " €";
                txtAssuranceTotal.Text = FormatMontant(resultat.MontantTotalAssurance) + " €";
                txtCapital10ans.Text = FormatMontant(resultat10Ans.CapitalRembourseALaDateCible) + " €";
                
                var coûtTotal = resultat.MontantTotalInterets + resultat.MontantTotalAssurance;
                txtCoutTotal.Text = FormatMontant(coûtTotal) + " €";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Données invalides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Formate un montant monétaire avec séparateurs de milliers et 2 décimales.
        /// Exemple : 1234.56 → "1 234,56"
        /// </summary>
        private string FormatMontant(double montant)
        {
            return montant.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("fr-FR"));
        }
    }
}