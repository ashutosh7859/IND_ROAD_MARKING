// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Utils.LineUtils
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using System;

#nullable disable
namespace C3DRoadMarkings.Utils;

public class LineUtils
{
  public static void SetPLineGlobalWidth(Document acDoc, Polyline pLine, double globalWidth)
  {
    using (acDoc.LockDocument())
    {
      Database database = acDoc.Database;
      using (Transaction transaction = ((TransactionManager) acDoc.TransactionManager).StartTransaction())
      {
        (transaction.GetObject(((DBObject) pLine).ObjectId, (OpenMode) 1) as Polyline).ConstantWidth = globalWidth;
        transaction.Commit();
      }
    }
  }

  public static Polyline OffsetPolylines(Document acDoc, Polyline pLine, double offset)
  {
    Polyline polyline = (Polyline) null;
    using (acDoc.LockDocument())
    {
      Database database = acDoc.Database;
      using (Transaction transaction = ((TransactionManager) acDoc.TransactionManager).StartTransaction())
      {
        BlockTable blockTable = transaction.GetObject(database.BlockTableId, (OpenMode) 0) as BlockTable;
        BlockTableRecord blockTableRecord = transaction.GetObject(((SymbolTable) blockTable)[BlockTableRecord.ModelSpace], (OpenMode) 1) as BlockTableRecord;
        foreach (Entity offsetCurve in ((Curve) pLine).GetOffsetCurves(offset))
        {
          blockTableRecord.AppendEntity(offsetCurve);
          transaction.AddNewlyCreatedDBObject((DBObject) offsetCurve, true);
          polyline = offsetCurve as Polyline;
        }
        transaction.Commit();
      }
    }
    return polyline;
  }

  public static bool IsPointOnPolyline(Polyline pl, Point3d pt)
  {
    bool flag = false;
    try
    {
      for (int index = 0; index < pl.NumberOfVertices; ++index)
      {
        Curve3d curve3d = (Curve3d) null;
        SegmentType segmentType = pl.GetSegmentType(index);
        if (segmentType == 1)
          curve3d = (Curve3d) pl.GetArcSegmentAt(index);
        else if (segmentType == 0)
          curve3d = (Curve3d) pl.GetLineSegmentAt(index);
        if (DisposableWrapper.op_Inequality((DisposableWrapper) curve3d, (DisposableWrapper) null))
        {
          flag = curve3d.IsOn(pt);
          if (flag)
            break;
        }
      }
    }
    catch (Exception ex)
    {
    }
    return flag;
  }

  public static Polyline AddPolylineByPoins(Document acDoc, Point3d startPt, Point3d endPt)
  {
    Polyline polyline = (Polyline) null;
    Database database = acDoc.Database;
    using (acDoc.LockDocument())
    {
      using (Transaction transaction = database.TransactionManager.StartTransaction())
      {
        BlockTable blockTable = transaction.GetObject(database.BlockTableId, (OpenMode) 0) as BlockTable;
        BlockTableRecord blockTableRecord = transaction.GetObject(((SymbolTable) blockTable)[BlockTableRecord.ModelSpace], (OpenMode) 1) as BlockTableRecord;
        polyline = new Polyline();
        ((Entity) polyline).SetDatabaseDefaults();
        polyline.AddVertexAt(0, new Point2d(((Point3d) ref startPt).X, ((Point3d) ref startPt).Y), 0.0, 0.0, 0.0);
        polyline.AddVertexAt(1, new Point2d(((Point3d) ref endPt).X, ((Point3d) ref endPt).Y), 0.0, 0.0, 0.0);
        blockTableRecord.AppendEntity((Entity) polyline);
        transaction.AddNewlyCreatedDBObject((DBObject) polyline, true);
        transaction.Commit();
      }
    }
    return polyline;
  }

  public static Polyline AddPolylineByPoinsCollection(
    Document acDoc,
    Point3dCollection pnts,
    bool closed = true)
  {
    Polyline polyline = (Polyline) null;
    Database database = acDoc.Database;
    using (acDoc.LockDocument())
    {
      using (Transaction transaction = database.TransactionManager.StartTransaction())
      {
        BlockTable blockTable = transaction.GetObject(database.BlockTableId, (OpenMode) 0) as BlockTable;
        BlockTableRecord blockTableRecord = transaction.GetObject(((SymbolTable) blockTable)[BlockTableRecord.ModelSpace], (OpenMode) 1) as BlockTableRecord;
        polyline = new Polyline();
        ((Entity) polyline).SetDatabaseDefaults();
        for (int index = 0; index < pnts.Count; ++index)
        {
          Point2d point2d;
          ref Point2d local = ref point2d;
          Point3d pnt1 = pnts[index];
          double x = ((Point3d) ref pnt1).X;
          Point3d pnt2 = pnts[index];
          double y = ((Point3d) ref pnt2).Y;
          // ISSUE: explicit constructor call
          ((Point2d) ref local).\u002Ector(x, y);
          polyline.AddVertexAt(index, point2d, 0.0, 0.0, 0.0);
        }
        polyline.Closed = closed;
        blockTableRecord.AppendEntity((Entity) polyline);
        transaction.AddNewlyCreatedDBObject((DBObject) polyline, true);
        transaction.Commit();
      }
    }
    return polyline;
  }

  public static bool AddHatchingTOPolyline(Document acDoc, Polyline pLine)
  {
    bool polyline = false;
    using (acDoc.LockDocument())
    {
      Database database = acDoc.Database;
      using (acDoc.LockDocument())
      {
        using (Transaction transaction = database.TransactionManager.StartTransaction())
        {
          BlockTable blockTable = transaction.GetObject(database.BlockTableId, (OpenMode) 0) as BlockTable;
          BlockTableRecord blockTableRecord = transaction.GetObject(((SymbolTable) blockTable)[BlockTableRecord.ModelSpace], (OpenMode) 1) as BlockTableRecord;
          ObjectIdCollection objectIdCollection = new ObjectIdCollection();
          objectIdCollection.Add(((DBObject) pLine).ObjectId);
          Hatch hatch = new Hatch();
          Vector3d vector3d;
          // ISSUE: explicit constructor call
          ((Vector3d) ref vector3d).\u002Ector(0.0, 0.0, 1.0);
          hatch.Normal = vector3d;
          hatch.Elevation = 0.0;
          hatch.PatternScale = 1.0;
          hatch.SetHatchPattern((HatchPatternType) 1, "_SOLID");
          ((Entity) hatch).ColorIndex = 1;
          blockTableRecord.AppendEntity((Entity) hatch);
          transaction.AddNewlyCreatedDBObject((DBObject) hatch, true);
          hatch.Associative = true;
          hatch.AppendLoop((HatchLoopTypes) 0, objectIdCollection);
          hatch.EvaluateHatch(true);
          transaction.Commit();
          polyline = true;
        }
      }
      return polyline;
    }
  }
}
