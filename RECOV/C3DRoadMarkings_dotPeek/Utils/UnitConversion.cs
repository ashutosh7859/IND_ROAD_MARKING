// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Utils.UnitConversion
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using System;

#nullable disable
namespace C3DRoadMarkings.Utils;

public class UnitConversion
{
  public static double GetValInMM(Document acDoc, double Val)
  {
    double num = 1.0;
    UnitsValue insunits = acDoc.Database.Insunits;
    if (insunits != 4 && insunits == 6)
      num = Convert.ToDouble(0.001);
    return Val * num;
  }
}
