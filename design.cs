using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankingSystem
{
    partial class MainForm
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

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabPageAccount = new System.Windows.Forms.TabPage();
            this.tabPageTransfer = new System.Windows.Forms.TabPage();
            this.tabPageLoan = new System.Windows.Forms.TabPage();
            this.tabPageChecks = new System.Windows.Forms.TabPage();
            this.tabPageCards = new System.Windows.Forms.TabPage();

            // Account Tab Controls
            this.lblBalanceTitle = new System.Windows.Forms.Label();
            this.lblBalance = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            
            // Shared History
            this.lstTransactions = new System.Windows.Forms.ListBox();
            this.lblTransactionHistory = new System.Windows.Forms.Label();

            // Transfer Tab Controls
            this.lblTransferRecipient = new System.Windows.Forms.Label();
            this.txtTransferRecipient = new System.Windows.Forms.TextBox();
            this.txtTransferAmount = new System.Windows.Forms.TextBox();
            this.btnTransfer = new System.Windows.Forms.Button();

            // Loan Tab Controls
            this.lblLoanDebtTitle = new System.Windows.Forms.Label();
            this.lblLoanDebt = new System.Windows.Forms.Label();
            this.txtLoanAmount = new System.Windows.Forms.TextBox();
            this.btnApplyLoan = new System.Windows.Forms.Button();
            this.btnPayLoan = new System.Windows.Forms.Button();

            // Checks Tab Controls
            this.lblPayee = new System.Windows.Forms.Label();
            this.txtPayee = new System.Windows.Forms.TextBox();
            this.txtCheckAmount = new System.Windows.Forms.TextBox();
            this.btnIssueCheck = new System.Windows.Forms.Button();

            // Cards Tab Controls
            this.lblCardNumber = new System.Windows.Forms.Label();
            this.lblCardLimit = new System.Windows.Forms.Label();
            this.lblCardBalance = new System.Windows.Forms.Label();
            this.txtCardPurchase = new System.Windows.Forms.TextBox();
            this.btnSimulatePurchase = new System.Windows.Forms.Button();
            this.btnPayCardBill = new System.Windows.Forms.Button();

            this.tabControl.SuspendLayout();
            this.tabPageAccount.SuspendLayout();
            this.tabPageTransfer.SuspendLayout();
            this.tabPageLoan.SuspendLayout();
            this.tabPageChecks.SuspendLayout();
            this.tabPageCards.SuspendLayout();
            this.SuspendLayout();

            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabPageAccount);
            this.tabControl.Controls.Add(this.tabPageTransfer);
            this.tabControl.Controls.Add(this.tabPageLoan);
            this.tabControl.Controls.Add(this.tabPageChecks);
            this.tabControl.Controls.Add(this.tabPageCards);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(430, 240);
            this.tabControl.TabIndex = 0;

            // 
            // tabPageAccount
            // 
            this.tabPageAccount.Controls.Add(this.lblBalanceTitle);
            this.tabPageAccount.Controls.Add(this.lblBalance);
            this.tabPageAccount.Controls.Add(this.txtAmount);
            this.tabPageAccount.Controls.Add(this.btnDeposit);
            this.tabPageAccount.Controls.Add(this.btnWithdraw);
            this.tabPageAccount.Location = new System.Drawing.Point(4, 24);
            this.tabPageAccount.Name = "tabPageAccount";
            this.tabPageAccount.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAccount.Size = new System.Drawing.Size(422, 212);
            this.tabPageAccount.TabIndex = 0;
            this.tabPageAccount.Text = "Account";
            this.tabPageAccount.UseVisualStyleBackColor = true;

            // tabPageAccount Controls...
            this.lblBalanceTitle.AutoSize = true;
            this.lblBalanceTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBalanceTitle.Location = new System.Drawing.Point(20, 20);
            this.lblBalanceTitle.Text = "Current Balance:";

            this.lblBalance.AutoSize = true;
            this.lblBalance.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBalance.ForeColor = System.Drawing.Color.Green;
            this.lblBalance.Location = new System.Drawing.Point(160, 18);
            this.lblBalance.Text = "$0.00";

            this.txtAmount.Location = new System.Drawing.Point(24, 60);
            this.txtAmount.Size = new System.Drawing.Size(200, 23);
            this.txtAmount.PlaceholderText = "Enter amount...";

            this.btnDeposit.BackColor = System.Drawing.Color.LightGreen;
            this.btnDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeposit.Location = new System.Drawing.Point(24, 100);
            this.btnDeposit.Size = new System.Drawing.Size(90, 30);
            this.btnDeposit.Text = "Deposit";
            this.btnDeposit.UseVisualStyleBackColor = false;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);

            this.btnWithdraw.BackColor = System.Drawing.Color.LightCoral;
            this.btnWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWithdraw.Location = new System.Drawing.Point(134, 100);
            this.btnWithdraw.Size = new System.Drawing.Size(90, 30);
            this.btnWithdraw.Text = "Withdraw";
            this.btnWithdraw.UseVisualStyleBackColor = false;
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);

            // 
            // tabPageTransfer
            // 
            this.tabPageTransfer.Controls.Add(this.lblTransferRecipient);
            this.tabPageTransfer.Controls.Add(this.txtTransferRecipient);
            this.tabPageTransfer.Controls.Add(this.txtTransferAmount);
            this.tabPageTransfer.Controls.Add(this.btnTransfer);
            this.tabPageTransfer.Location = new System.Drawing.Point(4, 24);
            this.tabPageTransfer.Name = "tabPageTransfer";
            this.tabPageTransfer.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageTransfer.Size = new System.Drawing.Size(422, 212);
            this.tabPageTransfer.TabIndex = 4;
            this.tabPageTransfer.Text = "Transfer";
            this.tabPageTransfer.UseVisualStyleBackColor = true;

            // tabPageTransfer Controls...
            this.lblTransferRecipient.AutoSize = true;
            this.lblTransferRecipient.Location = new System.Drawing.Point(20, 20);
            this.lblTransferRecipient.Text = "Recipient Username or ID:";

            this.txtTransferRecipient.Location = new System.Drawing.Point(24, 40);
            this.txtTransferRecipient.Size = new System.Drawing.Size(200, 23);
            this.txtTransferRecipient.PlaceholderText = "Enter recipient name...";

            this.txtTransferAmount.Location = new System.Drawing.Point(24, 75);
            this.txtTransferAmount.Size = new System.Drawing.Size(200, 23);
            this.txtTransferAmount.PlaceholderText = "Amount to transfer...";

            this.btnTransfer.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransfer.ForeColor = System.Drawing.Color.White;
            this.btnTransfer.Location = new System.Drawing.Point(24, 115);
            this.btnTransfer.Size = new System.Drawing.Size(120, 30);
            this.btnTransfer.Text = "Send Money";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);

            // 
            // tabPageLoan
            // 
            this.tabPageLoan.Controls.Add(this.lblLoanDebtTitle);
            this.tabPageLoan.Controls.Add(this.lblLoanDebt);
            this.tabPageLoan.Controls.Add(this.txtLoanAmount);
            this.tabPageLoan.Controls.Add(this.btnApplyLoan);
            this.tabPageLoan.Controls.Add(this.btnPayLoan);
            this.tabPageLoan.Location = new System.Drawing.Point(4, 24);
            this.tabPageLoan.Name = "tabPageLoan";
            this.tabPageLoan.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageLoan.Size = new System.Drawing.Size(422, 212);
            this.tabPageLoan.TabIndex = 1;
            this.tabPageLoan.Text = "Loan";
            this.tabPageLoan.UseVisualStyleBackColor = true;

            // tabPageLoan Controls...
            this.lblLoanDebtTitle.AutoSize = true;
            this.lblLoanDebtTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblLoanDebtTitle.Location = new System.Drawing.Point(20, 20);
            this.lblLoanDebtTitle.Text = "Current Debt:";

            this.lblLoanDebt.AutoSize = true;
            this.lblLoanDebt.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblLoanDebt.ForeColor = System.Drawing.Color.Red;
            this.lblLoanDebt.Location = new System.Drawing.Point(160, 18);
            this.lblLoanDebt.Text = "$0.00";

            this.txtLoanAmount.Location = new System.Drawing.Point(24, 60);
            this.txtLoanAmount.Size = new System.Drawing.Size(200, 23);
            this.txtLoanAmount.PlaceholderText = "Enter loan amount...";

            this.btnApplyLoan.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnApplyLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApplyLoan.Location = new System.Drawing.Point(24, 100);
            this.btnApplyLoan.Size = new System.Drawing.Size(90, 30);
            this.btnApplyLoan.Text = "Apply Loan";
            this.btnApplyLoan.UseVisualStyleBackColor = false;
            this.btnApplyLoan.Click += new System.EventHandler(this.btnApplyLoan_Click);

            this.btnPayLoan.BackColor = System.Drawing.Color.Orange;
            this.btnPayLoan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayLoan.Location = new System.Drawing.Point(134, 100);
            this.btnPayLoan.Size = new System.Drawing.Size(90, 30);
            this.btnPayLoan.Text = "Pay Loan";
            this.btnPayLoan.UseVisualStyleBackColor = false;
            this.btnPayLoan.Click += new System.EventHandler(this.btnPayLoan_Click);

            // 
            // tabPageChecks
            // 
            this.tabPageChecks.Controls.Add(this.lblPayee);
            this.tabPageChecks.Controls.Add(this.txtPayee);
            this.tabPageChecks.Controls.Add(this.txtCheckAmount);
            this.tabPageChecks.Controls.Add(this.btnIssueCheck);
            this.tabPageChecks.Location = new System.Drawing.Point(4, 24);
            this.tabPageChecks.Name = "tabPageChecks";
            this.tabPageChecks.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageChecks.Size = new System.Drawing.Size(422, 212);
            this.tabPageChecks.TabIndex = 2;
            this.tabPageChecks.Text = "Checks";
            this.tabPageChecks.UseVisualStyleBackColor = true;

            // tabPageChecks Controls...
            this.lblPayee.AutoSize = true;
            this.lblPayee.Location = new System.Drawing.Point(20, 20);
            this.lblPayee.Text = "Payee Name:";

            this.txtPayee.Location = new System.Drawing.Point(24, 40);
            this.txtPayee.Size = new System.Drawing.Size(200, 23);
            this.txtPayee.PlaceholderText = "Who is this check for?";

            this.txtCheckAmount.Location = new System.Drawing.Point(24, 75);
            this.txtCheckAmount.Size = new System.Drawing.Size(200, 23);
            this.txtCheckAmount.PlaceholderText = "Check Amount...";

            this.btnIssueCheck.BackColor = System.Drawing.Color.MediumPurple;
            this.btnIssueCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssueCheck.ForeColor = System.Drawing.Color.White;
            this.btnIssueCheck.Location = new System.Drawing.Point(24, 115);
            this.btnIssueCheck.Size = new System.Drawing.Size(120, 30);
            this.btnIssueCheck.Text = "Issue Check";
            this.btnIssueCheck.UseVisualStyleBackColor = false;
            this.btnIssueCheck.Click += new System.EventHandler(this.btnIssueCheck_Click);

            // 
            // tabPageCards
            // 
            this.tabPageCards.Controls.Add(this.lblCardNumber);
            this.tabPageCards.Controls.Add(this.lblCardLimit);
            this.tabPageCards.Controls.Add(this.lblCardBalance);
            this.tabPageCards.Controls.Add(this.txtCardPurchase);
            this.tabPageCards.Controls.Add(this.btnSimulatePurchase);
            this.tabPageCards.Controls.Add(this.btnPayCardBill);
            this.tabPageCards.Location = new System.Drawing.Point(4, 24);
            this.tabPageCards.Name = "tabPageCards";
            this.tabPageCards.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageCards.Size = new System.Drawing.Size(422, 212);
            this.tabPageCards.TabIndex = 3;
            this.tabPageCards.Text = "Cards";
            this.tabPageCards.UseVisualStyleBackColor = true;

            // tabPageCards Controls...
            this.lblCardNumber.AutoSize = true;
            this.lblCardNumber.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Regular);
            this.lblCardNumber.Location = new System.Drawing.Point(20, 20);
            this.lblCardNumber.Text = "Card: **** **** **** 4242";

            this.lblCardLimit.AutoSize = true;
            this.lblCardLimit.Location = new System.Drawing.Point(20, 45);
            this.lblCardLimit.Text = "Credit Limit: $5,000.00";

            this.lblCardBalance.AutoSize = true;
            this.lblCardBalance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCardBalance.ForeColor = System.Drawing.Color.Maroon;
            this.lblCardBalance.Location = new System.Drawing.Point(20, 65);
            this.lblCardBalance.Text = "Card Balance: $0.00";

            this.txtCardPurchase.Location = new System.Drawing.Point(24, 95);
            this.txtCardPurchase.Size = new System.Drawing.Size(200, 23);
            this.txtCardPurchase.PlaceholderText = "Purchase / Pay amount...";

            this.btnSimulatePurchase.BackColor = System.Drawing.Color.LightGray;
            this.btnSimulatePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSimulatePurchase.Location = new System.Drawing.Point(24, 130);
            this.btnSimulatePurchase.Size = new System.Drawing.Size(120, 30);
            this.btnSimulatePurchase.Text = "Make Purchase";
            this.btnSimulatePurchase.UseVisualStyleBackColor = false;
            this.btnSimulatePurchase.Click += new System.EventHandler(this.btnSimulatePurchase_Click);

            this.btnPayCardBill.BackColor = System.Drawing.Color.SeaGreen;
            this.btnPayCardBill.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPayCardBill.ForeColor = System.Drawing.Color.White;
            this.btnPayCardBill.Location = new System.Drawing.Point(154, 130);
            this.btnPayCardBill.Size = new System.Drawing.Size(100, 30);
            this.btnPayCardBill.Text = "Pay Bill";
            this.btnPayCardBill.UseVisualStyleBackColor = false;
            this.btnPayCardBill.Click += new System.EventHandler(this.btnPayCardBill_Click);

            // 
            // Shared History
            // 
            this.lblTransactionHistory.AutoSize = true;
            this.lblTransactionHistory.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTransactionHistory.Location = new System.Drawing.Point(12, 260);
            this.lblTransactionHistory.Text = "Global Transaction History:";

            this.lstTransactions.FormattingEnabled = true;
            this.lstTransactions.ItemHeight = 15;
            this.lstTransactions.Location = new System.Drawing.Point(12, 280);
            this.lstTransactions.Name = "lstTransactions";
            this.lstTransactions.Size = new System.Drawing.Size(430, 229);
            this.lstTransactions.TabIndex = 1;

            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(454, 521);
            this.Controls.Add(this.lstTransactions);
            this.Controls.Add(this.lblTransactionHistory);
            this.Controls.Add(this.tabControl);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Advanced Banking System";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

            this.tabControl.ResumeLayout(false);
            this.tabPageAccount.ResumeLayout(false);
            this.tabPageAccount.PerformLayout();
            this.tabPageTransfer.ResumeLayout(false);
            this.tabPageTransfer.PerformLayout();
            this.tabPageLoan.ResumeLayout(false);
            this.tabPageLoan.PerformLayout();
            this.tabPageChecks.ResumeLayout(false);
            this.tabPageChecks.PerformLayout();
            this.tabPageCards.ResumeLayout(false);
            this.tabPageCards.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabPageAccount;
        private System.Windows.Forms.TabPage tabPageTransfer;
        private System.Windows.Forms.TabPage tabPageLoan;
        private System.Windows.Forms.TabPage tabPageChecks;
        private System.Windows.Forms.TabPage tabPageCards;

        // Account Controls
        private System.Windows.Forms.Label lblBalanceTitle;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnWithdraw;

        // Shared Controls
        private System.Windows.Forms.ListBox lstTransactions;
        private System.Windows.Forms.Label lblTransactionHistory;

        // Transfer Controls
        private System.Windows.Forms.Label lblTransferRecipient;
        private System.Windows.Forms.TextBox txtTransferRecipient;
        private System.Windows.Forms.TextBox txtTransferAmount;
        private System.Windows.Forms.Button btnTransfer;

        // Loan Controls
        private System.Windows.Forms.Label lblLoanDebtTitle;
        private System.Windows.Forms.Label lblLoanDebt;
        private System.Windows.Forms.TextBox txtLoanAmount;
        private System.Windows.Forms.Button btnApplyLoan;
        private System.Windows.Forms.Button btnPayLoan;

        // Checks Controls
        private System.Windows.Forms.Label lblPayee;
        private System.Windows.Forms.TextBox txtPayee;
        private System.Windows.Forms.TextBox txtCheckAmount;
        private System.Windows.Forms.Button btnIssueCheck;

        // Cards Controls
        private System.Windows.Forms.Label lblCardNumber;
        private System.Windows.Forms.Label lblCardLimit;
        private System.Windows.Forms.Label lblCardBalance;
        private System.Windows.Forms.TextBox txtCardPurchase;
        private System.Windows.Forms.Button btnSimulatePurchase;
        private System.Windows.Forms.Button btnPayCardBill;
    }
}
