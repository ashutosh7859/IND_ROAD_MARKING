// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Utils.BlockRefUtils
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.GraphicsInterface;
using Autodesk.AutoCAD.Runtime;
using System;
using System.IO;
using System.Windows;

#nullable disable
namespace C3DRoadMarkings.Utils;

public class BlockRefUtils
{
  public static bool InsertBlockInActiveDoc(string blockName, string fileName)
  {
    bool flag = false;
    Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
    if (BlockRefUtils.IsBlockInAvailableInCurrentDoc(mdiActiveDocument.Database, blockName))
      return true;
    try
    {
      using (Database database1 = new Database(false, true))
      {
        database1.ReadDwgFile(fileName, FileShare.Read, true, "");
        ObjectIdCollection objectIdCollection = new ObjectIdCollection();
        using (Transaction transaction = database1.TransactionManager.StartTransaction())
        {
          BlockTable blockTable = (BlockTable) transaction.GetObject(database1.BlockTableId, (OpenMode) 0);
          foreach (ObjectId objectId in (SymbolTable) blockTable)
            objectId.ToString();
          if (((SymbolTable) blockTable).Has(blockName))
            objectIdCollection.Add(((SymbolTable) blockTable)[blockName]);
          transaction.Commit();
        }
        if (objectIdCollection.Count != 0)
        {
          DocumentLock documentLock = Application.DocumentManager.MdiActiveDocument.LockDocument();
          Database database2 = mdiActiveDocument.Database;
          IdMapping idMapping = new IdMapping();
          database2.WblockCloneObjects(objectIdCollection, database2.BlockTableId, idMapping, (DuplicateRecordCloning) 1, false);
          documentLock.Dispose();
          ((DisposableWrapper) database2).Dispose();
          flag = true;
        }
      }
    }
    catch (Exception ex)
    {
    }
    return flag;
  }

  public static void InsertBlockAlongPolyline(
    Document ActiveDocument,
    string BlockName,
    double _scaleParam,
    Point3d pt,
    Polyline pLine)
  {
    DocumentLock documentLock = ActiveDocument.LockDocument();
    Database database = ActiveDocument.Database;
    using (Transaction transaction = database.TransactionManager.StartTransaction())
    {
      string str = BlockName;
      ObjectId blockTableId = database.BlockTableId;
      BlockTable blockTable = ((ObjectId) ref blockTableId).GetObject((OpenMode) 0) as BlockTable;
      blockTableId = ((SymbolTable) blockTable)[str];
      BlockTableRecord blockTableRecord1 = ((ObjectId) ref blockTableId).GetObject((OpenMode) 0) as BlockTableRecord;
      blockTableId = ((SymbolTable) blockTable)[BlockTableRecord.ModelSpace];
      BlockTableRecord blockTableRecord2 = ((ObjectId) ref blockTableId).GetObject((OpenMode) 1) as BlockTableRecord;
      using (BlockReference blockReference = new BlockReference(pt, ((DBObject) blockTableRecord1).ObjectId))
      {
        Extents3d extents3d = ((Drawable) blockReference).Bounds.Value;
        Point3d minPoint = ((Extents3d) ref extents3d).MinPoint;
        Point3d maxPoint = ((Extents3d) ref extents3d).MaxPoint;
        Vector3d firstDerivative = ((Curve) pLine).GetFirstDerivative(pt);
        Vector3d vectorTo = ((Point3d) ref minPoint).GetVectorTo(new Point3d(((Point3d) ref maxPoint).X, ((Point3d) ref minPoint).Y, 0.0));
        double angleTo = ((Vector3d) ref firstDerivative).GetAngleTo(vectorTo);
        Matrix3d matrix3d = Matrix3d.Rotation(angleTo, Vector3d.ZAxis, pt);
        if (((Vector3d) ref firstDerivative).Y < 0.0)
          matrix3d = Matrix3d.Rotation(-angleTo, Vector3d.ZAxis, pt);
        ((Entity) blockReference).TransformBy(matrix3d);
        blockTableRecord2.AppendEntity((Entity) blockReference);
        transaction.AddNewlyCreatedDBObject((DBObject) blockReference, true);
      }
      transaction.Commit();
    }
    documentLock.Dispose();
  }

  public static void GetPointOnPolyLine(Polyline pLine, Point3d pt, out Point3d insertPtOnPLine)
  {
    if (LineUtils.IsPointOnPolyline(pLine, pt))
      insertPtOnPLine = pt;
    else
      insertPtOnPLine = ((Curve) pLine).GetClosestPointTo(pt, false);
  }

  public static Point3d GetPointOnPolyLine(Polyline pLine, Point3d pt)
  {
    return !LineUtils.IsPointOnPolyline(pLine, pt) ? ((Curve) pLine).GetClosestPointTo(pt, false) : pt;
  }

  public static BlockReference InsertBlockByPoint(
    Document ActiveDocument,
    string BlockName,
    Point3d pt,
    double _scaleParam = 1.0)
  {
    BlockReference blockReference1 = (BlockReference) null;
    DocumentLock documentLock = ActiveDocument.LockDocument();
    Database database = ActiveDocument.Database;
    using (Transaction transaction = database.TransactionManager.StartTransaction())
    {
      string str = BlockName;
      ObjectId blockTableId = database.BlockTableId;
      BlockTable blockTable = ((ObjectId) ref blockTableId).GetObject((OpenMode) 0) as BlockTable;
      ObjectId objectId = ((SymbolTable) blockTable)[str];
      BlockTableRecord blockTableRecord1 = ((ObjectId) ref objectId).GetObject((OpenMode) 0) as BlockTableRecord;
      objectId = ((SymbolTable) blockTable)[BlockTableRecord.ModelSpace];
      BlockTableRecord blockTableRecord2 = ((ObjectId) ref objectId).GetObject((OpenMode) 1) as BlockTableRecord;
      BlockReference blockReference2 = new BlockReference(pt, ((DBObject) blockTableRecord1).ObjectId);
      blockTableRecord2.AppendEntity((Entity) blockReference2);
      transaction.AddNewlyCreatedDBObject((DBObject) blockReference2, true);
      blockReference1 = blockReference2;
      transaction.Commit();
    }
    documentLock.Dispose();
    return blockReference1;
  }

