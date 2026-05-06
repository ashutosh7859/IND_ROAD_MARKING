// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.DirectionalMarking
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class DirectionalMarking
{
  public DirectionalMarking()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Directional;
    this.MarkingTypes = new List<MarkingType>();
    this.DictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.GenerateTypesForDM();
    this.SetDictMarkingTypeAndAbb();
  }

  public Dictionary<string, List<string>> DictMarkingTypeAndAbb { get; private set; }

  public List<MarkingType> MarkingTypes { get; private set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  private void GenerateTypesForDM()
  {
    MarkingType markingType1 = new MarkingType("Direction Information STOP", EnumMarkingTypes.DirInfoStop);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType1, "DM-01")
    {
      GetType = "DM01"
    };
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType1, "DM-02")
    {
      GetType = "DM02"
    };
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Direction Information Slow", EnumMarkingTypes.DirInfoSlow);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType2, "DM-03")
    {
      GetType = "DM03"
    };
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType2, "DM-04")
    {
      GetType = "DM04"
    };
    markingType2.Abbrevations.Add(abbrevation3);
    markingType2.Abbrevations.Add(abbrevation4);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("Work Message Speed Limit", EnumMarkingTypes.WorkMessageSL);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType3, "DM-05")
    {
      GetType = "DM05"
    };
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType3, "DM-06")
    {
      GetType = "DM06"
    };
    markingType3.Abbrevations.Add(abbrevation5);
    markingType3.Abbrevations.Add(abbrevation6);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Directional Information Keep Clear", EnumMarkingTypes.DirInfoKeepClear);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType4, "DM-07")
    {
      GetType = "DM07"
    };
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType4, "DM-08")
    {
      GetType = "DM08"
    };
    markingType4.Abbrevations.Add(abbrevation7);
    markingType4.Abbrevations.Add(abbrevation8);
    this.MarkingTypes.Add(markingType4);
    MarkingType markingType5 = new MarkingType("Directional Information School Keep Clear", EnumMarkingTypes.DirInfoSKC);
    markingType5.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation9 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType5, "DM-09")
    {
      GetType = "DM09"
    };
    markingType5.Abbrevations.Add(abbrevation9);
    this.MarkingTypes.Add(markingType5);
    MarkingType markingType6 = new MarkingType("Directional Information No Parking", EnumMarkingTypes.DirInfoNoParking);
    markingType6.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation10 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType6, "DM-10")
    {
      GetType = "DM10"
    };
    markingType6.Abbrevations.Add(abbrevation10);
    this.MarkingTypes.Add(markingType6);
    MarkingType markingType7 = new MarkingType("Directional Information No Entry", EnumMarkingTypes.DirInfoNoEntry);
    markingType7.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation11 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType7, "DM-11")
    {
      GetType = "DM11"
    };
    Abbrevation abbrevation12 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType7, "DM-12")
    {
      GetType = "DM12"
    };
    Abbrevation abbrevation13 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType7, "DM-13")
    {
      GetType = "DM13"
    };
    Abbrevation abbrevation14 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType7, "DM-14")
    {
      GetType = "DM14"
    };
    markingType7.Abbrevations.Add(abbrevation11);
    markingType7.Abbrevations.Add(abbrevation12);
    markingType7.Abbrevations.Add(abbrevation13);
    markingType7.Abbrevations.Add(abbrevation14);
    this.MarkingTypes.Add(markingType7);
    MarkingType markingType8 = new MarkingType("Directional Information Turn Left", EnumMarkingTypes.DirInfoTurnLeft);
    markingType8.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation15 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType8, "DM-15")
    {
      GetType = "DM15"
    };
    Abbrevation abbrevation16 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType8, "DM-16")
    {
      GetType = "DM16"
    };
    markingType8.Abbrevations.Add(abbrevation15);
    markingType8.Abbrevations.Add(abbrevation16);
    this.MarkingTypes.Add(markingType8);
    MarkingType markingType9 = new MarkingType("Directional Information Turn Right", EnumMarkingTypes.DirInfoTurnRight);
    markingType9.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation17 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType9, "DM-17")
    {
      GetType = "DM17"
    };
    Abbrevation abbrevation18 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType9, "DM-18")
    {
      GetType = "DM18"
    };
    Abbrevation abbrevation19 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType9, "DM-19")
    {
      GetType = "DM19"
    };
    Abbrevation abbrevation20 = new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType9, "DM-20")
    {
      GetType = "DM20"
    };
    markingType9.Abbrevations.Add(abbrevation17);
    markingType9.Abbrevations.Add(abbrevation18);
    markingType9.Abbrevations.Add(abbrevation19);
    markingType9.Abbrevations.Add(abbrevation20);
    this.MarkingTypes.Add(markingType9);
    MarkingType markingType10 = new MarkingType("Directional Information Keep Lane", EnumMarkingTypes.DirInfoKeepLane);
    markingType10.Abbrevations = new List<Abbrevation>();
    new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType10, "DM-21").GetType = "DM21";
    new Abbrevation(EnumRoadMarkingCategroy.Directional, markingType10, "DM-22").GetType = "DM22";
    markingType10.Abbrevations.Add(abbrevation19);
    markingType10.Abbrevations.Add(abbrevation20);
    this.MarkingTypes.Add(markingType10);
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
