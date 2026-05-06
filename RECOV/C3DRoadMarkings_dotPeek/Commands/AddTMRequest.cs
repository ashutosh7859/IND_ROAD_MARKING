// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Commands.AddTMRequest
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using C3DRoadMarkings.Models;
using C3DRoadMarkings.Utils;
using System;
using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Commands;

public class AddTMRequest
{
  private List<Polyline> pLines;
  private Document acDoc;
  private string blockName;

  public Abbrevation Abb { get; private set; }

  public AddTMRequest(Abbrevation abb)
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
      if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Continuous)
      {
        if (this.Abb.AbbrevationName.Equals("TM-01"))
        {
          this.AddTMForTM01();
        }
        else
        {
          if (!this.Abb.AbbrevationName.Equals("TM-02"))
            return;
          this.AddTMForTM02();
        }
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.ContinuousTwoLines)
      {
        if (!this.Abb.AbbrevationName.Equals("TM-03"))
          return;
        this.AddTMForTM03();
      }
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.BarMarking)
        this.AddTMForBarMarkingTM08();
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.BrokenTwoLines)
      {
        this.AddTMForTM07();
      }
      else
      {
        if (this.Abb.ParentMarkingType.MarkingTypes != EnumMarkingTypes.Broken)
          return;
        if (this.Abb.AbbrevationName.Equals("TM-04"))
          this.AddTMForTM04();
        else if (this.Abb.AbbrevationName.Equals("TM-05"))
          this.AddTMForTM05();
        else if (this.Abb.AbbrevationName.Equals("TM-06"))
          this.AddTMForTM06();
      }
    }
    catch (Exception ex)
    {
    }
  }

  private void AddTMForTM01()
  {
    double spacing = this.Abb.Spacing;
    foreach (Polyline pLine in this.pLines)
    {
      double valInMm = UnitConversion.GetValInMM(this.acDoc, 200.0);
      spacing += valInMm / 2.0;
      LineUtils.SetPLineGlobalWidth(this.acDoc, LineUtils.OffsetPolylines(this.acDoc, pLine, spacing), valInMm);
      LineUtils.SetPLineGlobalWidth(this.acDoc, LineUtils.OffsetPolylines(this.acDoc, pLine, -spacing), valInMm);
    }
  }

  private void AddTMForTM02()
  {
    double offset = this.Abb.Spacing / 2.0;
    foreach (Polyline pLine in this.pLines)
    {
      double valInMm = UnitConversion.GetValInMM(this.acDoc, 300.0);
      offset += valInMm / 2.0;
      LineUtils.SetPLineGlobalWidth(this.acDoc, LineUtils.OffsetPolylines(this.acDoc, pLine, offset), valInMm);
      LineUtils.SetPLineGlobalWidth(this.acDoc, LineUtils.OffsetPolylines(this.acDoc, pLine, -offset), valInMm);
    }
  }

  private void AddTMForTM03()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddTMForTM04()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddTMForTM05()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddTMForTM06()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddTMForTM07()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt))
      return;
    Polyline pLine = this.pLines[0];
    BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine, pt), pLine);
  }

  private void AddTMForBarMarkingTM08()
  {
    Point3d pt;
    if (!BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) || !GetAcadUserInputs.GetPointFromUser(out pt, "\n Select point on line to place block:"))
      return;
    Polyline pLine1 = this.pLines[0];
    if (BlockRefUtils.InsertBlockInActiveDoc(this.blockName, this.Abb.FileFullName) && GetAcadUserInputs.GetPointFromUser(out pt))
    {
      Polyline pLine2 = this.pLines[0];
      BlockRefUtils.InsertBlockAlongPolyline(this.acDoc, this.blockName, 1.0, BlockRefUtils.GetPointOnPolyLine(pLine2, pt), pLine2);
    }
  }
}
