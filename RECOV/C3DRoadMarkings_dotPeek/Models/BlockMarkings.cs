// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.BlockMarkings
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class BlockMarkings
{
  public BlockMarkings()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Block;
    this.MarkingTypes = new List<MarkingType>();
    this.DictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.GenerateTypesForBM();
    this.SetDictMarkingTypeAndAbb();
  }

  public Dictionary<string, List<string>> DictMarkingTypeAndAbb { get; private set; }

  public List<MarkingType> MarkingTypes { get; private set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  private void GenerateTypesForBM()
  {
    MarkingType markingType1 = new MarkingType("Rectangular", EnumMarkingTypes.Rectangular);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType1, "BM-01")
    {
      GetType = "BM01",
      Spacing = 1000.0
    };
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType1, "BM-02")
    {
      GetType = "BM02",
      Spacing = 1000.0
    };
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType1, "BM-03")
    {
      GetType = "BM03",
      Spacing = 1000.0
    };
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    markingType1.Abbrevations.Add(abbrevation3);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Triangular", EnumMarkingTypes.Triangular);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType2, "BM-04")
    {
      GetType = "BM04",
      Spacing = 2850.0
    };
    markingType2.Abbrevations.Add(abbrevation4);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("Chequer Block", EnumMarkingTypes.ChequerBlock);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType3, "BM-05")
    {
      GetType = "BM05",
      Spacing = 1000.0
    };
    markingType3.Abbrevations.Add(abbrevation5);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Box Marking", EnumMarkingTypes.Box);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType4, "BM-06")
    {
      GetType = "BM06"
    };
    markingType4.Abbrevations.Add(abbrevation6);
    this.MarkingTypes.Add(markingType4);
    MarkingType markingType5 = new MarkingType("Giveway Symbol", EnumMarkingTypes.GivewaySymbol);
    markingType5.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType5, "BM-07")
    {
      GetType = "BM07"
    };
    markingType5.Abbrevations.Add(abbrevation7);
    this.MarkingTypes.Add(markingType5);
    MarkingType markingType6 = new MarkingType("Cycle Symbol", EnumMarkingTypes.CycleSymbol);
    markingType6.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Block, markingType6, "BM-08")
    {
      GetType = "BM08"
    };
    markingType6.Abbrevations.Add(abbrevation8);
    this.MarkingTypes.Add(markingType6);
  }

  private void SetDictMarkingTypeAndAbb()
  {
    foreach (MarkingType markingType in this.MarkingTypes)
    {
      string markingtypeName = markingType.MarkingtypeName;
      List<string> stringList = new List<string>();
      if (markingType.Abbrevations != null)
      {
        foreach (Abbrevation abbrevation in markingType.Abbrevations)
          stringList.Add(abbrevation.AbbrevationName);
      }
      this.DictMarkingTypeAndAbb.Add(markingtypeName, stringList);
    }
  }
}
