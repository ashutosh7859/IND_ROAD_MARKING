// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.TransverseMarking
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class TransverseMarking
{
  public TransverseMarking()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Transverse;
    this.MarkingTypes = new List<MarkingType>();
    this.DictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.GenerateTypesForTM();
    this.SetDictMarkingTypeAndAbb();
  }

  public Dictionary<string, List<string>> DictMarkingTypeAndAbb { get; private set; }

  public List<MarkingType> MarkingTypes { get; private set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  public void GenerateTypesForTM()
  {
    MarkingType markingType1 = new MarkingType("Continuous", EnumMarkingTypes.Continuous);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType1, "TM-01")
    {
      GetType = "TM01"
    };
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType1, "TM-02")
    {
      GetType = "TM02"
    };
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Broken", EnumMarkingTypes.Broken);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType2, "TM-04")
    {
      GetType = "TM-04",
      Spacing = 900.0
    };
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType2, "TM-05")
    {
      GetType = "TM05",
      Spacing = 900.0
    };
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType2, "TM-06")
    {
      GetType = "TM-06",
      Spacing = 900.0
    };
    markingType2.Abbrevations.Add(abbrevation3);
    markingType2.Abbrevations.Add(abbrevation4);
    markingType2.Abbrevations.Add(abbrevation5);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("BarMarking", EnumMarkingTypes.BarMarking);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType3, "TM-08")
    {
      GetType = "TM-08",
      Spacing = 600.0
    };
    markingType3.Abbrevations.Add(abbrevation6);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Broken(Two Lines Separated By 300mm Apart)", EnumMarkingTypes.BrokenTwoLines);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType4, "TM-07")
    {
      GetType = "TM07",
      Spacing = 900.0
    };
    markingType4.Abbrevations.Add(abbrevation7);
    this.MarkingTypes.Add(markingType4);
    MarkingType markingType5 = new MarkingType("Continuous(Two Lines Separated By 300mm Apart)", EnumMarkingTypes.ContinuousTwoLines);
    markingType5.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Transverse, markingType5, "TM-03")
    {
      GetType = "TM03",
      Spacing = 900.0
    };
    markingType5.Abbrevations.Add(abbrevation8);
    this.MarkingTypes.Add(markingType5);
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
