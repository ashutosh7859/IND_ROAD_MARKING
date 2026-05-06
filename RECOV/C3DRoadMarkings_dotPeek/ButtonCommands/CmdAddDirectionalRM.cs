// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.ButtonCommands.CmdAddDirectionalRM
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.UI.Forms;
using System;
using System.Windows.Input;

#nullable disable
namespace C3DRoadMarkings.ButtonCommands;

public class CmdAddDirectionalRM : ICommand
{
  public event EventHandler CanExecuteChanged;

  public bool CanExecute(object parameter) => true;

  public void Execute(object parameter)
  {
    try
    {
      new SelectDM().ShowDialog();
    }
    catch (Exception ex)
    {
    }
  }
}
