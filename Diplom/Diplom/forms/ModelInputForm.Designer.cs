namespace Diplom.Forms
{
    partial class ModelInputForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblLambda;
        private System.Windows.Forms.Label lblMu;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.TextBox txtLambda;
        private System.Windows.Forms.TextBox txtMu;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblRho;
        private System.Windows.Forms.Label lblRhoValue;
        private System.Windows.Forms.Label lblStability;
        private System.Windows.Forms.Label lblStabilityValue;
        private System.Windows.Forms.Label lblP0;
        private System.Windows.Forms.Label lblP0Value;
        private System.Windows.Forms.Label lblL;
        private System.Windows.Forms.Label lblLValue;
        private System.Windows.Forms.Label lblW;
        private System.Windows.Forms.Label lblWValue;
        private System.Windows.Forms.Label lblLq;
        private System.Windows.Forms.Label lblLqValue;
        private System.Windows.Forms.Label lblWq;
        private System.Windows.Forms.Label lblWqValue;
        private System.Windows.Forms.Label lblPReject;
        private System.Windows.Forms.Label lblPRejectValue;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblFormTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.lblLambda = new System.Windows.Forms.Label();
            this.txtLambda = new System.Windows.Forms.TextBox();
            this.lblMu = new System.Windows.Forms.Label();
            this.txtMu = new System.Windows.Forms.TextBox();
            this.lblC = new System.Windows.Forms.Label();
            this.txtC = new System.Windows.Forms.TextBox();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.lblRho = new System.Windows.Forms.Label();
            this.lblRhoValue = new System.Windows.Forms.Label();
            this.lblStability = new System.Windows.Forms.Label();
            this.lblStabilityValue = new System.Windows.Forms.Label();
            this.lblP0 = new System.Windows.Forms.Label();
            this.lblP0Value = new System.Windows.Forms.Label();
            this.lblL = new System.Windows.Forms.Label();
            this.lblLValue = new System.Windows.Forms.Label();
            this.lblW = new System.Windows.Forms.Label();
            this.lblWValue = new System.Windows.Forms.Label();
            this.lblLq = new System.Windows.Forms.Label();
            this.lblLqValue = new System.Windows.Forms.Label();
            this.lblWq = new System.Windows.Forms.Label();
            this.lblWqValue = new System.Windows.Forms.Label();
            this.lblPReject = new System.Windows.Forms.Label();
            this.lblPRejectValue = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnHelp = new System.Windows.Forms.Button();
            this.grpInput.SuspendLayout();
            this.grpResults.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            this.grpInput.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.grpInput.Controls.Add(this.lblLambda);
            this.grpInput.Controls.Add(this.txtLambda);
            this.grpInput.Controls.Add(this.lblMu);
            this.grpInput.Controls.Add(this.txtMu);
            this.grpInput.Controls.Add(this.lblC);
            this.grpInput.Controls.Add(this.txtC);
            this.grpInput.Controls.Add(this.btnCalculate);
            this.grpInput.Controls.Add(this.btnClear);
            this.grpInput.Location = new System.Drawing.Point(20, 65);
            this.grpInput.Size = new System.Drawing.Size(320, 236);
            this.grpInput.Text = "Входные параметры";

            this.lblLambda.AutoSize = true;
            this.lblLambda.Location = new System.Drawing.Point(11, 34);
            this.lblLambda.Text = "λ (бронирований в день):";

            this.txtLambda.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtLambda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLambda.Location = new System.Drawing.Point(190, 32);
            this.txtLambda.Size = new System.Drawing.Size(110, 23);

            this.lblMu.AutoSize = true;
            this.lblMu.Location = new System.Drawing.Point(11, 67);
            this.lblMu.Text = "μ (выселений обслуживания):";

            this.txtMu.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtMu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMu.Location = new System.Drawing.Point(190, 65);
            this.txtMu.Size = new System.Drawing.Size(110, 23);

            this.lblC.AutoSize = true;
            this.lblC.Location = new System.Drawing.Point(11, 100);
            this.lblC.Text = "c (количество номеров):";

            this.txtC.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.txtC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtC.Location = new System.Drawing.Point(190, 98);
            this.txtC.Size = new System.Drawing.Size(110, 23);

            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Location = new System.Drawing.Point(20, 140);
            this.btnCalculate.Size = new System.Drawing.Size(90, 40);
            this.btnCalculate.Text = "Рассчитать";
            this.btnCalculate.Click += new System.EventHandler(this.BtnCalculate_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Location = new System.Drawing.Point(120, 140);
            this.btnClear.Size = new System.Drawing.Size(90, 40);
            this.btnClear.Text = "Очистить";
            this.btnClear.Click += new System.EventHandler(this.BtnClear_Click);

            this.grpResults.BackColor = System.Drawing.Color.FromArgb(255, 248, 225);
            this.grpResults.Controls.Add(this.lblRho);
            this.grpResults.Controls.Add(this.lblRhoValue);
            this.grpResults.Controls.Add(this.lblStability);
            this.grpResults.Controls.Add(this.lblStabilityValue);
            this.grpResults.Controls.Add(this.lblP0);
            this.grpResults.Controls.Add(this.lblP0Value);
            this.grpResults.Controls.Add(this.lblL);
            this.grpResults.Controls.Add(this.lblLValue);
            this.grpResults.Controls.Add(this.lblW);
            this.grpResults.Controls.Add(this.lblWValue);
            this.grpResults.Controls.Add(this.lblLq);
            this.grpResults.Controls.Add(this.lblLqValue);
            this.grpResults.Controls.Add(this.lblWq);
            this.grpResults.Controls.Add(this.lblWqValue);
            this.grpResults.Controls.Add(this.lblPReject);
            this.grpResults.Controls.Add(this.lblPRejectValue);
            this.grpResults.Location = new System.Drawing.Point(360, 65);
            this.grpResults.Size = new System.Drawing.Size(370, 320);
            this.grpResults.Text = "Результаты расчёта";

            this.lblRho.AutoSize = true;
            this.lblRho.Location = new System.Drawing.Point(20, 30);
            this.lblRho.Text = "Коэффициент загрузки (ρ):";

            this.lblRhoValue.AutoSize = true;
            this.lblRhoValue.Location = new System.Drawing.Point(200, 30);
            this.lblRhoValue.Text = "—";

            this.lblStability.AutoSize = true;
            this.lblStability.Location = new System.Drawing.Point(20, 55);
            this.lblStability.Text = "Стабильность системы:";

            this.lblStabilityValue.AutoSize = true;
            this.lblStabilityValue.Location = new System.Drawing.Point(200, 55);
            this.lblStabilityValue.Text = "—";

            this.lblP0.AutoSize = true;
            this.lblP0.Location = new System.Drawing.Point(22, 84);
            this.lblP0.Text = "Вероятность свободной системы (P₀):";

            this.lblP0Value.AutoSize = true;
            this.lblP0Value.Location = new System.Drawing.Point(243, 84);
            this.lblP0Value.Text = "—";

            this.lblL.AutoSize = true;
            this.lblL.Location = new System.Drawing.Point(20, 115);
            this.lblL.Text = "Среднее число заявок (L):";

            this.lblLValue.AutoSize = true;
            this.lblLValue.Location = new System.Drawing.Point(200, 115);
            this.lblLValue.Text = "—";

            this.lblW.AutoSize = true;
            this.lblW.Location = new System.Drawing.Point(20, 145);
            this.lblW.Text = "Среднее время в системе (W):";

            this.lblWValue.AutoSize = true;
            this.lblWValue.Location = new System.Drawing.Point(200, 145);
            this.lblWValue.Text = "—";

            this.lblLq.AutoSize = true;
            this.lblLq.Location = new System.Drawing.Point(20, 175);
            this.lblLq.Text = "Средняя длина очереди (Lq):";

            this.lblLqValue.AutoSize = true;
            this.lblLqValue.Location = new System.Drawing.Point(200, 175);
            this.lblLqValue.Text = "—";

            this.lblWq.AutoSize = true;
            this.lblWq.Location = new System.Drawing.Point(20, 205);
            this.lblWq.Text = "Среднее время в очереди (Wq):";

            this.lblWqValue.AutoSize = true;
            this.lblWqValue.Location = new System.Drawing.Point(200, 205);
            this.lblWqValue.Text = "—";

            this.lblPReject.AutoSize = true;
            this.lblPReject.Location = new System.Drawing.Point(20, 235);
            this.lblPReject.Text = "Вероятность отказа (Pотк, %):";

            this.lblPRejectValue.AutoSize = true;
            this.lblPRejectValue.Location = new System.Drawing.Point(200, 235);
            this.lblPRejectValue.Text = "—";

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(755, 50);

            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(62, 44, 28);
            this.lblFormTitle.Location = new System.Drawing.Point(20, 12);
            this.lblFormTitle.Text = "Расчёт модели M/M/c (СМО)";

            this.btnClose.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(650, 400);
            this.btnClose.Size = new System.Drawing.Size(80, 30);
            this.btnClose.Text = "Закрыть";
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);

            this.btnHelp.BackColor = System.Drawing.Color.FromArgb(210, 180, 140);
            this.btnHelp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHelp.Location = new System.Drawing.Point(550, 400);
            this.btnHelp.Size = new System.Drawing.Size(80, 30);
            this.btnHelp.Text = "❓ Справка";
            this.btnHelp.Click += new System.EventHandler(this.BtnHelp_Click);

            this.BackColor = System.Drawing.Color.FromArgb(253, 245, 230);
            this.ClientSize = new System.Drawing.Size(755, 455);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnHelp);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Расчёт модели M/M/c";
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}