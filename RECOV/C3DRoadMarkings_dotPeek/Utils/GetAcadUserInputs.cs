// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Utils.GetAcadUserInputs
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System;
using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Utils;

public class GetAcadUserInputs
{
  public static ObjectId[] GetPolylineIds(bool bAllowMultiple = false)
  {
    ObjectId[] polylineIds = (ObjectId[]) null;
    try
    {
      Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
      Database database = mdiActiveDocument.Database;
      TypedValue[] typedValueArray = new TypedValue[1];
      typedValueArray.SetValue((object) new TypedValue(0, (object) "LWPOLYLINE"), 0);
      SelectionFilter selectionFilter = new SelectionFilter(typedValueArray);
      PromptSelectionOptions selectionOptions = new PromptSelectionOptions()
      {
        SingleOnly = true,
        SinglePickInSpace = true
      };
      PromptSelectionResult selection = mdiActiveDocument.Editor.GetSelection(selectionOptions);
      if (selection.Status == 5100)
      {
        SelectionSet selectionSet = selection.Value;
        if (selectionSet != null)
          polylineIds = selectionSet.GetObjectIds();
      }
    }
    catch (Exception ex)
    {
    }
    return polylineIds;
  }

  public static List<Polyline> GetPolyline(string selctionMsg = "", bool bAllowMultiple = false)
  {
    List<Polyline> polyline1 = (List<Polyline>) null;
    try
    {
      Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
      Database database = mdiActiveDocument.Database;
      TypedValue[] typedValueArray = new TypedValue[1];
      typedValueArray.SetValue((object) new TypedValue(0, (object) "LWPOLYLINE"), 0);
      SelectionFilter selectionFilter = new SelectionFilter(typedValueArray);
      PromptSelectionOptions selectionOptions = new PromptSelectionOptions()
      {
        SingleOnly = true,
        SinglePickInSpace = true
      };
      if (!string.IsNullOrEmpty(selctionMsg))
        selectionOptions.MessageForAdding = selctionMsg;
      using (Transaction transaction = database.TransactionManager.StartTransaction())
      {
        PromptSelectionResult selection = mdiActiveDocument.Editor.GetSelection(selectionOptions);
        if (selection.Status == 5100)
        {
          SelectionSet selectionSet = selection.Value;
          if (selectionSet != null)
          {
            polyline1 = new List<Polyline>();
            foreach (ObjectId objectId in selectionSet.GetObjectIds())
            {
              Entity entity = (Entity) transaction.GetObject(objectId, (OpenMode) 0);
              if (DisposableWrapper.op_Inequality((DisposableWrapper) entity, (DisposableWrapper) null))
              {
                Polyline polyline2 = entity as Polyline;
                polyline1.Add(polyline2);
              }
            }
          }
        }
        transaction.Commit();
      }
    }
    catch (Exception ex)
    {
    }
    return polyline1;
  }

  public static Polyline GetSinglePolyline(string selctionMsg = "")
  {
    Polyline singlePolyline = (Polyline) null;
    try
    {
      Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
      Database database = mdiActiveDocument.Database;
      TypedValue[] typedValueArray = new TypedValue[1];
      typedValueArray.SetValue((object) new TypedValue(0, (object) "LWPOLYLINE"), 0);
      SelectionFilter selectionFilter = new SelectionFilter(typedValueArray);
      PromptSelectionOptions selectionOptions = new PromptSelectionOptions()
      {
        SingleOnly = true,
        SinglePickInSpace = true
      };
      if (!string.IsNullOrEmpty(selctionMsg))
        selectionOptions.MessageForAdding = selctionMsg;
      using (Transaction transaction = database.TransactionManager.StartTransaction())
      {
        PromptSelectionResult selection = mdiActiveDocument.Editor.GetSelection(selectionOptions);
        if (selection.Status == 5100)
        {
          SelectionSet selectionSet = selection.Value;
          if (selectionSet != null)
          {
            foreach (ObjectId objectId in selectionSet.GetObjectIds())
            {
              Entity entity = (Entity) transaction.GetObject(objectId, (OpenMode) 0);
              if (DisposableWrapper.op_Inequality((DisposableWrapper) entity, (DisposableWrapper) null))
                singlePolyline = entity as Polyline;
            }
          }
        }
        transaction.Commit();
      }
    }
    catch (Exception ex)
    {
    }
    return singlePolyline;
  }

  public static Entity GetEntiy() => (Entity) null;

  public static bool GetPointFromUser(out Point3d pt, string msg = "\n Enter the point of the Insertion")
  {
    pt = new Point3d();
    Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
    Database database = mdiActiveDocument.Database;
    PromptPointOptions promptPointOptions = new PromptPointOptions("");
    ((PromptOptions) promptPointOptions).Message = msg;
    PromptPointResult point = mdiActiveDocument.Editor.GetPoint(promptPointOptions);
    if (((PromptResult) point).Status != 5100)
      return false;
    pt = point.Value;
    ((PromptOptions) promptPointOptions).Message = string.Empty;
    return true;
  }

  public static bool GetPointFromUser(Document acDoc, out Point3d pt, string msg = "\n Enter the point of the Insertion")
  {
    bool pointFromUser = false;
    pt = new Point3d();
    Database database = acDoc.Database;
    PromptPointOptions promptPointOptions = new PromptPointOptions("");
    ((PromptOptions) promptPointOptions).Message = msg;
    PromptPointResult point = acDoc.Editor.GetPoint(promptPointOptions);
    if (((PromptResult) point).Status == 5100)
    {
      pt = point.Value;
      pointFromUser = true;
    }
    ((PromptOptions) promptPointOptions).Message = string.Empty;
    return pointFromUser;
  }

  public static double GetDistance(string msg = "Distance(mm) from center line: ")
  {
    double distance1 = 0.8;
    Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
    Database database = mdiActiveDocument.Database;
    PromptDistanceOptions promptDistanceOptions1 = new PromptDistanceOptions(msg);
    promptDistanceOptions1.UseBasePoint = false;
    ((PromptNumericalOptions) promptDistanceOptions1).AllowArbitraryInput = true;
    promptDistanceOptions1.DefaultValue = distance1;
    PromptDistanceOptions promptDistanceOptions2 = promptDistanceOptions1;
    PromptDoubleResult distance2 = mdiActiveDocument.Editor.GetDistance(promptDistanceOptions2);
    if (((PromptResult) distance2).Status == 5100)
      distance1 = distance2.Value;
    return distance1;
  }

  public static bool GetYesNo(string msg = "\nEnter Yes to reverse the direction:")
  {
    bool yesNo = false;
    Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
    Database database = mdiActiveDocument.Database;
    PromptKeywordOptions promptKeywordOptions = new PromptKeywordOptions("");
    ((PromptOptions) promptKeywordOptions).Message = msg;
    ((PromptOptions) promptKeywordOptions).Keywords.Add("Yes");
    ((PromptOptions) promptKeywordOptions).Keywords.Add("NO");
    promptKeywordOptions.AllowArbitraryInput = false;
    promptKeywordOptions.AllowNone = true;
    ((PromptOptions) promptKeywordOptions).Keywords.Default = "NO";
    PromptResult keywords = mdiActiveDocument.Editor.GetKeywords(promptKeywordOptions);
    if (keywords.Status == 5100 && keywords.StringResult.Equals("Yes"))
      yesNo = true;
    return yesNo;
  }
}
