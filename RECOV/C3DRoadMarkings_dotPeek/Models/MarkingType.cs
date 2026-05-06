// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.MarkingType
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class MarkingType
{
  public MarkingType(string markingtypeName, EnumMarkingTypes types)
  {
    this.MarkingtypeName = markingtypeName;
    this.MarkingTypes = types;
  }

  public string MarkingtypeName { get; set; }

  public List<Abbrevation> Abbrevations { get; set; }

  public EnumMarkingTypes MarkingTypes { get; private set; }
}
