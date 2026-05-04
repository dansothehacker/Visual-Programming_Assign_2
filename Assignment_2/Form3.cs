using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment_2
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // ii. Instantiate Student and compute average
                string studentName = txtName.Text;
                double score1 = double.Parse(txtTest1.Text);
                double score2 = double.Parse(txtTest2.Text);

                Student student = new Student(studentName, score1, score2);
                double avg = student.CalculateAverage();

                // Update UI
                lblAverage.Text = $"Average: {avg:F2}";

                if (student.HasPassed())
                {
                    lstPassed.Items.Add($"{student.Name} (Avg: {avg:F2})");
                }
            }
            catch (NegativeMarkException ex)
            {
                // Handling our custom exception
                MessageBox.Show(ex.Message, "Input Error");
            }
            catch (FormatException)
            {
                // Handling non-numeric input
                MessageBox.Show("Please enter valid numeric scores.", "Type Error");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
        }
    }
}
/*
 * Importance of Exception Handling:
In event-driven applications like Windows Forms,
the program remains in a "waiting" state for user input.
If a user performs an action that causes an error (like entering text into a number field),
the application generates an exception.
Without a try-catch block,
this exception will "bubble up"
to the operating system,
causing the entire application to crash instantly.
Proper handling ensures the app remains responsive,
allows the user to correct their mistake,
and maintains a professional user experience.
*
*/