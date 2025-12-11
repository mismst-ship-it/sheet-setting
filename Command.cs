using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using static System.Windows.Forms.DataFormats;


namespace sheet_setting
{
    [Transaction(TransactionMode.Manual)]
    public class Command : IExternalCommand
    {
        private static Main? m_form = null;
        public static Main? Form
        {
            get => m_form;
            set => m_form = value;
        }

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                UIApplication uiApp = commandData.Application;
                UIDocument uiDoc = uiApp.ActiveUIDocument;
                Document doc = uiDoc.Document;

                // If form is already open, just bring it to front
                if (Form != null && !Form.IsDisposed)
                {
                    Form.Focus();
                    Form.BringToFront();
                    return Result.Succeeded;
                }

                // Create and show modeless form
                Form = new Main(uiApp);
                Form.Show();

                return Result.Succeeded;
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return Result.Failed;
            }
        }
    }
}
