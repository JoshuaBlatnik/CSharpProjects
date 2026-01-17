using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace FiveMErrorLogger
{
    public partial class Form2 : Form
    {
        public Form2(int[] errorCounts, string[] errorSources)
        {
            InitializeComponent();

            int total = errorCounts.Sum();
            int maxIndex = Array.IndexOf(errorCounts, errorCounts.Max());

            Label lblTotal = new Label()
            {
                Text = $"Total Errors: {total}",
                Location = new Point(10, 10),
                AutoSize = true
            };

            Label lblTop = new Label()
            {
                Text = $"Top Source: {errorSources[maxIndex]} ({errorCounts[maxIndex]})",
                Location = new Point(10, 40),
                AutoSize = true
            };

            Controls.Add(lblTotal);
            Controls.Add(lblTop);

            if (total == 0)
            {
                Label lblMsg = new Label()
                {
                    Text = "No errors logged.",
                    Location = new Point(10, 70),
                    AutoSize = true,
                    ForeColor = Color.Green
                };
                Controls.Add(lblMsg);
            }
        }
    }
}