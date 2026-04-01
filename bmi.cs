using System;
using System.Drawing;
using System.Windows.Forms;

namespace BMI計算機
{
    public partial class frmBMI : Form
    {
        [cite_start]// 定義結果文字與顏色陣列 [cite: 511, 512]
        string[] strResultList = { "體重過輕", "健康體位", "體位過重", "輕度肥胖", "中度肥胖", "重度肥胖" };
        Color[] colorList = { Color.Blue, Color.Green, Color.Orange, Color.DarkOrange, Color.Red, Color.Purple };

        public frmBMI()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            [cite_start]// 驗證輸入 [cite: 458]
            bool isHeightValid = double.TryParse(txtHeight.Text, out double height);
            bool isWeightValid = double.TryParse(txtWeight.Text, out double weight);

            if (!isHeightValid || height <= 0) {
                [cite_start]MessageBox.Show("請輸入有效的身高數值。", "身高值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error); [cite: 462, 463]
                return;
            }

            if (!isWeightValid || weight <= 0) {
                [cite_start]MessageBox.Show("請輸入有效的體重數值。", "體重值錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error); [cite: 474, 479]
                return;
            }

            [cite_start]// BMI 計算 [cite: 507, 509]
            double h = height / 100;
            double bmi = weight / (h * h);

            [cite_start]// 判斷體位索引 [cite: 517, 526]
            int resultIndex = 0;
            if (bmi < 18.5) resultIndex = 0;
            else if (bmi < 24) resultIndex = 1;
            else if (bmi < 27) resultIndex = 2;
            else if (bmi < 30) resultIndex = 3;
            else if (bmi < 35) resultIndex = 4;
            else resultIndex = 5;

            [cite_start]// 顯示結果 [cite: 527, 529]
            lblResult.Text = $"{bmi:F2} ({strResultList[resultIndex]})";
            lblResult.BackColor = colorList[resultIndex];
        }
    }
}
