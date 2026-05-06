// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.LongitudinalMarkings
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class LongitudinalMarkings
{
  public LongitudinalMarkings()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Longitudinal;
    this.MarkingTypes = new List<MarkingType>();
    this.DictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.GenerateTypesForLM();
    this.SetDictMarkingTypeAndAbb();
  }

  public Dictionary<string, List<string>> DictMarkingTypeAndAbb { get; private set; }

  public List<MarkingType> MarkingTypes { get; private set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  private void GenerateTypesForLM()
  {
    MarkingType markingType1 = new MarkingType("Broken", EnumMarkingTypes.Broken);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-01")
    {
      GetType = "LM01",
      Spacing = 9000.0
    };
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-02")
    {
      GetType = "LM02",
      Spacing = 9000.0
    };
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-03")
    {
      GetType = "LM03",
      Spacing = 9000.0
    };
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-04")
    {
      GetType = "LM04",
      Spacing = 9000.0
    };
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-05")
    {
      GetType = "LM05",
      Spacing = 9000.0
    };
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-06")
    {
      GetType = "LM06",
      Spacing = 9000.0
    };
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-07")
    {
      GetType = "LM07",
      Spacing = 4500.0
    };
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-08")
    {
      GetType = "LM07",
      Spacing = 4500.0
    };
    Abbrevation abbrevation9 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-09")
    {
      GetType = "LM09",
      Spacing = 4500.0
    };
    Abbrevation abbrevation10 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-10")
    {
      GetType = "LM10",
      Spacing = 4500.0
    };
    Abbrevation abbrevation11 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-11")
    {
      GetType = "LM11",
      Spacing = 6000.0
    };
    Abbrevation abbrevation12 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-12")
    {
      GetType = "LM12",
      Spacing = 6000.0
    };
    Abbrevation abbrevation13 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-13")
    {
      GetType = "LM13",
      Spacing = 6000.0
    };
    Abbrevation abbrevation14 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-14")
    {
      GetType = "LM14",
      Spacing = 3000.0
    };
    Abbrevation abbrevation15 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-15")
    {
      GetType = "LM15",
      Spacing = 3000.0
    };
    Abbrevation abbrevation16 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-16")
    {
      GetType = "LM16",
      Spacing = 3000.0
    };
    Abbrevation abbrevation17 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-17")
    {
      GetType = "LM17",
      Spacing = 900.0
    };
    Abbrevation abbrevation18 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-18")
    {
      GetType = "LM18",
      Spacing = 900.0
    };
    Abbrevation abbrevation19 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-19")
    {
      GetType = "LM19",
      Spacing = 1000.0
    };
    Abbrevation abbrevation20 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-20")
    {
      GetType = "LM20",
      Spacing = 1000.0
    };
    Abbrevation abbrevation21 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-21")
    {
      GetType = "LM21",
      Spacing = 2000.0
    };
    Abbrevation abbrevation22 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-22")
    {
      GetType = "LM22",
      Spacing = 2000.0
    };
    Abbrevation abbrevation23 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType1, "LM-31")
    {
      GetType = "LM31",
      Spacing = 18000.0
    };
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    markingType1.Abbrevations.Add(abbrevation3);
    markingType1.Abbrevations.Add(abbrevation4);
    markingType1.Abbrevations.Add(abbrevation5);
    markingType1.Abbrevations.Add(abbrevation6);
    markingType1.Abbrevations.Add(abbrevation7);
    markingType1.Abbrevations.Add(abbrevation8);
    markingType1.Abbrevations.Add(abbrevation9);
    markingType1.Abbrevations.Add(abbrevation10);
    markingType1.Abbrevations.Add(abbrevation11);
    markingType1.Abbrevations.Add(abbrevation12);
    markingType1.Abbrevations.Add(abbrevation13);
    markingType1.Abbrevations.Add(abbrevation14);
    markingType1.Abbrevations.Add(abbrevation15);
    markingType1.Abbrevations.Add(abbrevation16);
    markingType1.Abbrevations.Add(abbrevation17);
    markingType1.Abbrevations.Add(abbrevation18);
    markingType1.Abbrevations.Add(abbrevation19);
    markingType1.Abbrevations.Add(abbrevation20);
    markingType1.Abbrevations.Add(abbrevation21);
    markingType1.Abbrevations.Add(abbrevation22);
    markingType1.Abbrevations.Add(abbrevation23);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Continuous", EnumMarkingTypes.Continuous);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation24 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType2, "LM-23")
    {
      GetType = "LM23"
    };
    Abbrevation abbrevation25 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType2, "LM-24")
    {
      GetType = "LM24"
    };
    Abbrevation abbrevation26 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType2, "LM-25")
    {
      GetType = "LM25"
    };
    markingType2.Abbrevations.Add(abbrevation24);
    markingType2.Abbrevations.Add(abbrevation25);
    markingType2.Abbrevations.Add(abbrevation26);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("Continuous And Broken", EnumMarkingTypes.ContinuousAndBroken);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation27 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType3, "LM-28")
    {
      GetType = "LM28",
      Spacing = 22000.0
    };
    Abbrevation abbrevation28 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType3, "LM-29")
    {
      GetType = "LM29",
      Spacing = 22000.0
    };
    markingType3.Abbrevations.Add(abbrevation27);
    markingType3.Abbrevations.Add(abbrevation28);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Continuous (Two Lines)", EnumMarkingTypes.ContinuousTwoLines);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation29 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType4, "LM-26")
    {
      GetType = "LM26",
      Spacing = 24500.0
    };
    Abbrevation abbrevation30 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType4, "LM-27")
    {
      GetType = "LM27",
      Spacing = 24500.0
    };
    Abbrevation abbrevation31 = new Abbrevation(EnumRoadMarkingCategroy.Longitudinal, markingType4, "LM-30")
    {
      GetType = "LM30",
      Spacing = 23000.0
    };
    markingType4.Abbrevations.Add(abbrevation29);
    markingType4.Abbrevations.Add(abbrevation30);
    markingType4.Abbrevations.Add(abbrevation31);
    this.MarkingTypes.Add(markingType4);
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
