// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.UI.Forms.SelectRoadPattern
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.Models;
using C3DRoadMarkings.ViewModels;
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

#nullable disable
namespace C3DRoadMarkings.UI.Forms;

public partial class SelectRoadPattern : Window, IComponentConnector
{
  private VMAddRoadMarking VMAddRoadMarking;
  internal Grid Data;
  internal Label lbCategoryName;
  internal ComboBox cbMarkingTypes;
  internal ComboBox cdAbbrevation;
  internal Button btnSelect;
  internal Button btnOk;
  internal Button btnCancel;
  private bool _contentLoaded;

  public SelectRoadPattern(string title, EnumRoadMarkingCategroy markingCategroy)
  {
    this.Title = title;
    this.InitializeComponent();
    this.VMAddRoadMarking = new VMAddRoadMarking();
  }

  private void Window_Loaded(object sender, RoutedEventArgs e)
  {
  }

  private void CbMarkingTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
  {
  }

  private void CdAbbrevation_SelectionChanged(object sender, SelectionChangedEventArgs e)
  {
  }

  private void BtnSelect_Click(object sender, RoutedEventArgs e)
  {
  }

  [DebuggerNonUserCode]
  [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
  public void InitializeComponent()
  {
    if (this._contentLoaded)
      return;
    this._contentLoaded = true;
    Application.LoadComponent((object) this, new Uri("/C3DRoadMarkings;component/ui/forms/selectroadpattern.xaml", UriKind.Relative));
  }

  [DebuggerNonUserCode]
  [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
  [EditorBrowsable(EditorBrowsableState.Never)]
  void IComponentConnector.Connect(int connectionId, object target)
  {
    switch (connectionId)
    {
      case 1:
        ((FrameworkElement) target).Loaded += new RoutedEventHandler(this.Window_Loaded);
        break;
      case 2:
        this.Data = (Grid) target;
        break;
      case 3:
        this.lbCategoryName = (Label) target;
        break;
      case 4:
        this.cbMarkingTypes = (ComboBox) target;
        this.cbMarkingTypes.SelectionChanged += new SelectionChangedEventHandler(this.CbMarkingTypes_SelectionChanged);
        break;
      case 5:
        this.cdAbbrevation = (ComboBox) target;
        this.cdAbbrevation.SelectionChanged += new SelectionChangedEventHandler(this.CdAbbrevation_SelectionChanged);
        break;
      case 6:
        this.btnSelect = (Button) target;
        this.btnSelect.Click += new RoutedEventHandler(this.BtnSelect_Click);
        break;
      case 7:
        this.btnOk = (Button) target;
        this.btnOk.Click += new RoutedEventHandler(this.BtnSelect_Click);
        break;
      case 8:
        this.btnCancel = (Button) target;
        this.btnCancel.Click += new RoutedEventHandler(this.BtnSelect_Click);
        break;
      default:
        this._contentLoaded = true;
        break;
    }
  }
}
