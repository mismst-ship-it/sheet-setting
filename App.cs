using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.Revit;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;


namespace sheet_setting
{
    internal class App : IExternalApplication
    {
        public static UIControlledApplication? UIControlApp = null;
        static string AddInPath = typeof(App).Assembly.Location;
        static string? ButtonIconsFolder = Path.GetDirectoryName(AddInPath);
        public static string AppName = Path.GetFileNameWithoutExtension(AddInPath);

        public Result OnStartup(UIControlledApplication app)
        {
            UIControlApp = app;

            try
            {
                string tabname = "Tab Name";
                try { app.CreateRibbonTab(tabname); } catch { }

                RibbonPanel? ribbonPanel = null;
                List<RibbonPanel> listRibbonPanel = app.GetRibbonPanels();

                if (listRibbonPanel.Count > 0)
                {
                    foreach (RibbonPanel rp in listRibbonPanel)
                    {
                        if (rp.Name == "Tab Name")
                        {
                            ribbonPanel = rp;
                            break;
                        }
                    }
                }

                if (ribbonPanel == null)
                    ribbonPanel = app.CreateRibbonPanel(tabname, "Test");

                if (ribbonPanel != null)
                {
                    {
                        bool bFound = false;

                        foreach (RibbonItem item in ribbonPanel.GetItems())
                        {
                            if (item.Name == "Test")
                                bFound = true;
                        }
                        if (!bFound)
                        {
                            PushButton? pushBotton = ribbonPanel.AddItem(new PushButtonData("Test", "Test", AddInPath, "Modal.Command")) as PushButton;
                            if (pushBotton != null)
                            {
                                pushBotton.ToolTip = "Create Model";
                                //pushBotton.LargeImage = GetBitmapSource(AutoSlab.Properties.Resources.Autoslab);
                                //pushBotton.Image = GetBitmapSource(DataFlow.Properties.Resources.MJS);
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        private System.Windows.Media.Imaging.BitmapSource GetBitmapSource(System.Drawing.Bitmap _image)
        {
            System.Drawing.Bitmap bitmap = _image;
            BitmapSource bitmapSource = System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                                            bitmap.GetHbitmap(),
                                            System.IntPtr.Zero,
                                            System.Windows.Int32Rect.Empty,
                                            System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());

            return bitmapSource;
        }
    }
}
