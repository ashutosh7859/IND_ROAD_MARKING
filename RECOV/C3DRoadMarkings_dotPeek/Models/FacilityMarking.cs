// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.FacilityMarking
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class FacilityMarking
{
  public FacilityMarking()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Block;
    this.MarkingTypes = new List<MarkingType>();
    this.DictMarkingTypeAndAbb = new Dictionary<string, List<string>>();
    this.GenerateTypesForFM();
    this.SetDictMarkingTypeAndAbb();
  }

  public Dictionary<string, List<string>> DictMarkingTypeAndAbb { get; private set; }

  public List<MarkingType> MarkingTypes { get; private set; }

  public EnumRoadMarkingCategroy RoadMarkingCategroy { get; private set; }

  public void GenerateTypesForFM()
  {
    MarkingType markingType1 = new MarkingType("Parking Mid Block", EnumMarkingTypes.ParkingMidBlock);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType1, "FM-01")
    {
      GetType = "FM01"
    };
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType1, "FM-02")
    {
      GetType = "FM02"
    };
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType1, "FM-03")
    {
      GetType = "FM03"
    };
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType1, "FM-07")
    {
      GetType = "FM07"
    };
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType1, "FM-08")
    {
      GetType = "FM08"
    };
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType1, "FM-09")
    {
      GetType = "FM09"
    };
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    markingType1.Abbrevations.Add(abbrevation3);
    markingType1.Abbrevations.Add(abbrevation4);
    markingType1.Abbrevations.Add(abbrevation5);
    markingType1.Abbrevations.Add(abbrevation6);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Parking Last Block", EnumMarkingTypes.ParkingLastBlock);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType2, "FM-04")
    {
      GetType = "FM04"
    };
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType2, "FM-05")
    {
      GetType = "FM05"
    };
    Abbrevation abbrevation9 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType2, "FM-06")
    {
      GetType = "FM06"
    };
    Abbrevation abbrevation10 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType2, "FM-10")
    {
      GetType = "FM10"
    };
    Abbrevation abbrevation11 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType2, "FM-11")
    {
      GetType = "FM11"
    };
    Abbrevation abbrevation12 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType2, "FM-12")
    {
      GetType = "FM12"
    };
    markingType2.Abbrevations.Add(abbrevation7);
    markingType2.Abbrevations.Add(abbrevation8);
    markingType2.Abbrevations.Add(abbrevation9);
    markingType2.Abbrevations.Add(abbrevation10);
    markingType2.Abbrevations.Add(abbrevation11);
    markingType2.Abbrevations.Add(abbrevation12);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("Word Message Bus Lane", EnumMarkingTypes.WordMessageBusLane);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation13 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType3, "FM-13")
    {
      GetType = "FM13"
    };
    markingType3.Abbrevations.Add(abbrevation13);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Word Message Bus Stop", EnumMarkingTypes.WordMessageBusStop);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation14 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType4, "FM-14")
    {
      GetType = "FM14"
    };
    markingType4.Abbrevations.Add(abbrevation14);
    this.MarkingTypes.Add(markingType4);
    MarkingType markingType5 = new MarkingType("Word Message Tram And Bus Only", EnumMarkingTypes.WordMessageTramAndBusOnly);
    markingType5.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation15 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType5, "FM-15")
    {
      GetType = "FM15"
    };
    markingType5.Abbrevations.Add(abbrevation15);
    this.MarkingTypes.Add(markingType5);
    MarkingType markingType6 = new MarkingType("Word Message Taxis", EnumMarkingTypes.WordMessageTaxis);
    markingType6.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation16 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType6, "FM-16")
    {
      GetType = "FM16"
    };
    Abbrevation abbrevation17 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType6, "FM-17")
    {
      GetType = "FM17"
    };
    markingType6.Abbrevations.Add(abbrevation16);
    markingType6.Abbrevations.Add(abbrevation17);
    this.MarkingTypes.Add(markingType6);
    MarkingType markingType7 = new MarkingType("Word Message Disabled", EnumMarkingTypes.WordMessageDisabled);
    markingType7.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation18 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType7, "FM-18")
    {
      GetType = "FM18"
    };
    markingType7.Abbrevations.Add(abbrevation18);
    this.MarkingTypes.Add(markingType7);
    MarkingType markingType8 = new MarkingType("Word Message Slow For Cycle Track", EnumMarkingTypes.WordMessageSlowForCycleTrack);
    markingType8.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation19 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType8, "FM-19")
    {
      GetType = "FM19"
    };
    Abbrevation abbrevation20 = new Abbrevation(EnumRoadMarkingCategroy.Facility, markingType8, "FM-20")
    {
      GetType = "FM20"
    };
    markingType8.Abbrevations.Add(abbrevation19);
    markingType8.Abbrevations.Add(abbrevation20);
    this.MarkingTypes.Add(markingType8);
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
