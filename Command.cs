#region Namespaces
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

#endregion

namespace RAA_Level_2_Module3_Solution
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        public Result Execute(
          ExternalCommandData commandData,
          ref string message,
          ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Application app = uiapp.Application;
            Document doc = uidoc.Document;

            // put any code needed for the form here
            List<string> titleBlocks = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_TitleBlocks)
                .WhereElementIsElementType()
                .Cast<FamilySymbol>()
                .Select(x => x.Name)
                .ToList();

            //getting the plan views from the document
            List<ViewPlan> planViews = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewPlan))
                .Cast<ViewPlan>()
                .Where(v => !v.IsTemplate)
                .ToList();


            // open form
            MyForm currentForm = new MyForm(titleBlocks, planViews)
            {
                Width = 650,
                Height = 400,
                WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen,
                Topmost = true,
            };

            currentForm.ShowDialog();

            // get form data and do something
            if(currentForm.DialogResult == true)
            {
                List<MyForm.SheetData> mySheets = currentForm.GetData();

                Transaction t = new Transaction(doc);
                t.Start("sheet create");
                int counter = 0;
                foreach (MyForm.SheetData sheet in mySheets)
                {
                    string number = sheet.sheetNumber;
                    string name = sheet.sheetName;
                    bool placeholder = sheet.isPlaceholder;
                    string selectedName = sheet.titleBlocks;
                    string selectedPlanView = sheet.planViews;
                    ViewSheet newSheet;
                    if(sheet.isPlaceholder == true)
                    {   
                        newSheet = ViewSheet.CreatePlaceholder(doc);
                        counter++;
                    }

                    else
                    {

                        FamilySymbol titleBlock = new FilteredElementCollector(doc)
                        .OfCategory(BuiltInCategory.OST_TitleBlocks)
                        .WhereElementIsElementType()
                        .Cast<FamilySymbol>()
                        .FirstOrDefault(x => x.Name == selectedName);

                        

                        if (titleBlock == null)
                        {
                            TaskDialog.Show("Error", "TitleBlock is not Selected");
                            continue;
                        }
                        newSheet = ViewSheet.Create(doc, titleBlock.Id);

                        //plan to be place
                        ViewPlan selectedPlan = new FilteredElementCollector(doc)
                            .OfClass(typeof(ViewPlan))
                            .Cast<ViewPlan>()
                            .FirstOrDefault(v => v.Name == selectedPlanView);

                        // Add passed in view onto the center of the sheet
                        UV location = new UV((newSheet.Outline.Max.U - newSheet.Outline.Min.U) / 2,
                                                (newSheet.Outline.Max.V - newSheet.Outline.Min.V) / 2);

                        newSheet.SheetNumber = number;
                        newSheet.Name = name;

                        try
                        {
                            // Create Viewport
                            Viewport newViewPort = Viewport.Create(doc, newSheet.Id, selectedPlan.Id, new XYZ(location.U, location.V, 0));
                        }
                        catch (Exception)
                        {

                            TaskDialog.Show("Error", "Selected View is already placed on other Sheet");
                            continue;
                        }
                        counter++;
                    }
                    

                }
                TaskDialog.Show("Done", $"Created {counter} Sheets Successfully");
                t.Commit();
            }
            

            return Result.Succeeded;
        }

        public static String GetMethod()
        {
            var method = MethodBase.GetCurrentMethod().DeclaringType?.FullName;
            return method;
        }
    }
}
