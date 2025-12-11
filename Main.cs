using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using sheet_setting;
using sheet_setting.Servives;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Forms;
using TaskDialog = Autodesk.Revit.UI.TaskDialog;


namespace sheet_setting
{
    public partial class Main : System.Windows.Forms.Form
    {
        private UIApplication _uiApp;
        private UIDocument _uiDoc;
        private Document _doc;
        private GenericExternalEventHandler _eventHandler;
        private ExternalEvent? _externalEvent;
        string Message="";
        

        public Main(UIApplication uiApp)
        {
            InitializeComponent();
            _uiApp = uiApp;
            _doc = uiApp.ActiveUIDocument.Document;
            _eventHandler = new GenericExternalEventHandler();
            _externalEvent = ExternalEvent.Create(_eventHandler);
        }
     // 한 점을 찍었을때 그 위치에 시트가 생성
     // 뷰도 볼수있게 불러오기

        #region 단일쓰레드 안정성 확보
        public void DozeOff()
        {
            EnableCommands(false);
        }
        public void WakeUp()
        {
            EnableCommands(true);
        }
        private void EnableCommands(bool status)
        {
            foreach (System.Windows.Forms.Control ctrl in this.Controls)
            {
                ctrl.Enabled = status;
            }
        }

        #endregion


        private void Main_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_externalEvent != null)
            {
                _externalEvent.Dispose();
                _externalEvent = null;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {

            try
            {

                DozeOff();
                _eventHandler.ActionToExecute = (app) =>
                {
                    XYZ insertionPoint = functions.UserInputHelper.GetInsertionPoint(_uiDoc);
                    if (insertionPoint == null) return;

                    FamilySymbol titleBlockType = functions.FindTitleBlockType(_doc, "A1");
                    Autodesk.Revit.DB.View viewToPlace = functions.FindViewToPlace(_doc, "L1");
                    if (titleBlockType == null || viewToPlace == null)
                    {
                        MessageBox.Show("필요한 Title Block(A1) 또는 뷰(1층 평면도)를 찾을 수 없습니다.", "오류", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                        return;
                    }
                    using (Transaction t = new Transaction(_doc, "Create Sheet and Place Viewport"))
                    {
                        t.Start();
                        try
                        {
                            ViewSheet newSheet = functions.CreateAndPlaceView(
                                _doc,
                                titleBlockType.Id,
                                viewToPlace.Id,
                                insertionPoint,
                                "A-101",
                                "First Floor Plan"
                            );

                            if (newSheet == null) throw new Exception("시트 생성 중 알 수 없는 오류 발생.");

                            t.Commit();
                            MessageBox.Show($"시트 {newSheet.SheetNumber}에 뷰포트가 배치되었습니다.", "성공");
                        }
                        catch (Exception ex)
                        {
                            string message = "생성 및 배치 중 오류: " + ex.Message;
                            if (t.HasStarted()) t.RollBack();
                            MessageBox.Show(message, "오류", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                        }
                    }
                    ;
                    // ExternalEvent 실행
                    _externalEvent?.Raise();
                    // 잠시 대기
                    System.Threading.Thread.Sleep(100);
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying colors:\n{ex.Message}",
                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                WakeUp();
            }
        }
                

    
    }


};

    
