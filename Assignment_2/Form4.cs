using System;
using System.Windows.Forms;

namespace Assignment_2
{
    public partial class Form4 : Form
    {
        // Create a dummy account for testing when the form opens
        private BankAccount myAccount = new BankAccount("123456789", "Danai", 500.00);

        public Form4()
        {
            InitializeComponent();
            UpdateDisplay();
        }

        // A helper method to keep the label updated
        private void UpdateDisplay()
        {
            // This line fills the top label
            lblAccountInfo.Text = $"Account Holder: {myAccount.AccountHolder}";

            // This line fills the balance label
            lblBalance.Text = $"Balance for {myAccount.AccountHolder}: ${myAccount.Balance:F2}";
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            try
            {
                double amount = double.Parse(txtAmount.Text);
                myAccount.Deposit(amount);
                UpdateDisplay();
                txtAmount.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            try
            {
                double amount = double.Parse(txtAmount.Text);
                myAccount.Withdraw(amount);
                UpdateDisplay();
                txtAmount.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error");
            }
        }
    }
}