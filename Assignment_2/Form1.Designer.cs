namespace Assignment_2
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.lblMax = new System.Windows.Forms.Label();
            this.lblDivBy3 = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.btnOpneForm3 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtInput
            // 
            this.txtInput.BackColor = System.Drawing.Color.White;
            this.txtInput.ForeColor = System.Drawing.SystemColors.ControlText;
            this.txtInput.Location = new System.Drawing.Point(599, 112);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(162, 22);
            this.txtInput.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnAdd.Location = new System.Drawing.Point(400, 93);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(193, 61);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add Number";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // btnProcess
            // 
            this.btnProcess.BackColor = System.Drawing.Color.LimeGreen;
            this.btnProcess.Location = new System.Drawing.Point(517, 316);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Size = new System.Drawing.Size(244, 47);
            this.btnProcess.TabIndex = 2;
            this.btnProcess.Text = "Process and Save";
            this.btnProcess.UseVisualStyleBackColor = false;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click_1);
            // 
            // lblMax
            // 
            this.lblMax.AutoSize = true;
            this.lblMax.BackColor = System.Drawing.Color.DarkGray;
            this.lblMax.Location = new System.Drawing.Point(485, 209);
            this.lblMax.Name = "lblMax";
            this.lblMax.Size = new System.Drawing.Size(116, 16);
            this.lblMax.TabIndex = 3;
            this.lblMax.Text = "Maximum Value: --";
            // 
            // lblDivBy3
            // 
            this.lblDivBy3.AutoSize = true;
            this.lblDivBy3.BackColor = System.Drawing.Color.DarkGray;
            this.lblDivBy3.Location = new System.Drawing.Point(485, 246);
            this.lblDivBy3.Name = "lblDivBy3";
            this.lblDivBy3.Size = new System.Drawing.Size(159, 16);
            this.lblDivBy3.TabIndex = 4;
            this.lblDivBy3.Text = "Numbers Divisible by 3: --";
            // 
            // listView1
            // 
            this.listView1.BackColor = System.Drawing.Color.Black;
            this.listView1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listView1.ForeColor = System.Drawing.Color.ForestGreen;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(5, 1);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(376, 453);
            this.listView1.TabIndex = 5;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // btnOpneForm3
            // 
            this.btnOpneForm3.BackColor = System.Drawing.Color.DarkOrange;
            this.btnOpneForm3.Location = new System.Drawing.Point(517, 393);
            this.btnOpneForm3.Name = "btnOpneForm3";
            this.btnOpneForm3.Size = new System.Drawing.Size(244, 45);
            this.btnOpneForm3.TabIndex = 6;
            this.btnOpneForm3.Text = "Open Student Scores";
            this.btnOpneForm3.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnOpneForm3);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.lblDivBy3);
            this.Controls.Add(this.lblMax);
            this.Controls.Add(this.btnProcess);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtInput);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.Label lblMax;
        private System.Windows.Forms.Label lblDivBy3;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button btnOpneForm3;
    }
}

