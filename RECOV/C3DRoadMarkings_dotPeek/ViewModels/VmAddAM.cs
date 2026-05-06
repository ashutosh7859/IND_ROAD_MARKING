// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.ViewModels.VmAddAM
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.Commands;
using C3DRoadMarkings.Models;
using System;
using System.Collections.Generic;

#nullable disable
namespace C3DRoadMarkings.ViewModels;

public class VmAddAM
{
  private ArrowMarkings ArrowMarkings;
  public List<string> ListOfTypes;
  public List<string> ListOfSubtypesTypes;
  public Dictionary<string, List<string>> DictMarkingTypeAndAbb;
  private AddAMRequest AddAMRequest;
  private Abbrevation abbPatten;

  public VmAddAM()
  {
    this.ArrowMarkings = new ArrowMarkings();
    this.DictMarkingTypeAndAbb = this.ArrowMarkings.DictMarkingTypeAndAbb;
    this.ListOfTypes = new List<string>();
    foreach (KeyValuePair<string, List<string>> keyValuePair in this.DictMarkingTypeAndAbb)
      this.ListOfTypes.Add(keyValuePair.Key);
  }

  public List<string> GetSubTypes(string typeName)
  {
    List<string> stringList = (List<string>) null;
    this.ListOfSubtypesTypes = (List<string>) null;
    if (this.DictMarkingTypeAndAbb != null && this.DictMarkingTypeAndAbb.TryGetValue(typeName, out stringList))
      this.ListOfSubtypesTypes = stringList;
    return this.ListOfSubtypesTypes;
  }

  public Abbrevation GetAbbPatten(string abbName)
  {
    Abbrevation abbPatten = (Abbrevation) null;
    foreach (MarkingType markingType in this.ArrowMarkings.MarkingTypes)
    {
      foreach (Abbrevation abbrevation in markingType.Abbrevations)
      {
        if (abbName.Equals(abbrevation.AbbrevationName))
        {
          abbPatten = abbrevation;
          this.abbPatten = abbPatten;
          break;
        }
      }
      if (abbPatten != null)
        break;
    }
    return abbPatten;
  }

  public void Execute()
  {
    if (this.abbPatten == null)
      return;
    this.AddAMRequest = new AddAMRequest(this.abbPatten);
    this.AddAMRequest.AddLMToDoc();
  }

  public static implicit operator VmAddAM(VmAddBM v) => throw new NotImplementedException();
}
