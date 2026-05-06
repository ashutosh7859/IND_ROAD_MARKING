// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.HazardMarkings
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.Models;

public class HazardMarkings
{
  public HazardMarkings()
  {
    this.RoadMarkingCategroy = EnumRoadMarkingCategroy.Hazard;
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
    MarkingType markingType1 = new MarkingType("Chevron", EnumMarkingTypes.Chevron);
    markingType1.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation1 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType1, "HM-01", false);
    abbrevation1.AngleInDegree = 45.0;
    abbrevation1.Spacing = 2600.0;
    abbrevation1.Width = 600.0;
    Abbrevation abbrevation2 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType1, "HM-02", false);
    abbrevation2.AngleInDegree = 45.0;
    abbrevation2.Spacing = 4600.0;
    abbrevation2.Width = 600.0;
    Abbrevation abbrevation3 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType1, "HM-03", false);
    abbrevation3.AngleInDegree = 45.0;
    abbrevation3.Spacing = 6600.0;
    abbrevation3.Width = 600.0;
    Abbrevation abbrevation4 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType1, "HM-04", false);
    abbrevation4.AngleInDegree = 45.0;
    abbrevation4.Spacing = 2600.0;
    abbrevation4.Width = 600.0;
    Abbrevation abbrevation5 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType1, "HM-05", false);
    abbrevation5.AngleInDegree = 45.0;
    abbrevation5.Spacing = 4600.0;
    abbrevation5.Width = 600.0;
    Abbrevation abbrevation6 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType1, "HM-06", false);
    abbrevation6.AngleInDegree = 45.0;
    abbrevation6.Spacing = 6600.0;
    abbrevation6.Width = 600.0;
    markingType1.Abbrevations.Add(abbrevation1);
    markingType1.Abbrevations.Add(abbrevation2);
    markingType1.Abbrevations.Add(abbrevation3);
    markingType1.Abbrevations.Add(abbrevation4);
    markingType1.Abbrevations.Add(abbrevation5);
    markingType1.Abbrevations.Add(abbrevation6);
    this.MarkingTypes.Add(markingType1);
    MarkingType markingType2 = new MarkingType("Diagonal", EnumMarkingTypes.Diagonal);
    markingType2.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation7 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType2, "HM-07", false);
    abbrevation7.AngleInDegree = 45.0;
    abbrevation7.Spacing = 2600.0;
    abbrevation7.Width = 600.0;
    Abbrevation abbrevation8 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType2, "HM-08", false);
    abbrevation8.AngleInDegree = 45.0;
    abbrevation8.Spacing = 4600.0;
    abbrevation8.Width = 600.0;
    Abbrevation abbrevation9 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType2, "HM-09", false);
    abbrevation9.AngleInDegree = 45.0;
    abbrevation9.Spacing = 6600.0;
    abbrevation9.Width = 600.0;
    markingType2.Abbrevations.Add(abbrevation7);
    markingType2.Abbrevations.Add(abbrevation8);
    markingType2.Abbrevations.Add(abbrevation9);
    this.MarkingTypes.Add(markingType2);
    MarkingType markingType3 = new MarkingType("Ladder Hatching", EnumMarkingTypes.LadderHatching);
    markingType3.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation10 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType3, "HM-10", false);
    abbrevation10.AngleInDegree = 45.0;
    abbrevation10.Spacing = 4200.0;
    abbrevation10.Width = 600.0;
    Abbrevation abbrevation11 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType3, "HM-11", false);
    abbrevation11.AngleInDegree = 45.0;
    abbrevation11.Spacing = 6200.0;
    abbrevation11.Width = 600.0;
    Abbrevation abbrevation12 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType3, "HM-12", false);
    abbrevation12.AngleInDegree = 45.0;
    abbrevation12.Spacing = 4200.0;
    abbrevation12.Width = 600.0;
    Abbrevation abbrevation13 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType3, "HM-13", false);
    abbrevation13.AngleInDegree = 45.0;
    abbrevation13.Spacing = 6200.0;
    abbrevation13.Width = 600.0;
    markingType3.Abbrevations.Add(abbrevation10);
    markingType3.Abbrevations.Add(abbrevation11);
    markingType3.Abbrevations.Add(abbrevation12);
    markingType3.Abbrevations.Add(abbrevation13);
    this.MarkingTypes.Add(markingType3);
    MarkingType markingType4 = new MarkingType("Continuous", EnumMarkingTypes.Continuous);
    markingType4.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation14 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType4, "HM-14", false);
    abbrevation14.Width = 100.0;
    Abbrevation abbrevation15 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType4, "HM-15", false);
    abbrevation15.Width = 150.0;
    markingType4.Abbrevations.Add(abbrevation14);
    markingType4.Abbrevations.Add(abbrevation15);
    this.MarkingTypes.Add(markingType4);
    MarkingType markingType5 = new MarkingType("Continuous (Two Lines) ", EnumMarkingTypes.ContinuousTwoLines);
    markingType5.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation16 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType5, "HM-16", false);
    abbrevation16.Width = 100.0;
    Abbrevation abbrevation17 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType5, "HM-17", false);
    abbrevation17.Width = 150.0;
    Abbrevation abbrevation18 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType5, "HM-18", false);
    markingType5.Abbrevations.Add(abbrevation16);
    markingType5.Abbrevations.Add(abbrevation17);
    markingType5.Abbrevations.Add(abbrevation18);
    this.MarkingTypes.Add(markingType5);
    MarkingType markingType6 = new MarkingType("Deflecting", EnumMarkingTypes.Deflecting);
    markingType6.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation19 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType6, "HM-19", false);
    abbrevation19.AngleInDegree = 45.0;
    abbrevation19.Spacing = 4200.0;
    abbrevation19.Width = 200.0;
    Abbrevation abbrevation20 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType6, "HM-20", false);
    abbrevation20.AngleInDegree = 45.0;
    abbrevation20.Spacing = 4200.0;
    abbrevation20.Width = 200.0;
    markingType6.Abbrevations.Add(abbrevation19);
    markingType6.Abbrevations.Add(abbrevation20);
    this.MarkingTypes.Add(markingType6);
    MarkingType markingType7 = new MarkingType("ZIG-ZAG (Hazard)", EnumMarkingTypes.ZIGZAGHazard);
    markingType7.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation21 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType7, "HM-21", false);
    Abbrevation abbrevation22 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType7, "HM-22", false);
    Abbrevation abbrevation23 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType7, "HM-23", false);
    Abbrevation abbrevation24 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType7, "HM-24", false);
    markingType7.Abbrevations.Add(abbrevation21);
    markingType7.Abbrevations.Add(abbrevation22);
    markingType7.Abbrevations.Add(abbrevation23);
    markingType7.Abbrevations.Add(abbrevation24);
    this.MarkingTypes.Add(markingType7);
    MarkingType markingType8 = new MarkingType("Bar Marking", EnumMarkingTypes.BarMarking);
    markingType8.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation25 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType8, "HM-25", false);
    markingType8.Abbrevations.Add(abbrevation25);
    this.MarkingTypes.Add(markingType8);
    MarkingType markingType9 = new MarkingType("Raised Profile Marking", EnumMarkingTypes.RaisedProfileMarking);
    markingType9.Abbrevations = new List<Abbrevation>();
    Abbrevation abbrevation26 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType9, "HM-26", false);
    abbrevation26.AngleInDegree = 45.0;
    abbrevation26.Spacing = 650.0;
    abbrevation26.Width = 150.0;
    Abbrevation abbrevation27 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType9, "HM-27", false);
    abbrevation27.AngleInDegree = 45.0;
    abbrevation27.Spacing = 700.0;
    abbrevation27.Width = 200.0;
    Abbrevation abbrevation28 = new Abbrevation(EnumRoadMarkingCategroy.Hazard, markingType9, "HM-28", false);
    abbrevation28.AngleInDegree = 45.0;
    abbrevation28.Spacing = 450.0;
    abbrevation28.Width = 200.0;
    markingType9.Abbrevations.Add(abbrevation26);
    markingType9.Abbrevations.Add(abbrevation27);
    markingType9.Abbrevations.Add(abbrevation28);
    this.MarkingTypes.Add(markingType9);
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
