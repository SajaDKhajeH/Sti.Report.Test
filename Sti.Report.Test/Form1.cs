using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Stimulsoft.Report;

namespace Sti.Report.Test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var report = StiHelper.GetReport("Report sample.mrt");
            var logo = Image.FromFile(Path.Combine(Application.StartupPath, "barcode.jpg"));
            //report.Dictionary.Variables["VarLogo"].ValueObject = logo;
            //report.Dictionary.Variables["VarReportTitle"].Value = "آموزشگاه زبان";
            //report.RegData("Students", Student.GetStudents(100));
            report.Dictionary.Variables["QCode"].Value = textBox1.Text;
            report.Render();
            //report.Show(this);
            //report.Print();
            report.ShowWithRibbonGUI(this);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var report = StiHelper.GetReport("chart.mrt");

            DataTable dt = new DataTable("Sales");
            dt.Columns.Add("Month", typeof(string));
            dt.Columns.Add("Amount", typeof(int));

            dt.Rows.Add("فروردین", 120);
            dt.Rows.Add("اردیبهشت", 180);
            dt.Rows.Add("خرداد", 90);
            dt.Rows.Add("تیر", 200);

            // بارگذاری گزارش

            // اتصال دیتا به گزارش
            report.RegData("SalesData", dt);
            report.Dictionary.Synchronize();


            var logo = Image.FromFile(Path.Combine(Application.StartupPath, "barcode.jpg"));
            //report.Dictionary.Variables["QCode"].Value = textBox1.Text;
            report.Render();
            stiViewerControl1.Report = report;
            //report.ShowWithRibbonGUI(this);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var report = StiHelper.GetReport("StudntsReport.mrt");
            //var logo = Image.FromFile(Path.Combine(Application.StartupPath, "barcode.jpg"));
            //report.Dictionary.Variables["VarLogo"].ValueObject = logo;
            //report.Dictionary.Variables["VarReportTitle"].Value = "آموزشگاه زبان";
            //report.RegData("Students", Student.GetStudents(100));
            report.Dictionary.Variables["VarAcademyName"].Value = "آموزشگاه زبان";
            var students = Student.GetStudents(100);
            report.RegData("ListStudents", students);
            report.Dictionary.Synchronize();
            report.Render();
            //report.Show(this);
            //report.Print();
            report.ShowWithRibbonGUI(this);
        }
    }
}
