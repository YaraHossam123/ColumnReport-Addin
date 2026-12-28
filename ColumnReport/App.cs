using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ColumnReport
{
    public class App : IExternalApplication
    {
        public Result OnShutdown(UIControlledApplication uicapp)
        {
            return Result.Succeeded;
        }

        public Result OnStartup(UIControlledApplication uicapp)
        {
            CreatePushButton(uicapp);
            return Result.Succeeded;
        }
        private void CreatePushButton(UIControlledApplication uicapp)
        {
            string tabName = "KAITECH-BD-R09";
            string panelName = "Structure";
            try
            {
                uicapp.CreateRibbonTab(tabName);
            }
            catch
            {
            }

            List<RibbonPanel> panels = uicapp.GetRibbonPanels(tabName);
            RibbonPanel panel = panels.FirstOrDefault(p => p.Name == panelName);

            if (panel == null)
            {
                panel = uicapp.CreateRibbonPanel(tabName, panelName);
            }
            Assembly assembly = Assembly.GetExecutingAssembly();

            var existing = panel.GetItems()
                    .OfType<PushButton>()
                    .FirstOrDefault(i => i.Name == "ColumnsReportBtn");

            if (existing == null)
            {
                PushButtonData pbData = new PushButtonData(
                "ColumnsReportBtn",
                "Columns Report",
                assembly.Location,
                "ColumnReport.Command"
            );

                PushButton pushButton = panel.AddItem(pbData) as PushButton;

                pushButton.ToolTip = "Exports a Columns Report to Excel.";

                pushButton.LargeImage= new BitmapImage(new Uri($@"{Path.GetDirectoryName(assembly.Location)}\icons8-export-excel-32.png"));
            }

        }
    }
}





