// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.Abbrevation
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using System;
using System.IO;
using System.Reflection;

#nullable disable
namespace C3DRoadMarkings.Models;

public class Abbrevation
{
  private double unitMultiFactor = 1.0;
  private double spacingInMM;
  private double width;
  private double angleInRad;

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  public MarkingType ParentMarkingType { get; private set; }

  public Abbrevation(
    EnumRoadMarkingCategroy roadMarkingCategroy,
    MarkingType markingType,
    string abbrevationName,
    bool isblock = true)
  {
    this.RoadMarkingCategroy = roadMarkingCategroy;
    this.ParentMarkingType = markingType;
    string path1 = Path.Combine(Directory.GetParent(Assembly.GetExecutingAssembly().Location).FullName, Constants.RMBlockFolderName);
    this.AbbrevationName = abbrevationName;
    this.FileName = this.AbbrevationName + ".dwg";
    this.FileFullName = Path.Combine(path1, this.FileName);
    this.IsBlockAvailable = isblock;
    UnitsValue insunits = Application.DocumentManager.MdiActiveDocument.Database.Insunits;
    if (insunits == 4 || insunits != 6)
      return;
    this.unitMultiFactor = Convert.ToDouble(0.001);
  }

  public string AbbrevationName { get; private set; }

  public string GetType { get; set; }

  public string FileName { get; private set; }

  public string FileFullName { get; private set; }

  public double Spacing
  {
    get => this.spacingInMM * this.unitMultiFactor;
    set => this.spacingInMM = value;
  }

  public double AngleInDegree { get; set; }

  public double Width
  {
    get => this.width * this.unitMultiFactor;
    set => this.width = value;
  }

  public bool IsBlockAvailable { get; private set; }

  public double AngleInRad => Math.PI * this.AngleInDegree / 180.0;
}
