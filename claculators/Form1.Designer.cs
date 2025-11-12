using static System.Net.Mime.MediaTypeNames;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;

namespace claculators
{
    partial class Form1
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
            label1 = new Label();
            textBoxX = new TextBox();
            label2 = new Label();
            textBoxY = new TextBox();
            label3 = new Label();
            buttonCalculate = new Button();
            labelResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 23);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(48, 15);
            label1.TabIndex = 0;
            label1.Text = "(3 * Sin(";
            label1.Click += label1_Click;
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(70, 20);
            textBoxX.Margin = new Padding(4, 3, 4, 3);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(58, 23);
            textBoxX.TabIndex = 1;
            textBoxX.Text = "0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(136, 23);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(39, 15);
            label2.TabIndex = 2;
            label2.Text = ") + 6 *";
            // 
            // textBoxY
            // 
            textBoxY.Location = new Point(183, 21);
            textBoxY.Margin = new Padding(4, 3, 4, 3);
            textBoxY.Name = "textBoxY";
            textBoxY.Size = new Size(58, 23);
            textBoxY.TabIndex = 3;
            textBoxY.Text = "0";
            textBoxY.TextChanged += textBoxY_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(249, 24);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 4;
            label3.Text = ") / 4";
            // 
            // buttonCalculate
            // 
            buttonCalculate.Location = new Point(285, 16);
            buttonCalculate.Margin = new Padding(4, 3, 4, 3);
            buttonCalculate.Name = "buttonCalculate";
            buttonCalculate.Size = new Size(47, 27);
            buttonCalculate.TabIndex = 5;
            buttonCalculate.Text = "=";
            buttonCalculate.UseVisualStyleBackColor = true;
            buttonCalculate.Click += buttonCalculate_Click;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(340, 21);
            labelResult.Margin = new Padding(4, 0, 4, 0);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(13, 15);
            labelResult.TabIndex = 6;
            labelResult.Text = "0";
            labelResult.Click += labelResult_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(655, 385);
            Controls.Add(labelResult);
            Controls.Add(buttonCalculate);
            Controls.Add(label3);
            Controls.Add(textBoxY);
            Controls.Add(label2);
            Controls.Add(textBoxX);
            Controls.Add(label1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Вычисление (3 Sin(x) + 6 y)/4";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBoxX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxY;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button buttonCalculate;
        private System.Windows.Forms.Label labelResult;
    }
}