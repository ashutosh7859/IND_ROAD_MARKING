// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.UI.Forms.SelectLM
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.ViewModels;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

#nullable disable
namespace C3DRoadMarkings.UI.Forms;

public partial class SelectLM : Window, IComponentConnector
{
  private VmAddLM VmAddLM;
  internal Grid Data;
  internal Label lCategoryName;
  internal ComboBox cbMarkingTypes;
  internal ComboBox cbAbbrevation;
  internal Button btnSelect;
  internal Button btnOk;
  internal Button btnCancel;
  private bool _contentLoaded;

  public SelectLM()
  {
    this.InitializeComponent();
    this.VmAddLM = new VmAddLM();
  }

  private void Window_Loaded(object sender, RoutedEventArgs e)
  {
    this.Title = "Add Longitudinal Pattern";
    this.lCategoryName.Content = (object) "Select Pattern";
    this.cbMarkingTypes.ItemsSource = (IEnumerable) this.VmAddLM.ListOfTypes;
    if (this.cbMarkingTypes.ItemsSource == null)
      return;
    this.cbMarkingTypes.SelectedIndex = 0;
  }

  private void CbMarkingTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
  {
    this.cbAbbrevation.ItemsSource = (IEnumerable) this.VmAddLM.GetSubTypes(this.cbMarkingTypes.SelectedValue.ToString());
    if (this.cbAbbrevation.ItemsSource == null)
      return;
    this.cbAbbrevation.SelectedIndex = 0;
  }

  private void BtnOk_Click(object sender, RoutedEventArgs e)
  {
    this.VmAddLM.GetAbbPatten(this.cbAbbrevation.SelectedValue.ToString());
    this.VmAddLM.Execute();
    this.Close();
  }

  private void BtnCancel_Click(object sender, RoutedEventArgs e) => this.Close();

  private void CdAbbrevation_SelectionChanged(object sender, SelectionChangedEventArgs e)
  {
    if (this.cbAbbrevation.SelectedIndex == -1)
      return;
    this.VmAddLM.GetAbbPatten(this.cbAbbrevation.SelectedValue.ToString());
  }

  [DebuggerNonUserCode]
  [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
  public void InitializeComponent()
  {
    if (this._contentLoaded)
      return;
    this._contentLoaded = true;
    Application.LoadComponent((object) this, new Uri("/C3DRoadMarkings;component/ui/forms/selectlm.xaml", UriKind.Relative));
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
        this.lCategoryName = (Label) target;
        break;
      case 4:
        this.cbMarkingTypes = (ComboBox) target;
        this.cbMarkingTypes.SelectionChanged += new SelectionChangedEventHandler(this.CbMarkingTypes_SelectionChanged);
        break;
      case 5:
        this.cbAbbrevation = (ComboBox) target;
        this.cbAbbrevation.SelectionChanged += new SelectionChangedEventHandler(this.CdAbbrevation_SelectionChanged);
        break;
      case 6:
        this.btnSelect = (Button) target;
        break;
      case 7:
        this.btnOk = (Button) target;
        this.btnOk.Click += new RoutedEventHandler(this.BtnOk_Click);
        break;
      case 8:
        this.btnCancel = (Button) target;
        this.btnCancel.Click += new RoutedEventHandler(this.BtnCancel_Click);
        break;
      default:
        this._contentLoaded = true;
        break;
    }
  }
}
