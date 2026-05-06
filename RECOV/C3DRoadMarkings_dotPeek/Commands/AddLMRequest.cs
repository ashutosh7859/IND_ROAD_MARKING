// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Commands.AddLMRequest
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

public class AddLMRequest
{
  private List<Polyline> pLines;
  private Document acDoc;
  private string blockName;

  public Abbrevation Abb { get; private set; }

  public AddLMRequest(Abbrevation abb)
  {
    this.Abb = abb;
    this.blockName = this.Abb.GetType;
  }

  public void AddLMToDoc()
  {
    try
    {
      this.acDoc = Application.DocumentManager.MdiActiveDocument;
      Database database = this.acDoc.Database;
      if (!BlockRefUtils.InsertBlockInActiveDoc(this.Abb.GetType, this.Abb.FileFullName))
        return;
      if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Broken)
        this.AddLMForBroken();
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Continuous)
        this.AddLMForContinuous();
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.ContinuousAndBroken)
        this.AddLMForContinuousAndBroken();
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.ContinuousTwoLines)
        this.AddLMForBroken();
    }
    catch (Exception ex)
    {
    }
  }

  private void AddLMForBroken()
  {
    this.pLines = GetAcadUserInputs.GetPolyline();
    if (this.pLines == null)
      return;
    double spacing = this.Abb.Spacing;
    foreach (Polyline pLine in this.pLines)
    {
      List<Point3d> point3dList = new List<Point3d>();
      double num1 = pLine.Length / spacing;
      int int32 = Convert.ToInt32(Math.Floor(pLine.Length / spacing));
      for (int index = 0; index < int32; ++index)
      {
        double num2 = spacing * (double) index;
        Point3d pointAtDist = ((Curve) pLine).GetPointAtDist(num2);
        point3dList.Add(pointAtDist);
      }
      if (point3dList.Count > 0)
      {
        int num3 = 0;
        foreach (Point3d point3d in point3dList)
        {
          ++num3;
          using (BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, BlockRefUtils.GetPointOnPolyLine(pLine, point3d)))
          {
            if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
            {
              double blockAndPolyLine = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, point3d);
              BlockRefUtils.RotateBlock(this.acDoc, blockReference, point3d, blockAndPolyLine);
            }
          }
        }
      }
    }
  }

  private void AddLMForContinuous()
  {
    this.pLines = GetAcadUserInputs.GetPolyline();
    if (this.pLines == null)
      return;
    switch (this.Abb.AbbrevationName)
    {
      case "LM-23":
        this.AddLMForContinuousLM23();
        break;
      case "LM-24":
        this.AddLMForContinuousLM24();
        break;
      case "LM-25":
        this.AddLMForContinuousLM25();
        break;
    }
  }

  private void AddLMForContinuousLM23()
  {
    foreach (Polyline pLine in this.pLines)
      LineUtils.SetPLineGlobalWidth(this.acDoc, pLine, UnitConversion.GetValInMM(this.acDoc, 100.0));
  }

  private void AddLMForContinuousLM24()
  {
    foreach (Polyline pLine in this.pLines)
      LineUtils.SetPLineGlobalWidth(this.acDoc, pLine, UnitConversion.GetValInMM(this.acDoc, 150.0));
  }

  private void AddLMForContinuousLM25()
  {
    double spacing = this.Abb.Spacing;
    foreach (Polyline pLine in this.pLines)
    {
      double valInMm = UnitConversion.GetValInMM(this.acDoc, 300.0);
      spacing += valInMm / 2.0;
      LineUtils.SetPLineGlobalWidth(this.acDoc, LineUtils.OffsetPolylines(this.acDoc, pLine, spacing), valInMm);
      LineUtils.SetPLineGlobalWidth(this.acDoc, LineUtils.OffsetPolylines(this.acDoc, pLine, -spacing), valInMm);
    }
  }

  private void AddLMForContinuousAndBroken()
  {
    this.pLines = GetAcadUserInputs.GetPolyline();
    if (this.pLines == null)
      return;
    double spacing = this.Abb.Spacing;
    foreach (Polyline pLine in this.pLines)
    {
      List<Point3d> point3dList = new List<Point3d>();
      double num1 = pLine.Length / spacing;
      int int32 = Convert.ToInt32(Math.Floor(pLine.Length / spacing));
      for (int index = 0; index < int32; ++index)
      {
        double num2 = spacing * (double) index;
        Point3d pointAtDist = ((Curve) pLine).GetPointAtDist(num2);
        point3dList.Add(pointAtDist);
      }
      if (point3dList.Count > 0)
      {
        int num3 = 0;
        foreach (Point3d point3d in point3dList)
        {
          ++num3;
          using (BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, BlockRefUtils.GetPointOnPolyLine(pLine, point3d)))
          {
            if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
            {
              double blockAndPolyLine = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, point3d);
              BlockRefUtils.RotateBlock(this.acDoc, blockReference, point3d, blockAndPolyLine);
            }
          }
        }
      }
    }
  }

  private void AddLMForContinuousTwoLines()
  {
    this.pLines = GetAcadUserInputs.GetPolyline();
    if (this.pLines == null)
      return;
    double spacing = this.Abb.Spacing;
    foreach (Polyline pLine in this.pLines)
    {
      List<Point3d> point3dList = new List<Point3d>();
      double num1 = pLine.Length / spacing;
      int int32 = Convert.ToInt32(Math.Floor(pLine.Length / spacing));
      for (int index = 0; index < int32; ++index)
      {
        double num2 = spacing * (double) index;
        Point3d pointAtDist = ((Curve) pLine).GetPointAtDist(num2);
        point3dList.Add(pointAtDist);
      }
      if (point3dList.Count > 0)
      {
        int num3 = 0;
        foreach (Point3d point3d in point3dList)
        {
          ++num3;
          using (BlockReference blockReference = BlockRefUtils.InsertBlockByPoint(this.acDoc, this.blockName, BlockRefUtils.GetPointOnPolyLine(pLine, point3d)))
          {
            if (DisposableWrapper.op_Inequality((DisposableWrapper) blockReference, (DisposableWrapper) null))
            {
              double blockAndPolyLine = BlockRefUtils.GetAngleInBlockAndPolyLine(blockReference, pLine, point3d);
              BlockRefUtils.RotateBlock(this.acDoc, blockReference, point3d, blockAndPolyLine);
            }
          }
        }
      }
    }
  }

  private double CalculateRoationOfBlockToPLine(Polyline pLine) => 1.1;
}
