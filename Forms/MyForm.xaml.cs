using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Autodesk.Revit.DB;
using ClosedXML.Excel;
using Microsoft.Win32;

namespace RAA_Level_2_Module3_Solution
{
    /// <summary>
    /// Interaction logic for Window.xaml
    /// </summary>
    public partial class MyForm : Window
    {
        ObservableCollection<SheetData> sheetData { get; set; }
        ObservableCollection<string> titleBlockList { get; set; }
        
        ObservableCollection<string> planViewList { get; set; }

        public MyForm(List<string> tb, List<ViewPlan> pv)
        {
            InitializeComponent();
            sheetData = new ObservableCollection<SheetData>
            {
                new SheetData()
                
            };
            
            titleBlockList = new ObservableCollection<string>(tb);
            planViewList = new ObservableCollection<string>(pv.Select(p => p.Name));

            grdData.ItemsSource = sheetData;
            
            cbx_titleblocks.ItemsSource = titleBlockList;
           
            cbx_planViews.ItemsSource = planViewList;
        }

        private void btn_OK_Click(object sender, RoutedEventArgs e)
        {
            grdData.CommitEdit(DataGridEditingUnit.Cell, true);
            grdData.CommitEdit(DataGridEditingUnit.Row, true);

            DialogResult = true;
            Close();
        }

        private void btn_Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            sheetData.Add(new SheetData());
        }
        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (SheetData curRow in sheetData)
                {
                    if (grdData.SelectedItem == curRow)
                        sheetData.Remove(curRow);
                }
            }
            catch (Exception)
            { 
            }

        }

        public List<SheetData> GetData()
        {
            return sheetData.ToList();
        }

        public class SheetData
        {
            public string sheetNumber { get; set; }
            public string sheetName { get; set; }
            public bool isPlaceholder { get; set; }
            public string titleBlocks { get; set; }
            public string planViews { get; set; } = string.Empty;
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                Title = "Import Sheet Data"
            };

            if (openFileDialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                {
                    IXLWorksheet worksheet = workbook.Worksheets.FirstOrDefault();

                    if (worksheet == null)
                    {
                        MessageBox.Show(
                            "The Excel file does not contain a worksheet.",
                            "Import Error",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);

                        return;
                    }

                    ObservableCollection<SheetData> importedData =
                        new ObservableCollection<SheetData>();

                    foreach (IXLRow row in worksheet.RowsUsed().Skip(1))
                    {
                        string sheetNumber = row.Cell(1).GetString();
                        string sheetName = row.Cell(2).GetString();
                        string isPlaceholderText = row.Cell(3).GetString();
                        string titleBlock = row.Cell(4).GetString();
                        string planView = row.Cell(5).GetString();

                        if (string.IsNullOrWhiteSpace(sheetNumber) &&
                            string.IsNullOrWhiteSpace(sheetName) &&
                            string.IsNullOrWhiteSpace(isPlaceholderText) &&
                            string.IsNullOrWhiteSpace(titleBlock) &&
                            string.IsNullOrWhiteSpace(planView))
                        {
                            continue;
                        }

                        bool isPlaceholder = false;
                        bool.TryParse(isPlaceholderText, out isPlaceholder);

                        importedData.Add(new SheetData
                        {
                            sheetNumber = sheetNumber,
                            sheetName = sheetName,
                            isPlaceholder = isPlaceholder,
                            titleBlocks = titleBlock,
                            planViews = planView
                        });
                    }

                    sheetData.Clear();

                    foreach (SheetData importedRow in importedData)
                    {
                        sheetData.Add(importedRow);
                    }

                    if (sheetData.Count == 0)
                    {
                        sheetData.Add(new SheetData());
                    }
                }

                MessageBox.Show(
                    "Sheet data imported successfully.",
                    "Import Complete",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"The Excel file could not be imported.\n\n{exception.Message}",
                    "Import Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void btnExport_Click(object sender, RoutedEventArgs e)
        {
            grdData.CommitEdit(DataGridEditingUnit.Cell, true);
            grdData.CommitEdit(DataGridEditingUnit.Row, true);

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                DefaultExt = ".xlsx",
                AddExtension = true,
                FileName = "SheetData",
                Title = "Export Sheet Data"
            };

            if (saveFileDialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                using (XLWorkbook workbook = new XLWorkbook())
                {
                    IXLWorksheet worksheet = workbook.Worksheets.Add("Sheet Data");

                    worksheet.Cell(1, 1).Value = "Sheet Number";
                    worksheet.Cell(1, 2).Value = "Sheet Name";
                    worksheet.Cell(1, 3).Value = "Is Placeholder";
                    worksheet.Cell(1, 4).Value = "TitleBlock";
                    worksheet.Cell(1, 5).Value = "Plan View";

                    int rowNumber = 2;

                    foreach (SheetData row in sheetData)
                    {
                        if (string.IsNullOrWhiteSpace(row.sheetNumber) &&
                            string.IsNullOrWhiteSpace(row.sheetName) &&
                            string.IsNullOrWhiteSpace(row.titleBlocks) &&
                            string.IsNullOrWhiteSpace(row.planViews) &&
                            !row.isPlaceholder)
                        {
                            continue;
                        }

                        worksheet.Cell(rowNumber, 1).Value = row.sheetNumber ?? string.Empty;
                        worksheet.Cell(rowNumber, 2).Value = row.sheetName ?? string.Empty;
                        worksheet.Cell(rowNumber, 3).Value = row.isPlaceholder;
                        worksheet.Cell(rowNumber, 4).Value = row.titleBlocks ?? string.Empty;
                        worksheet.Cell(rowNumber, 5).Value = row.planViews ?? string.Empty;

                        rowNumber++;
                    }

                    IXLRange usedRange = worksheet.RangeUsed();

                    if (usedRange != null)
                    {
                        usedRange.CreateTable();
                    }

                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(saveFileDialog.FileName);
                }

                MessageBox.Show(
                    "Sheet data exported successfully.",
                    "Export Complete",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception exception)
            {
                MessageBox.Show(
                    $"The Excel file could not be exported.\n\n{exception.Message}",
                    "Export Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
