// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Models.AbbreviationContent
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using C3DRoadMarkings.Properties;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Media.Imaging;

#nullable disable
namespace C3DRoadMarkings.Models;

public class AbbreviationContent
{
  public string AbbName { get; set; }

  public string AbbType { get; set; }

  public BitmapImage Image { get; set; }

  public AbbreviationContent(string AbbName, string Type)
  {
    this.AbbName = AbbName;
    this.AbbType = Type;
    try
    {
      if (!(Resources.ResourceManager.GetObject(AbbName.Replace('-', '_').Replace(' ', '_')) is Bitmap bmp))
        return;
      this.Image = this.ImageSourceForBitmap(bmp);
    }
    catch (Exception ex)
    {
    }
  }

  public BitmapImage ImageSourceForBitmap(Bitmap bmp)
  {
    try
    {
      System.Drawing.Image image = (System.Drawing.Image) bmp;
      BitmapImage bitmapImage = new BitmapImage();
      bitmapImage.BeginInit();
      MemoryStream memoryStream = new MemoryStream();
      image.Save((Stream) memoryStream, ImageFormat.Png);
      memoryStream.Seek(0L, SeekOrigin.Begin);
      bitmapImage.StreamSource = (Stream) memoryStream;
      bitmapImage.EndInit();
      return bitmapImage;
    }
    catch (Exception ex)
    {
    }
    return (BitmapImage) null;
  }
}
