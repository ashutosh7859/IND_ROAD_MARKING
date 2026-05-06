// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.ArrowMarkings
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class ArrowMarkings
{
  public ArrowMarkings()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Arrow;
    this.MarkingTypes = new List<MarkingType>();
    this.DictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.GenerateTypesForAM();
    this.SetDictMarkingTypeAndAbb();
  }

  public Dictionary<string, List<string>> DictMarkingTypeAndAbb { get; private set; }

  public List<MarkingType> MarkingTypes { get; private set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  private void GenerateTypesForAM()
  {
    MarkingType markingType1 = new MarkingType("Straight Arrow", EnumMarkingTypes.StraightArrow);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType1, "AM-01N")
    {
      GetType = "AM01"
    };
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType1, "AM-08")
    {
      GetType = "AM08"
    };
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Left Arrow", EnumMarkingTypes.LeftArrow);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType2, "AM-02")
    {
      GetType = "AM02"
    };
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType2, "AM-09")
    {
      GetType = "AM09"
    };
    markingType2.Abbrevations.Add(abbrevation3);
    markingType2.Abbrevations.Add(abbrevation4);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("Right Arrow", EnumMarkingTypes.LeftArrow);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType3, "AM-03")
    {
      GetType = "AM03"
    };
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType3, "AM-10")
    {
      GetType = "AM10"
    };
    markingType3.Abbrevations.Add(abbrevation5);
    markingType3.Abbrevations.Add(abbrevation6);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Straight & Left Arrow", EnumMarkingTypes.StraightLeftArrow);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType4, "AM-04")
    {
      GetType = "AM04"
    };
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType4, "AM-11")
    {
      GetType = "AM11"
    };
    markingType4.Abbrevations.Add(abbrevation7);
    markingType4.Abbrevations.Add(abbrevation8);
    this.MarkingTypes.Add(markingType4);
    MarkingType markingType5 = new MarkingType("Straight & Right Arrow", EnumMarkingTypes.StraightRightArrow);
    markingType5.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation9 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType4, "AM-05")
    {
      GetType = "AM05"
    };
    Abbrevation abbrevation10 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType4, "AM-12")
    {
      GetType = "AM12"
    };
    markingType5.Abbrevations.Add(abbrevation9);
    markingType5.Abbrevations.Add(abbrevation10);
    this.MarkingTypes.Add(markingType5);
    MarkingType markingType6 = new MarkingType("Right & Left Arrow", EnumMarkingTypes.RightLeftArrow);
    markingType6.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation11 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType6, "AM-06N")
    {
      GetType = "AM06"
    };
    markingType6.Abbrevations.Add(abbrevation11);
    this.MarkingTypes.Add(markingType6);
    MarkingType markingType7 = new MarkingType("Staright, Right & Left Arrow", EnumMarkingTypes.StarightRightLeftArrow);
    markingType7.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation12 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType7, "AM-07N")
    {
      GetType = "AM07"
    };
    markingType7.Abbrevations.Add(abbrevation12);
    this.MarkingTypes.Add(markingType7);
    MarkingType markingType8 = new MarkingType("Forward Arrow", EnumMarkingTypes.ForwardArrow);
    markingType8.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation13 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType8, "AM-13")
    {
      GetType = "AM13"
    };
    markingType8.Abbrevations.Add(abbrevation13);
    this.MarkingTypes.Add(markingType8);
    MarkingType markingType9 = new MarkingType("Arrow For Cycle Track", EnumMarkingTypes.ArrowForCycleTrack);
    markingType9.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation14 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType9, "AM-14")
    {
      GetType = "AM14"
    };
    Abbrevation abbrevation15 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType9, "AM-15")
    {
      GetType = "AM15"
    };
    Abbrevation abbrevation16 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType9, "AM-16")
    {
      GetType = "AM16"
    };
    markingType9.Abbrevations.Add(abbrevation14);
    markingType9.Abbrevations.Add(abbrevation15);
    markingType9.Abbrevations.Add(abbrevation16);
    this.MarkingTypes.Add(markingType9);
    MarkingType markingType10 = new MarkingType("Deflection Arrow", EnumMarkingTypes.DeflectionArrow);
    markingType10.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation17 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType10, "AM-17")
    {
      GetType = "AM17"
    };
    Abbrevation abbrevation18 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType10, "AM-18")
    {
      GetType = "AM18"
    };
    Abbrevation abbrevation19 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType10, "AM-19")
    {
      GetType = "AM19"
    };
    markingType10.Abbrevations.Add(abbrevation17);
    markingType10.Abbrevations.Add(abbrevation18);
    markingType10.Abbrevations.Add(abbrevation19);
    this.MarkingTypes.Add(markingType10);
    MarkingType markingType11 = new MarkingType("Bifurcation Arrow", EnumMarkingTypes.BifurcationArrow);
    markingType11.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation20 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType11, "AM-20")
    {
      GetType = "AM20"
    };
    Abbrevation abbrevation21 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType11, "AM-21")
    {
      GetType = "AM21"
    };
    Abbrevation abbrevation22 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType11, "AM-22")
    {
      GetType = "AM22"
    };
    markingType11.Abbrevations.Add(abbrevation20);
    markingType11.Abbrevations.Add(abbrevation21);
    markingType11.Abbrevations.Add(abbrevation22);
    this.MarkingTypes.Add(markingType11);
    MarkingType markingType12 = new MarkingType("Roundabout Rotation Arrow", EnumMarkingTypes.RoundaboutRotationArrow);
    markingType12.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation23 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType12, "AM-23")
    {
      GetType = "AM23"
    };
    Abbrevation abbrevation24 = new Abbrevation(EnumRoadMarkingCategroy.Arrow, markingType12, "AM-24")
    {
      GetType = "AM24"
    };
    markingType12.Abbrevations.Add(abbrevation23);
    markingType12.Abbrevations.Add(abbrevation24);
    this.MarkingTypes.Add(markingType12);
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
