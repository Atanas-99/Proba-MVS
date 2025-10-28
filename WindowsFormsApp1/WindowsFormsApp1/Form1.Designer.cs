namespace WindowsFormsApp1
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
            this.label = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.buttonsum = new System.Windows.Forms.Button();
            this.buttonsub = new System.Windows.Forms.Button();
            this.buttonmult = new System.Windows.Forms.Button();
            this.buttondiv = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(12, 84);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(0, 13);
            this.label.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(75, 20);
            this.textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(115, 12);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(75, 20);
            this.textBox2.TabIndex = 2;
            // 
            // buttonsum
            // 
            this.buttonsum.Location = new System.Drawing.Point(12, 38);
            this.buttonsum.Name = "buttonsum";
            this.buttonsum.Size = new System.Drawing.Size(75, 23);
            this.buttonsum.TabIndex = 3;
            this.buttonsum.Text = "+";
            this.buttonsum.UseVisualStyleBackColor = true;
            this.buttonsum.Click += new System.EventHandler(this.button1_Click);
            // 
            // buttonsub
            // 
            this.buttonsub.Location = new System.Drawing.Point(12, 58);
            this.buttonsub.Name = "buttonsub";
            this.buttonsub.Size = new System.Drawing.Size(75, 23);
            this.buttonsub.TabIndex = 4;
            this.buttonsub.Text = "-";
            this.buttonsub.UseVisualStyleBackColor = true;
            this.buttonsub.Click += new System.EventHandler(this.button2_Click);
            // 
            // buttonmult
            // 
            this.buttonmult.Location = new System.Drawing.Point(115, 58);
            this.buttonmult.Name = "buttonmult";
            this.buttonmult.Size = new System.Drawing.Size(75, 23);
            this.buttonmult.TabIndex = 5;
            this.buttonmult.Text = "*";
            this.buttonmult.UseVisualStyleBackColor = true;
            this.buttonmult.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttondiv
            // 
            this.buttondiv.Location = new System.Drawing.Point(115, 38);
            this.buttondiv.Name = "buttondiv";
            this.buttondiv.Size = new System.Drawing.Size(75, 23);
            this.buttondiv.TabIndex = 6;
            this.buttondiv.Text = "/";
            this.buttondiv.UseVisualStyleBackColor = true;
            this.buttondiv.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(213, 106);
            this.Controls.Add(this.buttondiv);
            this.Controls.Add(this.buttonmult);
            this.Controls.Add(this.buttonsub);
            this.Controls.Add(this.buttonsum);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button buttonsum;
        private System.Windows.Forms.Button buttonsub;
        private System.Windows.Forms.Button buttonmult;
        private System.Windows.Forms.Button buttondiv;
    }
}