  public static bool IsBlockInAvailableInCurrentDoc(string fileFullName, string blockName)
  {
    bool flag = false;
    using (Database database = new Database(false, true))
    {
      try
      {
        database.ReadDwgFile(fileFullName, FileShare.ReadWrite, true, "");
      }
      catch (Exception ex)
      {
        int num = (int) MessageBox.Show(ex.Message);
      }
      ObjectIdCollection objectIdCollection = new ObjectIdCollection();
      using (Transaction transaction = database.TransactionManager.StartTransaction())
      {
        if (((SymbolTable) transaction.GetObject(database.BlockTableId, (OpenMode) 0)).Has(blockName))
          flag = true;
        transaction.Commit();
      }
    }
    return flag;
  }

  public static bool IsBlockInAvailableInCurrentDoc(Database db, string blockName)
  {
    bool flag = false;
    using (Database database = db)
    {
      ObjectIdCollection objectIdCollection = new ObjectIdCollection();
      using (Transaction transaction = database.TransactionManager.StartTransaction())
      {
        if (((SymbolTable) transaction.GetObject(database.BlockTableId, (OpenMode) 0)).Has(blockName))
          flag = true;
        transaction.Commit();
      }
    }
    return flag;
  }

  public static void UpdateDynamicProp(ref BlockReference br)
  {
    try
    {
      if (!DisposableWrapper.op_Inequality((DisposableWrapper) br, (DisposableWrapper) null) || !br.IsDynamicBlock)
        return;
      foreach (DynamicBlockReferenceProperty referenceProperty in br.DynamicBlockReferencePropertyCollection)
      {
        string propertyName = referenceProperty.PropertyName;
        referenceProperty.Value = (object) "";
      }
    }
    catch (Exception ex)
    {
    }
  }

  public static void RotateBlock(
    Document ActiveDocument,
    BlockReference br,
    Point3d centreOfRotationPt3d,
    double rotateAngleRad)
  {
    DocumentLock documentLock = ActiveDocument.LockDocument();
    using (Transaction transaction = ActiveDocument.Database.TransactionManager.StartTransaction())
    {
      using (BlockReference blockReference = transaction.GetObject(((DBObject) br).ObjectId, (OpenMode) 1) as BlockReference)
      {
        Matrix3d matrix3d = Matrix3d.Rotation(rotateAngleRad, Vector3d.ZAxis, centreOfRotationPt3d);
        ((Entity) blockReference).TransformBy(matrix3d);
      }
      transaction.Commit();
    }
    documentLock.Dispose();
  }

  public static double GetAngleInBlockAndPolyLine(
    BlockReference blockRef,
    Polyline pLine,
    Point3d pt)
  {
    double rotation = blockRef.Rotation;
    Extents3d extents3d = ((Drawable) blockRef).Bounds.Value;
    Point3d minPoint = ((Extents3d) ref extents3d).MinPoint;
    Point3d maxPoint = ((Extents3d) ref extents3d).MaxPoint;
    Vector3d firstDerivative = ((Curve) pLine).GetFirstDerivative(pt);
    Vector3d vectorTo = ((Point3d) ref minPoint).GetVectorTo(new Point3d(((Point3d) ref maxPoint).X, ((Point3d) ref minPoint).Y, 0.0));
    double blockAndPolyLine = ((Vector3d) ref firstDerivative).GetAngleTo(vectorTo);
    Matrix3d matrix3d = Matrix3d.Rotation(blockAndPolyLine, Vector3d.ZAxis, pt);
    if (((Vector3d) ref firstDerivative).Y < 0.0)
    {
      blockAndPolyLine = -blockAndPolyLine;
      matrix3d = Matrix3d.Rotation(blockAndPolyLine, Vector3d.ZAxis, pt);
    }
    return blockAndPolyLine;
  }

  public static void FlipTheBlock(
    Document ActiveDocument,
    BlockReference blockRef,
    Point3d centreOfRotationPt3d)
  {
    if (!GetAcadUserInputs.GetYesNo())
      return;
    double pi = Math.PI;
    BlockRefUtils.RotateBlock(ActiveDocument, blockRef, centreOfRotationPt3d, pi);
  }

  public static void FlipBlockExactOppsite(
    Document ActiveDocument,
    BlockReference br,
    Point3d centreOfRotationPt3d,
    Vector3d vect)
  {
    if (!GetAcadUserInputs.GetYesNo())
      return;
    double pi = Math.PI;
    DocumentLock documentLock = ActiveDocument.LockDocument();
    using (Transaction transaction = ActiveDocument.Database.TransactionManager.StartTransaction())
    {
      using (BlockReference blockReference = transaction.GetObject(((DBObject) br).ObjectId, (OpenMode) 1) as BlockReference)
      {
        Matrix3d matrix3d = Matrix3d.Rotation(pi, vect, centreOfRotationPt3d);
        ((Entity) blockReference).TransformBy(matrix3d);
      }
      transaction.Commit();
    }
    documentLock.Dispose();
  }
}
