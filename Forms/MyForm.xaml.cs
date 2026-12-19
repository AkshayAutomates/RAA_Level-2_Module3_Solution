using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Autodesk.Revit.DB;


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
            this.DialogResult = true;
            grdData.CommitEdit(DataGridEditingUnit.Row, true);
            this.Close();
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
    }
}
