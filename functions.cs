using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI.Selection;

namespace sheet_setting
{
    public class functions
    {
        public static class UserInputHelper
        {
            public static XYZ GetInsertionPoint(UIDocument uidoc)
            {
                try
                {
                    // PickPoint 메서드를 사용하여 좌표를 얻습니다.
                    return uidoc.Selection.PickPoint(
                        ObjectSnapTypes.None,
                        "뷰포트를 배치할 중심점을 지정하고 클릭해 주세요."
                    );
                }
                catch (OperationCanceledException)
                {
                    // 사용자가 ESC 또는 취소한 경우
                    return null;
                }
                catch (Exception ex)
                {
                    Autodesk.Revit.UI.TaskDialog.Show("오류", "좌표 지정 중 예기치 않은 오류가 발생했습니다: " + ex.Message);
                    return null;
                }
            }
        }

       
            public static ViewSheet CreateAndPlaceView(
                Document doc,
                ElementId titleBlockId,
                ElementId viewId,
                XYZ insertionPoint,
                string sheetNumber,
                string sheetName)
            {
                // 1. 새 시트 생성
                ViewSheet newSheet = ViewSheet.Create(doc, titleBlockId);
                if (newSheet == null) return null;

                // 2. 시트 정보 설정
                newSheet.SheetNumber = sheetNumber;
                newSheet.Name = sheetName;

                // 3. Viewport 생성 및 배치
                Viewport.Create(
                    doc,
                    newSheet.Id,
                    viewId,
                    insertionPoint
                );

                return newSheet;
            }

            // Title Block Type을 찾는 함수
            public static FamilySymbol FindTitleBlockType(Document doc, string typeName)
            {
                return new FilteredElementCollector(doc)
                    .OfCategory(BuiltInCategory.OST_TitleBlocks)
                    .WhereElementIsElementType()
                    .Cast<FamilySymbol>()
                    .FirstOrDefault(s => s.Name.Contains(typeName));
            }

            // 배치할 View를 찾는 함수
            public static Autodesk.Revit.DB.View FindViewToPlace(Document doc, string viewName)
            {
                return new FilteredElementCollector(doc)
                   .OfClass(typeof(ViewPlan))
                   .Cast<Autodesk.Revit.DB.View>()
                   .FirstOrDefault(v => v.Name.Contains(viewName) && !v.IsTemplate);
            }        
    }
}
