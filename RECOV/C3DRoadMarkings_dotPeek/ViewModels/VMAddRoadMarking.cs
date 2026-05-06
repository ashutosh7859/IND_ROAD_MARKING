// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.ViewModels.VMAddRoadMarking
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.Models;
using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.ViewModels;

public class VMAddRoadMarking
{
  public LongitudinalMarkings LongitudinalMarkings;

  public List<string> MarkingTypes { get; set; }

  public List<string> Abbrevations { get; set; }

  public Dictionary<string, List<string>> dictMarkingTypeAndAbb { get; set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; set; }

  public VMAddRoadMarking()
  {
    this.LongitudinalMarkings = new LongitudinalMarkings();
    this.dictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.dictMarkingTypeAndAbb = this.LongitudinalMarkings.DictMarkingTypeAndAbb;
    foreach (KeyValuePair<string, List<string>> keyValuePair in this.dictMarkingTypeAndAbb)
      this.MarkingTypes.Add(keyValuePair.Key);
  }
}
