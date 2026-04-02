using System;
using System.Windows.Forms;

namespace BankingSystem
{
    public partial class MainForm : Form
    {
        private decimal currentBalance = 0.00m;
        private decimal loanDebt = 0.00m;
        private decimal cardBalance = 0.00m;
        private readonly decimal cardLimit = 5000.00m;

        public MainForm()
        {
            InitializeComponent();
            UpdateAllDisplays();
            AddTransaction("Account initialized. Welcome to your centralized dashboard.");
        }

        // --- ACCOUNT TAB LOGIC ---
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount) && amount > 0)
            {
                currentBalance += amount;
                UpdateAllDisplays();
                AddTransaction($"Deposited: {amount:C} to Main Account");
                txtAmount.Clear();
            }
            else ShowWarning("Please enter a valid positive amount.");
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amount) && amount > 0)
            {
                if (amount <= currentBalance)
                {
                    currentBalance -= amount;
                    UpdateAllDisplays();
                    AddTransaction($"Withdrew: {amount:C} from Main Account");
                    txtAmount.Clear();
                }
                else ShowError("Insufficient funds in Main Account.");
            }
            else ShowWarning("Please enter a valid positive amount.");
        }

        // --- TRANSFER TAB LOGIC ---
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            string recipient = txtTransferRecipient.Text.Trim();
            if (string.IsNullOrEmpty(recipient))
            {
                ShowWarning("Please enter a Recipient Name.");
                return;
            }

            if (decimal.TryParse(txtTransferAmount.Text, out decimal amount) && amount > 0)
            {
                if (amount <= currentBalance)
                {
                    currentBalance -= amount;
                    UpdateAllDisplays();
                    AddTransaction($"Transferred {amount:C} to user '{recipient}'");
                    txtTransferRecipient.Clear();
                    txtTransferAmount.Clear();
                }
                else ShowError("Insufficient Main Account balance to complete this transfer.");
            }
            else ShowWarning("Please enter a valid transfer amount.");
        }

        // --- LOAN TAB LOGIC ---
        private void btnApplyLoan_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtLoanAmount.Text, out decimal amount) && amount > 0)
            {
                loanDebt += amount;
                currentBalance += amount; // Loan drops into checking
                UpdateAllDisplays();
                AddTransaction($"Loan Approved: {amount:C} added to Main Account");
                txtLoanAmount.Clear();
            }
            else ShowWarning("Please enter a valid loan amount.");
        }

        private void btnPayLoan_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtLoanAmount.Text, out decimal amount) && amount > 0)
            {
                if (loanDebt == 0)
                {
                    ShowWarning("You have no outstanding loan debt.");
                    return;
                }
                if (amount > loanDebt) amount = loanDebt; // Don't overpay

                if (currentBalance >= amount)
                {
                    currentBalance -= amount;
                    loanDebt -= amount;
                    UpdateAllDisplays();
                    AddTransaction($"Paid towards Loan: {amount:C}");
                    txtLoanAmount.Clear();
                }
                else ShowError("Insufficient Main Account balance to pay this loan amount.");
            }
            else ShowWarning("Please enter a valid payment amount.");
        }

        // --- CHECKS TAB LOGIC ---
        private void btnIssueCheck_Click(object sender, EventArgs e)
        {
            string payee = txtPayee.Text.Trim();
            if (string.IsNullOrEmpty(payee))
            {
                ShowWarning("Please enter a Payee name.");
                return;
            }

            if (decimal.TryParse(txtCheckAmount.Text, out decimal amount) && amount > 0)
            {
                if (amount <= currentBalance)
                {
                    currentBalance -= amount;
                    UpdateAllDisplays();
                    AddTransaction($"Issued Check to '{payee}' for {amount:C}");
                    txtPayee.Clear();
                    txtCheckAmount.Clear();
                }
                else ShowError("Insufficient Main Account balance to issue this check.");
            }
            else ShowWarning("Please enter a valid check amount.");
        }

        // --- CARDS TAB LOGIC ---
        private void btnSimulatePurchase_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtCardPurchase.Text, out decimal amount) && amount > 0)
            {
                if (cardBalance + amount <= cardLimit)
                {
                    cardBalance += amount;
                    UpdateAllDisplays();
                    AddTransaction($"Credit Card Purchase: {amount:C}");
                    txtCardPurchase.Clear();
                }
                else ShowError("Credit Card Purchase Declined: Over Credit Limit.");
            }
            else ShowWarning("Please enter a valid purchase amount.");
        }

        private void btnPayCardBill_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtCardPurchase.Text, out decimal amount) && amount > 0)
            {
                if (cardBalance == 0)
                {
                    ShowWarning("You have no outstanding credit card balance.");
                    return;
                }
                if (amount > cardBalance) amount = cardBalance; // Don't overpay

                if (currentBalance >= amount)
                {
                    currentBalance -= amount;
                    cardBalance -= amount;
                    UpdateAllDisplays();
                    AddTransaction($"Paid Credit Card Bill: {amount:C}");
                    txtCardPurchase.Clear();
                }
                else ShowError("Insufficient Main Account balance to pay this card bill amount.");
            }
            else ShowWarning("Please enter a valid payment amount.");
        }

        // --- HELPER METHODS ---
        private void UpdateAllDisplays()
        {
            lblBalance.Text = currentBalance.ToString("C");
            lblLoanDebt.Text = loanDebt.ToString("C");
            lblCardBalance.Text = $"Card Balance: {cardBalance:C}";
        }

        private void AddTransaction(string message)
        {
            string timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            lstTransactions.Items.Insert(0, $"[{timeStamp}] {message}");
        }

        private void ShowWarning(string msg) => MessageBox.Show(msg, "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private void ShowError(string msg) => MessageBox.Show(msg, "Transaction Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
