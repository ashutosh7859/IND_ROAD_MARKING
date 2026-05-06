// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.C3DEntry
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.Runtime;
using C3DRoadMarkings.UI.Forms;
using System;
using System.IO;

#nullable disable
namespace C3DRoadMarkings;

public class C3DEntry : IExtensionApplication
{
  public void Initialize()
  {
  }

  public void Terminate()
  {
  }

  [CommandMethod("AddLongitudinalPattern")]
  public void AddLongitudinalMarkings()
  {
    try
    {
      new LM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }

  [CommandMethod("AddTransversePattern")]
  public void AddTransverseMarkings()
  {
    try
    {
      new C3DRoadMarkings.UI.Forms.TM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }

  [CommandMethod("AddHazardPattern")]
  public void AddHazardMarkings()
  {
    try
    {
      new HM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }

  [CommandMethod("AddBlockPattern")]
  public void AddBlockMarkings()
  {
    try
    {
      new BM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }

  [CommandMethod("AddArrowPattern")]
  public void AddArrowMarkings()
  {
    try
    {
      new AM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }

  [CommandMethod("AddDirectionalPattern")]
  public void AddDirectionalMarkings()
  {
    try
    {
      new DM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }

  [CommandMethod("AddAFacilityPattern")]
  public void AddFacilityMarkings()
  {
    try
    {
      new FM().ShowDialog();
    }
    catch (Exception ex)
    {
      StreamWriter streamWriter = File.AppendText(Path.Combine(Path.GetTempPath(), "temp.txt"));
      streamWriter.Write(ex.Message);
      streamWriter.Close();
    }
  }

  [CommandMethod("Add3DDrape")]
  public void Add3DDrape()
  {
    try
    {
    }
    catch (Exception ex)
    {
    }
  }
}
