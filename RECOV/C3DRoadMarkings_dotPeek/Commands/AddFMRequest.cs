// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Commands.AddFMRequest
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

public class AddFMRequest
{
  private List<Polyline> pLines;
  private Document acDoc;
  private string blockName;

  public Abbrevation Abb { get; private set; }

  public AddFMRequest(Abbrevation abb)
  {
    this.Abb = abb;
    this.blockName = this.Abb.GetType;
  }

  public void AddLMToDoc()
  {
    try
    {
      this.acDoc = Application.DocumentManager.MdiActiveDocument;
      this.pLines = GetAcadUserInputs.GetPolyline();
      if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.ParkingMidBlock)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-01") && !this.Abb.AbbrevationName.Equals("FM-02") && !this.Abb.AbbrevationName.Equals("FM-03") && !this.Abb.AbbrevationName.Equals("FM-07") && !this.Abb.AbbrevationName.Equals("FM-08") && !this.Abb.AbbrevationName.Equals("FM-09"))
          return;
        this.AddFMForFM01();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.ParkingLastBlock)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-04") && !this.Abb.AbbrevationName.Equals("FM-05") && !this.Abb.AbbrevationName.Equals("FM-06") && !this.Abb.AbbrevationName.Equals("FM-10") && !this.Abb.AbbrevationName.Equals("FM-11") && !this.Abb.AbbrevationName.Equals("FM-12"))
          return;
        this.AddFMForFM04();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.WordMessageBusStop)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-14"))
          return;
        this.AddFMForFM14();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.WordMessageBusLane)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-13"))
          return;
        this.AddFMForFM13();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.WordMessageTramAndBusOnly)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-15"))
          return;
        this.AddFMForFM15();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.WordMessageTaxis)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-16") && !this.Abb.AbbrevationName.Equals("FM-17"))
          return;
        this.AddFMForFM16();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.WordMessageDisabled)
      {
        if (!this.Abb.AbbrevationName.Equals("FM-18"))
          return;
        this.AddFMForFM18();
      }
      else
      {
        if (this.Abb.ParentMarkingType.MarkingTypes != EnumMarkingTypes.WordMessageSlowForCycleTrack || !this.Abb.AbbrevationName.Equals("FM-19") && !this.Abb.AbbrevationName.Equals("FM-20"))
          return;
        this.AddFMForFM19();
      }
    }
    catch (Exception ex)
    {
    }
  }

  private void AddFMForFM01()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt) || this.pLines == null)
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddFMForFM04()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddFMForFM14()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddFMForFM19()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddFMForFM13()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt, "\n Select point on line to place block:"))
      return;
    Polyline pLine = this.pLines[0];
    Point3d pointOnPolyLine = BlockRefUtils.GetPointOnPolyLine(pLine, pt);
    BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, pointOnPolyLine);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
    {
      double rotateAngleRad = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, pointOnPolyLine) + Math.PI / 2.0;
      BlockRefUtils.RotateBlock(this.acDoc, blockReference, pointOnPolyLine, rotateAngleRad);
      BlockRefUtils.FlipTheBlock(this.acDoc, blockReference, pointOnPolyLine);
      if (!((DisposableWrapper) blockReference).IsDisposed)
        ((DisposableWrapper) blockReference).Dispose();
    }
  }

  private void AddFMForFM15()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt) || this.pLines == null)
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddFMForFM16()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt) || this.pLines == null)
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddFMForFM18()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt) || this.pLines == null)
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }
}
