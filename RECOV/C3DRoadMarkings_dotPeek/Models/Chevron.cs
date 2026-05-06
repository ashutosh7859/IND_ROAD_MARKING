// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.Chevron
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System;

#nullable disable
namespace C3DRoadMarkings.Models;

public class Chevron(
  EnumRoadMarkingCategroy roadMarkingCategroy,
  MarkingType markingType,
  string abbrevationName) : Abbrevation(roadMarkingCategroy, markingType, abbrevationName)
{
  private double unitMultiFactor = 1.0;
  private double width;
  private double angleInRad;
  private double spacing;

  public new double AngleInDegree { get; set; }

  public new double Width
  {
    get => this.width * this.unitMultiFactor;
    set => this.width = value;
  }

  public new double Spacing
  {
    get => this.spacing * this.unitMultiFactor;
    set => this.spacing = value;
  }

  public double GetAngleInRad() => Math.PI / 180.0 * this.AngleInDegree;

  public double GetWidthInMeter() => Math.PI / 180.0 * this.AngleInDegree;

  public double GetSpacingInMeter() => Math.PI / 180.0 * this.AngleInDegree;
}
