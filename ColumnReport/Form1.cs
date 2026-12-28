using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ColumnReport
{
    public partial class Form1 : System.Windows.Forms.Form
    {
            private Document _doc;

            public Form1(ExternalCommandData data)
            {
                InitializeComponent();
                _doc = data.Application.ActiveUIDocument.Document;
            }

            private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = dlg.SelectedPath;
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://www.linkedin.com/in/yara-hossam-mohamed-33b204243/",
                UseShellExecute = true
            });
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || !Directory.Exists(textBox1.Text))
            {
                MessageBox.Show("Please choose a valid folder.");
                return;
            }

            var collector = new FilteredElementCollector(_doc)
                .OfCategory(BuiltInCategory.OST_StructuralColumns)
                .WhereElementIsNotElementType()
                .ToList();

            if (!collector.Any())
            {
                MessageBox.Show("No columns found.");
                return;
            }

            string filePath = Path.Combine(textBox1.Text,
                $"{Path.GetFileNameWithoutExtension(_doc.PathName)}-Columns Report [{DateTime.Now:yyyy-MM-dd_hh-mm-ss tt}].xlsx");
            using (var package = new ExcelPackage())
            {
                var sheet = package.Workbook.Worksheets.Add("Columns Report");

                string[] headers =
                {
                    "Family", "Type", "ID",
                    "Easting (m)", "Northing (m)",
                    "Base Level", "Base Offset (m)",
                    "Top Level", "Top Offset (m)",
                    "Height (m)", "Volume (m³)"
                };

                for (int i = 0; i < headers.Length; i++)
                    sheet.Cells[1, i + 1].Value = headers[i];

                sheet.Cells[1, 1, 1, headers.Length].Style.Font.Bold = true;
                sheet.Cells[1, 1, 1, headers.Length].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                int row = 2;

                foreach (FamilyInstance c in collector)
                {
                    LocationPoint loc = c.Location as LocationPoint;
                    double easting = loc?.Point.X ?? 0;
                    double northing = loc?.Point.Y ?? 0;


                    double ftToM = 0.3048;
                    easting *= ftToM;
                    northing *= ftToM;


                    sheet.Cells[row, 1].Value = c.Symbol.Family.Name;
                    sheet.Cells[row, 2].Value = c.Symbol.Name;
                    sheet.Cells[row, 3].Value = c.Id.IntegerValue;

    
                    sheet.Cells[row, 4].Value = easting;
                    sheet.Cells[row, 5].Value = northing;

  
                    sheet.Cells[row, 6].Value = c.LookupParameter("Base Level")?.AsValueString() ?? "";
                    sheet.Cells[row, 7].Value = (c.LookupParameter("Base Offset")?.AsDouble() ?? 0) * ftToM;
                    sheet.Cells[row, 8].Value = c.LookupParameter("Top Level")?.AsValueString() ?? "";
                    sheet.Cells[row, 9].Value = (c.LookupParameter("Top Offset")?.AsDouble() ?? 0) * ftToM;


                    sheet.Cells[row, 10].Value = (c.LookupParameter("Unconnected Height")?.AsDouble() ?? 0) * ftToM;
                    sheet.Cells[row, 11].Value = (c.LookupParameter("Volume")?.AsDouble() ?? 0) * Math.Pow(ftToM, 3);

                    row++;
                }
                
                string rvtName = Path.GetFileNameWithoutExtension(_doc.PathName);
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd_hh-mm-ss tt");
                string fileName = $"{rvtName}-Columns Report [{timestamp}].xlsx";
                string fullPath = Path.Combine(textBox1.Text, fileName);

                package.SaveAs(new FileInfo(fullPath));
                Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
            
            sheet.Cells.AutoFitColumns();
             package.SaveAs(new FileInfo(filePath));

                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                MessageBox.Show("Export complete!");
            }
        }
    }
}
    

