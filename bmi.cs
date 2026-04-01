using System;
using System.Drawing;
using System.Windows.Forms;

namespace BMI計算機
{
    public partial class frmBMI : Form
    {
        string[] strResultList = { "體重過輕", "健康體位", "體位過重", "輕度肥胖", "中度肥胖", "重度肥胖" };
        Color[] colorList = { Color.Blue, Color.Green, Color.Orange, Color.DarkOrange, Color.Red, Color.Purple };

        public frmBMI() { InitializeComponent(); }

        private void btnRun_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtHeight.Text, out double h) || h <= 0) return;
            if (!double.TryParse(txtWeight.Text, out double w) || w <= 0) return;

            double bmi = w / (Math.Pow(h / 100, 2));
            int i = bmi < 18.5 ? 0 : bmi < 24 ? 1 : bmi < 27 ? 2 : bmi < 30 ? 3 : bmi < 35 ? 4 : 5;

            lblResult.Text = $"{bmi:F2} ({strResultList[i]})";
            lblResult.BackColor = colorList[i];
        }
    }
}