using System;
using System.Windows.Forms;

namespace BMI計算機
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmBMI()); // 啟動 BMI 表單
        }
    }
}