// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Commands.AddBMRequest
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using C3DRoadMarkings.Models;
using C3DRoadMarkings.Utils;
using System;
using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Commands;

public class AddBMRequest
{
  private List<Polyline> pLines;
  private Document acDoc;
  private string blockName;

  public Abbrevation Abb { get; private set; }

  public AddBMRequest(Abbrevation abb)
  {
    this.Abb = abb;
    this.blockName = this.Abb.GetType;
  }

  public void AddBMToDoc()
  {
    try
    {
      this.acDoc = Application.DocumentManager.MdiActiveDocument;
      this.pLines = GetAcadUserInputs.GetPolyline();
      if (this.pLines == null)
        return;
      if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Rectangular)
      {
        if (this.Abb.AbbrevationName.Equals("BM-01"))
          this.AddBMForBM01NEW();
        if (this.Abb.AbbrevationName.Equals("BM-02"))
          this.AddBMForBM02();
        if (!this.Abb.AbbrevationName.Equals("BM-03"))
          return;
        this.AddBMForBM03();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Triangular)
      {
        if (!this.Abb.AbbrevationName.Equals("BM-04"))
          return;
        this.AddBMForBM04();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.ChequerBlock)
      {
        if (!this.Abb.AbbrevationName.Equals("BM-05"))
          return;
        this.AddBMForBM04();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Box)
      {
        if (!this.Abb.AbbrevationName.Equals("BM-06"))
          return;
        this.AddBMForBM04();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.GivewaySymbol)
      {
        if (!this.Abb.AbbrevationName.Equals("BM-07"))
          return;
        this.AddBMForBM04();
      }
      else
      {
        if (this.Abb.ParentMarkingType.MarkingTypes != EnumMarkingTypes.CycleSymbol || !this.Abb.AbbrevationName.Equals("BM-08"))
          return;
        this.AddBMForBM04();
      }
    }
    catch (Exception ex)
    {
    }
  }

  private void AddBMForBM01()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, pt, pLine);
  }

  private void AddBMForBM01NEW()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    if (DisposableWrapper.op_Equality((DisposableWrapper) pLine, (DisposableWrapper) null))
      return;
    Point3d pointOnPolyLine = BlockRefUtils.GetPointOnPolyLine(pLine, pt);
    BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, pointOnPolyLine);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
    {
      double rotateAngleRad = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine) + Math.PI;
      BlockRefUtils.RotateBlock(this.acDoc, blockReference, pointOnPolyLine, rotateAngleRad);
      if (!((DisposableWrapper) blockReference).IsDisposed)
        ((DisposableWrapper) blockReference).Dispose();
    }
  }

  private void AddBMForBM02()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    Point3d pointOnPolyLine = BlockRefUtils.GetPointOnPolyLine(pLine, pt);
    BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, pointOnPolyLine);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
    {
      double blockAndPolyLine = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine);
      BlockRefUtils.RotateBlock(this.acDoc, blockReference, pointOnPolyLine, blockAndPolyLine);
      if (!((DisposableWrapper) blockReference).IsDisposed)
        ((DisposableWrapper) blockReference).Dispose();
    }
  }

  private void AddBMForBM03()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    Point3d pointOnPolyLine = BlockRefUtils.GetPointOnPolyLine(pLine, pt);
    BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, pointOnPolyLine);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
    {
      double blockAndPolyLine = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine);
      BlockRefUtils.RotateBlock(this.acDoc, blockReference, pointOnPolyLine, blockAndPolyLine);
      Vector3d vect = ((Point3d) ref pointOnPolyLine).GetVectorTo(pt);
      vect = ((Vector3d) ref vect).DivideBy(((Vector3d) ref vect).Length);
      BlockRefUtils.FlipBlockExactOppsite(this.acDoc, blockReference, pointOnPolyLine, vect);
      if (!((DisposableWrapper) blockReference).IsDisposed)
        ((DisposableWrapper) blockReference).Dispose();
    }
  }

  private void AddBMForBM04()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    Point3d pointOnPolyLine = BlockRefUtils.GetPointOnPolyLine(pLine, pt);
    BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, pointOnPolyLine);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
    {
      double blockAndPolyLine = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine);
      BlockRefUtils.RotateBlock(this.acDoc, blockReference, pointOnPolyLine, blockAndPolyLine);
      Vector3d vect = ((Point3d) ref pointOnPolyLine).GetVectorTo(pt);
      vect = ((Vector3d) ref vect).DivideBy(((Vector3d) ref vect).Length);
      BlockRefUtils.FlipBlockExactOppsite(this.acDoc, blockReference, pointOnPolyLine, vect);
      if (!((DisposableWrapper) blockReference).IsDisposed)
        ((DisposableWrapper) blockReference).Dispose();
    }
  }
}
