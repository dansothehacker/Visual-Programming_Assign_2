using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Assignment_2
{
    public partial class Form1 : Form
    {
        // i. Array to hold exactly 8 integers
        private int[] numbers = new int[8];
        private int currentIndex = 0;
        private string filePath = "numbers.txt";

        public Form1()
        {
            InitializeComponent();

            // Setup ListView Column
            listView1.Columns.Add("Saved Numbers", 150);
            btnProcess.Enabled = false; // Disable until 8 numbers are entered
        }

        // Handles adding numbers to the array
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            if (currentIndex < 8)
            {
                if (int.TryParse(txtInput.Text, out int parsedNumber))
                {
                    numbers[currentIndex] = parsedNumber;
                    currentIndex++;
                    txtInput.Clear();
                    txtInput.Focus();

                    if (currentIndex == 8)
                    {
                        MessageBox.Show("8 numbers entered! Ready to process.");
                        btnAdd.Enabled = false;
                        btnProcess.Enabled = true;
                    }
                }
                else
                {
                    MessageBox.Show("Please enter a valid integer.");
                }
            }
        }

        // Handles the computation and file I/O
        private void btnProcess_Click_1(object sender, EventArgs e)
        {
            // ii. Compute maximum value
            int maxValue = numbers.Max();
            lblMax.Text = $"Maximum Value: {maxValue}";

            // iii. Count numbers divisible by 3
            int divBy3Count = numbers.Count(n => n % 3 == 0);
            lblDivBy3.Text = $"Divisible by 3: {divBy3Count}";

            // iv. Write values to a text file
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (int num in numbers)
                {
                    writer.WriteLine(num);
                }
            }

            // v. Read and display contents in a ListView
            listView1.Items.Clear(); // Clear old data if re-processing

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    // Add each line from the text file as a new row in the ListView
                    listView1.Items.Add(new ListViewItem(line));
                }
            }
        }

        // Part b: Processing the array with while, break, and continue
        private void ProcessArrayWithLogic(int[] arrayToProcess)
        {
            int i = 0;

            // Demonstrate a clear and efficient approach to processing the entire array
            while (i < arrayToProcess.Length)
            {
                int currentNumber = arrayToProcess[i];

                // Example Logic: Skip negative numbers using 'continue'
                if (currentNumber < 0)
                {
                    i++; // Increment index before skipping to avoid infinite loop
                    continue;
                }

                // Example Logic: Stop processing if we hit a specific "sentinel" value like 999
                if (currentNumber == 999)
                {
                    break;
                }

                // Perform main processing here (e.g., printing to console or updating UI)
                Console.WriteLine($"Processing number: {currentNumber}");

                i++; // Move to the next index
            }
        }

            private void btnOpenForm3_Click(object sender, EventArgs e)
        {
            Form3 studentForm = new Form3();
            studentForm.Show(); // This opens Form3 on top of Form1
        }
    }
    
}