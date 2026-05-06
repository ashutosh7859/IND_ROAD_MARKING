// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Commands.AddAMRequest
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.GraphicsInterface;
using Autodesk.AutoCAD.Runtime;
using C3DRoadMarkings.Models;
using C3DRoadMarkings.Utils;
using System;
using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Commands;

public class AddAMRequest
{
  private List<Polyline> pLines;
  private Document acDoc;
  private string blockName;

  public Abbrevation Abb { get; private set; }

  public AddAMRequest(Abbrevation abb)
  {
    this.Abb = abb;
    this.blockName = this.Abb.GetType;
  }

  public void AddLMToDoc()
  {
    try
    {
      this.acDoc = Application.DocumentManager.MdiActiveDocument;
      this.pLines = GetAcadUserInputs.GetPolyline("Select Polyline: ");
      this.AddTMForAMNEW();
    }
    catch (Exception ex)
    {
      string message = ex.Message;
    }
  }

  private void AddTMForAMNEW()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt, "\n Select point at insertion side from polylineside of "))
      return;
    Polyline pLine = this.pLines[0];
    if (DisposableWrapper.op_Equality((DisposableWrapper) pLine, (DisposableWrapper) null))
      return;
    Point3d pointOnPolyLine = BlockRefUtils.GetPointOnPolyLine(pLine, pt);
    double distance = GetAcadUserInputs.GetDistance();
    Vector3d vectorTo1 = ((Point3d) ref pointOnPolyLine).GetVectorTo(pt);
    Vector3d vector3d = ((Vector3d) ref vectorTo1).DivideBy(((Vector3d) ref vectorTo1).Length);
    vector3d = ((Vector3d) ref vector3d).MultiplyBy(distance);
    Matrix3d matrix3d = Matrix3d.Displacement(vector3d);
    Point3d point3d = ((Point3d) ref pointOnPolyLine).TransformBy(matrix3d);
    Vector3d vectorTo2 = ((Point3d) ref pointOnPolyLine).GetVectorTo(pt);
    Vector3d vect = ((Vector3d) ref vectorTo2).DivideBy(((Vector3d) ref vectorTo2).Length);
    BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, point3d);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
    {
      BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine);
      double blockAndPolyLine = this.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine);
      BlockRefUtils.RotateBlock(this.acDoc, blockReference, point3d, -blockAndPolyLine);
      BlockRefUtils.FlipBlockExactOppsite(this.acDoc, blockReference, point3d, vect);
      if (!((DisposableWrapper) blockReference).IsDisposed)
        ((DisposableWrapper) blockReference).Dispose();
    }
  }

  public double GetAngleInBlockAndPolyLine(BlockReference blockRef, Polyline pLine, Point3d pt)
  {
    double rotation = blockRef.Rotation;
    Extents3d extents3d = ((Drawable) blockRef).Bounds.Value;
    Point3d minPoint = ((Extents3d) ref extents3d).MinPoint;
    Point3d maxPoint = ((Extents3d) ref extents3d).MaxPoint;
    Vector3d firstDerivative = ((Curve) pLine).GetFirstDerivative(pt);
    Vector3d vectorTo = ((Point3d) ref minPoint).GetVectorTo(new Point3d(((Point3d) ref minPoint).X, ((Point3d) ref maxPoint).Y, 0.0));
    double blockAndPolyLine = ((Vector3d) ref firstDerivative).GetAngleTo(vectorTo);
    Matrix3d matrix3d = Matrix3d.Rotation(blockAndPolyLine, Vector3d.ZAxis, pt);
    if (((Vector3d) ref firstDerivative).Y < 0.0)
    {
      blockAndPolyLine = -blockAndPolyLine;
      matrix3d = Matrix3d.Rotation(blockAndPolyLine, Vector3d.ZAxis, pt);
    }
    return blockAndPolyLine;
  }

  private void AddTMForAM()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt) || this.pLines == null)
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, pt);
  }
}
