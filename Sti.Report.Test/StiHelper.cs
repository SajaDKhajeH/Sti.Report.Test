using Stimulsoft.Report;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sti.Report.Test
{
    internal static class StiHelper
    {
        public static StiReport GetReport(string name)
        {
            string dir = Path.Combine(Application.StartupPath, "Report");
            string path = Path.Combine(dir, name);

            string appDataDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string stimulDir = Path.Combine(appDataDir, "Stimulsoft");
            string licenseDes = Path.Combine(stimulDir, "license.key");
            if (!File.Exists(licenseDes))
            {
                string licenseSrc = Path.Combine(dir, "license.key");
                File.Copy(licenseSrc, licenseDes);
            }
            string accDes = Path.Combine(stimulDir, "account.dat");
            if (!File.Exists(accDes))
            {
                string accSrc = Path.Combine(dir, "account.dat");
                File.Copy(accSrc, accDes);
            }
            StiReport report = new StiReport();
            report.Load(path);
            return report;
        }

    }
}
