// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.UI.Forms.TM
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.Models;
using C3DRoadMarkings.ViewModels;
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

#nullable disable
namespace C3DRoadMarkings.UI.Forms;

public partial class TM : Window, IComponentConnector
{
  private VmAddTM VmAddTM;
  internal Label lCategoryName;
  internal ComboBox cbMarkingTypes;
  internal DataGrid AbbreviationGrid;
  internal Button btnOk;
  internal Button btnCancel;
  private bool _contentLoaded;

  public TM()
  {
    this.InitializeComponent();
    this.VmAddTM = new VmAddTM();
  }

  private void Window_Loaded(object sender, RoutedEventArgs e)
  {
    this.Title = "Add Transverse Pattern";
    this.lCategoryName.Content = (object) "Select Pattern";
    this.cbMarkingTypes.ItemsSource = (IEnumerable) this.VmAddTM.ListOfTypes;
    if (this.cbMarkingTypes.ItemsSource == null)
      return;
    this.cbMarkingTypes.SelectedIndex = 0;
  }

  private void CbMarkingTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
  {
    string str = this.cbMarkingTypes.SelectedValue.ToString();
    ObservableCollection<AbbreviationContent> observableCollection = new ObservableCollection<AbbreviationContent>();
    foreach (string subType in this.VmAddTM.GetSubTypes(str))
    {
      AbbreviationContent abbreviationContent = new AbbreviationContent(subType, str);
      observableCollection.Add(abbreviationContent);
    }
    this.AbbreviationGrid.ItemsSource = (IEnumerable) observableCollection;
  }

  private void BtnOk_Click(object sender, RoutedEventArgs e)
  {
    this.VmAddTM.GetAbbPatten((this.AbbreviationGrid.SelectedValue as AbbreviationContent).AbbName);
    this.VmAddTM.Execute();
    this.Close();
  }

  private void BtnCancel_Click(object sender, RoutedEventArgs e) => this.Close();

  [DebuggerNonUserCode]
  [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
  public void InitializeComponent()
  {
    if (this._contentLoaded)
      return;
    this._contentLoaded = true;
    Application.LoadComponent((object) this, new Uri("/C3DRoadMarkings;component/ui/forms/tm.xaml", UriKind.Relative));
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
        this.lCategoryName = (Label) target;
        break;
      case 3:
        this.cbMarkingTypes = (ComboBox) target;
        this.cbMarkingTypes.SelectionChanged += new SelectionChangedEventHandler(this.CbMarkingTypes_SelectionChanged);
        break;
      case 4:
        this.AbbreviationGrid = (DataGrid) target;
        break;
      case 5:
        this.btnOk = (Button) target;
        this.btnOk.Click += new RoutedEventHandler(this.BtnOk_Click);
        break;
      case 6:
        this.btnCancel = (Button) target;
        this.btnCancel.Click += new RoutedEventHandler(this.BtnCancel_Click);
        break;
      default:
        this._contentLoaded = true;
        break;
    }
  }
}
