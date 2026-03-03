namespace CalculatriceCreditImmo.UI
{
    partial class SimulationCreditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            numCapital = new NumericUpDown();
            title = new Label();
            labelCapital = new Label();
            cmbProfession = new ComboBox();
            labelCmbProfession = new Label();
            cmbDuree = new ComboBox();
            labelCmbDuree = new Label();
            cmbNiveauTaux = new ComboBox();
            labelCmbNiveauTaux = new Label();
            cmbAnnee = new ComboBox();
            labelCmbAnnee = new Label();
            clbConditions = new CheckedListBox();
            labelClbConditions = new Label();
            btnCalculer = new Button();
            
            // Contrôles résultats
            lblMensualite = new Label();
            lblAssuranceMens = new Label();
            lblInterets = new Label();
            lblAssuranceTotal = new Label();
            lblCapital10ans = new Label();
            lblCoutTotal = new Label();
            
            // Labels pour les valeurs
            txtMensualite = new Label();
            txtAssuranceMens = new Label();
            txtInterets = new Label();
            txtAssuranceTotal = new Label();
            txtCapital10ans = new Label();
            txtCoutTotal = new Label();
            
            ((System.ComponentModel.ISupportInitialize)numCapital).BeginInit();
            SuspendLayout();
            
            // TITRE
            title.BackColor = Color.FromArgb(7, 71, 166);
            title.Dock = DockStyle.Top;
            title.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point);
            title.ForeColor = Color.White;
            title.Location = new Point(0, 0);
            title.Name = "title";
            title.Size = new Size(1400, 60);
            title.TabIndex = 2;
            title.Text = "Simulateur de Crédit Immobilier";
            title.TextAlign = ContentAlignment.MiddleCenter;
            
            // COLONNE GAUCHE - FORMULAIRE
            
            // numCapital
            numCapital.BorderStyle = BorderStyle.Fixed3D;
            numCapital.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            numCapital.Location = new Point(20, 100);
            numCapital.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numCapital.Minimum = new decimal(new int[] { 50000, 0, 0, 0 });
            numCapital.Name = "numCapital";
            numCapital.Size = new Size(280, 32);
            numCapital.TabIndex = 0;
            numCapital.Value = new decimal(new int[] { 500000, 0, 0, 0 });
            numCapital.DecimalPlaces = 0;
            numCapital.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numCapital.ThousandsSeparator = true;
            
            // labelCapital
            labelCapital.AutoSize = true;
            labelCapital.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            labelCapital.ForeColor = Color.FromArgb(64, 64, 64);
            labelCapital.Location = new Point(20, 75);
            labelCapital.Name = "labelCapital";
            labelCapital.Size = new Size(130, 20);
            labelCapital.TabIndex = 3;
            labelCapital.Text = "Montant du prêt :";
            
            // cmbProfession
            cmbProfession.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProfession.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cmbProfession.Location = new Point(320, 100);
            cmbProfession.Name = "cmbProfession";
            cmbProfession.Size = new Size(280, 32);
            cmbProfession.TabIndex = 4;
            cmbProfession.ForeColor = Color.FromArgb(64, 64, 64);
            
            // labelCmbProfession
            labelCmbProfession.AutoSize = true;
            labelCmbProfession.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            labelCmbProfession.ForeColor = Color.FromArgb(64, 64, 64);
            labelCmbProfession.Location = new Point(320, 75);
            labelCmbProfession.Name = "labelCmbProfession";
            labelCmbProfession.Size = new Size(75, 20);
            labelCmbProfession.TabIndex = 5;
            labelCmbProfession.Text = "Profession :";
            
            // cmbDuree
            cmbDuree.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDuree.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cmbDuree.Location = new Point(20, 160);
            cmbDuree.Name = "cmbDuree";
            cmbDuree.Size = new Size(280, 32);
            cmbDuree.TabIndex = 6;
            cmbDuree.ForeColor = Color.FromArgb(64, 64, 64);
            
            // labelCmbDuree
            labelCmbDuree.AutoSize = true;
            labelCmbDuree.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            labelCmbDuree.ForeColor = Color.FromArgb(64, 64, 64);
            labelCmbDuree.Location = new Point(20, 135);
            labelCmbDuree.Name = "labelCmbDuree";
            labelCmbDuree.Size = new Size(110, 20);
            labelCmbDuree.TabIndex = 7;
            labelCmbDuree.Text = "Durée du prêt :";
            
            // cmbNiveauTaux
            cmbNiveauTaux.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNiveauTaux.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cmbNiveauTaux.Location = new Point(320, 160);
            cmbNiveauTaux.Name = "cmbNiveauTaux";
            cmbNiveauTaux.Size = new Size(280, 32);
            cmbNiveauTaux.TabIndex = 8;
            cmbNiveauTaux.ForeColor = Color.FromArgb(64, 64, 64);
            
            // labelCmbNiveauTaux
            labelCmbNiveauTaux.AutoSize = true;
            labelCmbNiveauTaux.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            labelCmbNiveauTaux.ForeColor = Color.FromArgb(64, 64, 64);
            labelCmbNiveauTaux.Location = new Point(320, 135);
            labelCmbNiveauTaux.Name = "labelCmbNiveauTaux";
            labelCmbNiveauTaux.Size = new Size(95, 20);
            labelCmbNiveauTaux.TabIndex = 9;
            labelCmbNiveauTaux.Text = "Niveau taux :";
            
            // cmbAnnee
            cmbAnnee.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnnee.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point);
            cmbAnnee.Location = new Point(20, 220);
            cmbAnnee.Name = "cmbAnnee";
            cmbAnnee.Size = new Size(280, 32);
            cmbAnnee.TabIndex = 10;
            cmbAnnee.ForeColor = Color.FromArgb(64, 64, 64);
            
            // labelCmbAnnee
            labelCmbAnnee.AutoSize = true;
            labelCmbAnnee.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            labelCmbAnnee.ForeColor = Color.FromArgb(64, 64, 64);
            labelCmbAnnee.Location = new Point(20, 195);
            labelCmbAnnee.Name = "labelCmbAnnee";
            labelCmbAnnee.Size = new Size(110, 20);
            labelCmbAnnee.TabIndex = 11;
            labelCmbAnnee.Text = "Année barème :";
            
            // clbConditions
            clbConditions.BorderStyle = BorderStyle.FixedSingle;
            clbConditions.CheckOnClick = true;
            clbConditions.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            clbConditions.Location = new Point(20, 280);
            clbConditions.Name = "clbConditions";
            clbConditions.Size = new Size(580, 60);
            clbConditions.TabIndex = 12;
            
            // labelClbConditions
            labelClbConditions.AutoSize = true;
            labelClbConditions.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            labelClbConditions.ForeColor = Color.FromArgb(64, 64, 64);
            labelClbConditions.Location = new Point(20, 255);
            labelClbConditions.Name = "labelClbConditions";
            labelClbConditions.Size = new Size(155, 20);
            labelClbConditions.TabIndex = 13;
            labelClbConditions.Text = "Conditions spéciales :";
            
            // lblTauxImpact (nouveau label pour afficher l'impact des conditions)
            var lblTauxImpact = new Label();
            lblTauxImpact.AutoSize = false;
            lblTauxImpact.Font = new Font("Segoe UI", 7.5F, FontStyle.Italic, GraphicsUnit.Point);
            lblTauxImpact.ForeColor = Color.FromArgb(100, 100, 100);
            lblTauxImpact.Location = new Point(20, 345);
            lblTauxImpact.Name = "lblTauxImpact";
            lblTauxImpact.Size = new Size(580, 20);
            lblTauxImpact.TabIndex = 99;
            lblTauxImpact.Text = "💡 Fumeur: +0.15% | Sportif: -0.05% | Cardiaque: +0.30% | Ingénieur: -0.05%";
            lblTauxImpact.TextAlign = ContentAlignment.MiddleLeft;
            
            // btnCalculer
            btnCalculer.BackColor = Color.FromArgb(7, 71, 166);
            btnCalculer.Cursor = Cursors.Hand;
            btnCalculer.FlatAppearance.BorderSize = 0;
            btnCalculer.FlatStyle = FlatStyle.Flat;
            btnCalculer.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnCalculer.ForeColor = Color.White;
            btnCalculer.Location = new Point(20, 370);
            btnCalculer.Name = "btnCalculer";
            btnCalculer.Size = new Size(580, 45);
            btnCalculer.TabIndex = 14;
            btnCalculer.Text = "CALCULER";
            btnCalculer.UseVisualStyleBackColor = false;
            btnCalculer.Click += btnCalculer_Click;
            btnCalculer.MouseEnter += (s, e) => btnCalculer.BackColor = Color.FromArgb(5, 55, 130);
            btnCalculer.MouseLeave += (s, e) => btnCalculer.BackColor = Color.FromArgb(7, 71, 166);
            
            // COLONNE DROITE - RÉSULTATS
            // Panneau résultats avec grille
            
            // Mensualité
            lblMensualite.AutoSize = true;
            lblMensualite.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblMensualite.Location = new Point(630, 75);
            lblMensualite.Text = "Mensualité globale :";
            lblMensualite.ForeColor = Color.FromArgb(64, 64, 64);
            
            txtMensualite.AutoSize = true;
            txtMensualite.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            txtMensualite.Location = new Point(630, 100);
            txtMensualite.Text = "-- €/mois";
            txtMensualite.ForeColor = Color.FromArgb(7, 71, 166);
            
            // Assurance mensuelle
            lblAssuranceMens.AutoSize = true;
            lblAssuranceMens.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblAssuranceMens.Location = new Point(880, 75);
            lblAssuranceMens.Text = "Assurance/mois :";
            lblAssuranceMens.ForeColor = Color.FromArgb(64, 64, 64);
            
            txtAssuranceMens.AutoSize = true;
            txtAssuranceMens.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            txtAssuranceMens.Location = new Point(880, 100);
            txtAssuranceMens.Text = "-- €/mois";
            txtAssuranceMens.ForeColor = Color.FromArgb(7, 71, 166);
            
            // Intérêts
            lblInterets.AutoSize = true;
            lblInterets.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblInterets.Location = new Point(630, 155);
            lblInterets.Text = "Intérêts totaux :";
            lblInterets.ForeColor = Color.FromArgb(64, 64, 64);
            
            txtInterets.AutoSize = true;
            txtInterets.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            txtInterets.Location = new Point(630, 180);
            txtInterets.Text = "-- €";
            txtInterets.ForeColor = Color.FromArgb(220, 53, 69);
            
            // Assurance totale
            lblAssuranceTotal.AutoSize = true;
            lblAssuranceTotal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblAssuranceTotal.Location = new Point(880, 155);
            lblAssuranceTotal.Text = "Assurance totale :";
            lblAssuranceTotal.ForeColor = Color.FromArgb(64, 64, 64);
            
            txtAssuranceTotal.AutoSize = true;
            txtAssuranceTotal.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            txtAssuranceTotal.Location = new Point(880, 180);
            txtAssuranceTotal.Text = "-- €";
            txtAssuranceTotal.ForeColor = Color.FromArgb(220, 53, 69);
            
            // Capital à 10 ans
            lblCapital10ans.AutoSize = true;
            lblCapital10ans.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblCapital10ans.Location = new Point(630, 235);
            lblCapital10ans.Text = "Capital remboursé (10 ans) :";
            lblCapital10ans.ForeColor = Color.FromArgb(64, 64, 64);
            
            txtCapital10ans.AutoSize = true;
            txtCapital10ans.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point);
            txtCapital10ans.Location = new Point(630, 260);
            txtCapital10ans.Text = "-- €";
            txtCapital10ans.ForeColor = Color.FromArgb(40, 167, 69);
            
            // Coût total
            lblCoutTotal.AutoSize = true;
            lblCoutTotal.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point);
            lblCoutTotal.Location = new Point(630, 310);
            lblCoutTotal.Text = "Coût total du crédit :";
            lblCoutTotal.ForeColor = Color.FromArgb(64, 64, 64);
            
            txtCoutTotal.AutoSize = true;
            txtCoutTotal.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point);
            txtCoutTotal.Location = new Point(630, 335);
            txtCoutTotal.Text = "-- €";
            txtCoutTotal.ForeColor = Color.FromArgb(7, 71, 166);
            
            // SimulationCreditForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1200, 430);
            Controls.Add(lblMensualite);
            Controls.Add(txtMensualite);
            Controls.Add(lblAssuranceMens);
            Controls.Add(txtAssuranceMens);
            Controls.Add(lblInterets);
            Controls.Add(txtInterets);
            Controls.Add(lblAssuranceTotal);
            Controls.Add(txtAssuranceTotal);
            Controls.Add(lblCapital10ans);
            Controls.Add(txtCapital10ans);
            Controls.Add(lblCoutTotal);
            Controls.Add(txtCoutTotal);
            Controls.Add(lblTauxImpact);
            Controls.Add(btnCalculer);
            Controls.Add(labelClbConditions);
            Controls.Add(clbConditions);
            Controls.Add(labelCmbAnnee);
            Controls.Add(cmbAnnee);
            Controls.Add(labelCmbNiveauTaux);
            Controls.Add(cmbNiveauTaux);
            Controls.Add(labelCmbDuree);
            Controls.Add(cmbDuree);
            Controls.Add(labelCmbProfession);
            Controls.Add(cmbProfession);
            Controls.Add(labelCapital);
            Controls.Add(title);
            Controls.Add(numCapital);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = true;
            Name = "SimulationCreditForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Simulateur CNAM - Crédit Immobilier";
            ((System.ComponentModel.ISupportInitialize)numCapital).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numCapital;
        private Label title;
        private Label labelCapital;
        private ComboBox cmbProfession;
        private Label labelCmbProfession;
        private ComboBox cmbDuree;
        private Label labelCmbDuree;
        private ComboBox cmbNiveauTaux;
        private Label labelCmbNiveauTaux;
        private ComboBox cmbAnnee;
        private Label labelCmbAnnee;
        private CheckedListBox clbConditions;
        private Label labelClbConditions;
        private Button btnCalculer;
        
        // Résultats
        private Label lblMensualite;
        private Label txtMensualite;
        private Label lblAssuranceMens;
        private Label txtAssuranceMens;
        private Label lblInterets;
        private Label txtInterets;
        private Label lblAssuranceTotal;
        private Label txtAssuranceTotal;
        private Label lblCapital10ans;
        private Label txtCapital10ans;
        private Label lblCoutTotal;
        private Label txtCoutTotal;
        private Label lblTauxImpact;
    }
}