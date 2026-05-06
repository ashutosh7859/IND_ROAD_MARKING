// Decompiled with JetBrains decompiler
// Type: C3DRoadMarkings.Commands.AddHMRequest
// Assembly: C3DRoadMarkings, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 1AFF05A1-1CCE-438D-A780-A6F0DCEC899F
// Assembly location: D:\A S H U\DUMP\ROAD MARKING\C3DRoadMarkings.dll

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using C3DRoadMarkings.Models;
using C3DRoadMarkings.Utils;
using System;

#nullable disable
namespace C3DRoadMarkings.Commands;

public class AddHMRequest
{
  private Polyline pLine1;
  private Polyline pLine2;
  private Document acDoc;
  private string blockName;
  private Abbrevation Abb;
  private Point3d pt3d;
  private Point3d startPt3Plines;

  public Chevron Chevron { get; private set; }

  public AddHMRequest(Abbrevation abb)
  {
    this.Abb = abb;
    if (!string.IsNullOrEmpty(abb.GetType))
      this.blockName = this.Abb.GetType;
    this.pLine1 = (Polyline) null;
    this.pLine2 = (Polyline) null;
    this.pt3d = Point3d.Origin;
  }

  public void AddHMToDoc()
  {
    try
    {
      this.acDoc = Application.DocumentManager.MdiActiveDocument;
      if (!this.SelectPLines() || !GetAcadUserInputs.GetPointFromUser(out this.pt3d, "\n Select start point:"))
        return;
      if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Chevron)
        this.DrawCheveron();
      else if (this.Abb.ParentMarkingType.MarkingTypes == EnumMarkingTypes.Diagonal)
        this.DrawDiagonal();
    }
    catch (Exception ex)
    {
    }
  }

  private void DrawDiagonal()
  {
    if (!this.GetStartPt3dOfPolyLines())
      return;
    double angleInRad1 = this.Abb.AngleInRad;
    double width = this.Abb.Width;
    double spacing = this.Abb.Spacing;
    Point3d startLine1Pt = ((Curve) this.pLine1).GetClosestPointTo(this.pt3d, false);
    Vector3d vectorTo1 = ((Point3d) ref this.startPt3Plines).GetVectorTo(startLine1Pt);
    Vector3d uniV1 = ((Vector3d) ref vectorTo1).DivideBy(((Vector3d) ref vectorTo1).Length);
    Vector3d vectorTo2 = ((Point3d) ref this.startPt3Plines).GetVectorTo(((Curve) this.pLine2).GetClosestPointTo(this.pt3d, false));
    double angleInRad2 = Math.PI / 2.0 - (Math.PI / 2.0 - ((Vector3d) ref vectorTo1).GetAngleTo(vectorTo2) - this.Abb.AngleInRad);
    bool flag = true;
    int num1 = 1;
    while (flag)
    {
      double num2 = 2.6;
      if (num1 > 1)
      {
        Matrix3d matrix3d = Matrix3d.Displacement(((Vector3d) ref uniV1).MultiplyBy(num2));
        startLine1Pt = ((Point3d) ref startLine1Pt).TransformBy(matrix3d);
      }
      Point3dCollection diagonalBoxPoint = this.GetDiagonalBoxPoint(startLine1Pt, angleInRad2, width, uniV1);
      if (DisposableWrapper.op_Inequality((DisposableWrapper) diagonalBoxPoint, (DisposableWrapper) null))
      {
        Polyline pLine = LineUtils.AddPolylineByPoinsCollection(this.acDoc, diagonalBoxPoint);
        if (DisposableWrapper.op_Inequality((DisposableWrapper) pLine, (DisposableWrapper) null))
          LineUtils.AddHatchingTOPolyline(this.acDoc, pLine);
        ++num1;
      }
      else
        break;
    }
  }

  private Point3dCollection GetDiagonalBoxPoint(
    Point3d startLine1Pt,
    double angleInRad,
    double width,
    Vector3d uniV1)
  {
    Point3dCollection diagonalBoxPoint = (Point3dCollection) null;
    if (LineUtils.IsPointOnPolyline(this.pLine1, startLine1Pt))
    {
      Point3dCollection diagonalLinePoints1 = this.GetDiagonalLinePoints(startLine1Pt, angleInRad);
      if (DisposableWrapper.op_Inequality((DisposableWrapper) diagonalLinePoints1, (DisposableWrapper) null))
      {
        Matrix3d matrix3d = Matrix3d.Displacement(((Vector3d) ref uniV1).MultiplyBy(width));
        Point3d point3d = ((Point3d) ref startLine1Pt).TransformBy(matrix3d);
        if (LineUtils.IsPointOnPolyline(this.pLine1, point3d))
        {
          Point3dCollection diagonalLinePoints2 = this.GetDiagonalLinePoints(point3d, angleInRad);
          if (DisposableWrapper.op_Inequality((DisposableWrapper) diagonalLinePoints2, (DisposableWrapper) null))
          {
            diagonalBoxPoint = new Point3dCollection();
            diagonalBoxPoint.Add(diagonalLinePoints1[0]);
            diagonalBoxPoint.Add(diagonalLinePoints2[0]);
            diagonalBoxPoint.Add(diagonalLinePoints2[1]);
            diagonalBoxPoint.Add(diagonalLinePoints1[1]);
          }
        }
      }
    }
    return diagonalBoxPoint;
  }

  private Point3dCollection GetDiagonalLinePoints(Point3d startLinePt, double angleInRad)
  {
    Point3dCollection diagonalLinePoints = (Point3dCollection) null;
    Point3d closestPointTo = ((Curve) this.pLine2).GetClosestPointTo(startLinePt, false);
    double num = ((Point3d) ref startLinePt).DistanceTo(closestPointTo) / Math.Tan(angleInRad);
    Vector3d vectorTo = ((Point3d) ref closestPointTo).GetVectorTo(this.startPt3Plines);
    Vector3d vector3d = ((Vector3d) ref vectorTo).DivideBy(((Vector3d) ref vectorTo).Length);
    Matrix3d matrix3d = Matrix3d.Displacement(((Vector3d) ref vector3d).MultiplyBy(num));
    Point3d point3d = ((Point3d) ref closestPointTo).TransformBy(matrix3d);
    LineUtils.AddPolylineByPoins(this.acDoc, startLinePt, point3d);
    if (LineUtils.IsPointOnPolyline(this.pLine2, point3d))
    {
      diagonalLinePoints = new Point3dCollection();
      diagonalLinePoints.Add(startLinePt);
      diagonalLinePoints.Add(point3d);
    }
    return diagonalLinePoints;
  }

  public bool SelectPLines()
  {
    this.pLine1 = GetAcadUserInputs.GetSinglePolyline("Select 1st Polyline: ");
    if (DisposableWrapper.op_Equality((DisposableWrapper) this.pLine1, (DisposableWrapper) null))
      return false;
    this.pLine2 = GetAcadUserInputs.GetSinglePolyline("Select 2nd Polyline: ");
    return !DisposableWrapper.op_Equality((DisposableWrapper) this.pLine2, (DisposableWrapper) null);
  }

  public void DrawCheveron()
  {
    if (!this.GetStartPt3dOfPolyLines())
      return;
    Vector3d firstDerivative = ((Curve) this.pLine1).GetFirstDerivative(this.startPt3Plines);
    double angleTo1 = ((Vector3d) ref firstDerivative).GetAngleTo(((Curve) this.pLine2).GetFirstDerivative(this.startPt3Plines));
    double num1;
    if (angleTo1 > Math.PI / 2.0)
      num1 = Math.PI - angleTo1;
    double num2 = ((Point3d) ref this.pt3d).DistanceTo(this.startPt3Plines);
    ((Point3d) ref this.startPt3Plines).GetVectorTo(this.pt3d);
    Point3d enfPointOfLine1 = this.GetEnfPointOfLine(this.startPt3Plines, this.pLine1);
    Point3d enfPointOfLine2 = this.GetEnfPointOfLine(this.startPt3Plines, this.pLine2);
    Vector3d vectorTo1 = ((Point3d) ref this.startPt3Plines).GetVectorTo(enfPointOfLine1);
    Vector3d vectorTo2 = ((Point3d) ref this.startPt3Plines).GetVectorTo(enfPointOfLine2);
    Vector3d v1 = ((Vector3d) ref vectorTo1).DivideBy(((Vector3d) ref vectorTo1).Length);
    Vector3d v2 = ((Vector3d) ref vectorTo2).DivideBy(((Vector3d) ref vectorTo2).Length);
    ((Vector3d) ref v1).GetAngleTo(v2);
    ((Vector3d) ref v2).GetAngleTo(v1);
    Math.Atan2(((Point3d) ref this.startPt3Plines).Y, ((Point3d) ref this.startPt3Plines).X);
    double angleTo2 = ((Vector3d) ref vectorTo1).GetAngleTo(vectorTo2);
    double angleV1ToV2 = this.GetAngleV1ToV2(v1, v2);
    num1 = angleTo2 / 2.0;
    double num3 = angleV1ToV2 / 2.0;
    Vector3d vector3d = ((Vector3d) ref vectorTo1).RotateBy(num3, Vector3d.ZAxis);
    Vector3d biSectUnitVect = ((Vector3d) ref vector3d).DivideBy(((Vector3d) ref vector3d).Length);
    this.CreateBlock(((Point3d) ref this.startPt3Plines).TransformBy(Matrix3d.Displacement(((Vector3d) ref biSectUnitVect).MultiplyBy(num2))), Math.PI * 45.0 / 180.0, biSectUnitVect);
  }

  public double GetAngleV1ToV2(Vector3d v1, Vector3d v2)
  {
    double angleV1ToV2 = ((Vector3d) ref v1).GetAngleTo(v2);
    Vector3d vector3d = ((Vector3d) ref v1).CrossProduct(v2);
    if (((Vector3d) ref vector3d).GetAngleTo(Vector3d.ZAxis) != 0.0)
      angleV1ToV2 = -angleV1ToV2;
    return angleV1ToV2;
  }

  public Point3dCollection GetCheveronPattern(
    Point3d startBiSectPt,
    double anangleForBlockRad,
    Vector3d biSectUnitVect,
    double width)
  {
    Point3dCollection cheveronPattern = (Point3dCollection) null;
    Point3dCollection pointsOnHalf1 = this.GetPointsOnHalf(startBiSectPt, anangleForBlockRad);
    Matrix3d matrix3d = Matrix3d.Displacement(((Vector3d) ref biSectUnitVect).MultiplyBy(width));
    Point3d startBiSectPt1 = ((Point3d) ref startBiSectPt).TransformBy(matrix3d);
    Point3dCollection pointsOnHalf2 = this.GetPointsOnHalf(startBiSectPt1, anangleForBlockRad);
    if (DisposableWrapper.op_Inequality((DisposableWrapper) pointsOnHalf1, (DisposableWrapper) null) && DisposableWrapper.op_Inequality((DisposableWrapper) pointsOnHalf2, (DisposableWrapper) null))
    {
      cheveronPattern = new Point3dCollection();
      cheveronPattern.Add(startBiSectPt);
      cheveronPattern.Add(pointsOnHalf1[0]);
      cheveronPattern.Add(pointsOnHalf2[0]);
      cheveronPattern.Add(startBiSectPt1);
      cheveronPattern.Add(pointsOnHalf2[1]);
      cheveronPattern.Add(pointsOnHalf1[1]);
    }
    return cheveronPattern;
  }

  public void CreateBlock(
    Point3d startBiSectPt,
    double anangleForBlockRad,
    Vector3d biSectUnitVect)
  {
    Point3d startBiSectPt1 = startBiSectPt;
    double spacing1 = this.Abb.Spacing;
    double width = this.Abb.Width;
    double angleInRad = this.Abb.AngleInRad;
    bool flag = true;
    int num1 = 1;
    double spacing2 = this.Abb.Spacing;
    while (flag)
    {
      double num2 = 2.6;
      if (num1 > 1)
      {
        Matrix3d matrix3d = Matrix3d.Displacement(((Vector3d) ref biSectUnitVect).MultiplyBy(num2));
        startBiSectPt1 = ((Point3d) ref startBiSectPt1).TransformBy(matrix3d);
      }
      Point3dCollection cheveronPattern = this.GetCheveronPattern(startBiSectPt1, angleInRad, biSectUnitVect, width);
      if (DisposableWrapper.op_Inequality((DisposableWrapper) cheveronPattern, (DisposableWrapper) null))
      {
        Polyline pLine = LineUtils.AddPolylineByPoinsCollection(this.acDoc, cheveronPattern);
        if (DisposableWrapper.op_Inequality((DisposableWrapper) pLine, (DisposableWrapper) null))
          LineUtils.AddHatchingTOPolyline(this.acDoc, pLine);
        ++num1;
      }
      else
        break;
    }
  }

  public Point3dCollection GetPointsOnHalf(Point3d startBiSectPt, double anangleForBlockRad)
  {
    Point3dCollection pointsOnHalf = (Point3dCollection) null;
    Point3d closestPointTo1 = ((Curve) this.pLine1).GetClosestPointTo(startBiSectPt, false);
    Point3d pointonLinebyAngle1 = this.GetPointonLinebyAngle(startBiSectPt, anangleForBlockRad, closestPointTo1);
    if (LineUtils.IsPointOnPolyline(this.pLine1, pointonLinebyAngle1))
    {
      Point3d closestPointTo2 = ((Curve) this.pLine2).GetClosestPointTo(startBiSectPt, false);
      Point3d pointonLinebyAngle2 = this.GetPointonLinebyAngle(startBiSectPt, anangleForBlockRad, closestPointTo2);
      if (LineUtils.IsPointOnPolyline(this.pLine2, pointonLinebyAngle2))
      {
        pointsOnHalf = new Point3dCollection();
        pointsOnHalf.Add(pointonLinebyAngle1);
        pointsOnHalf.Add(pointonLinebyAngle2);
      }
    }
    return pointsOnHalf;
  }

  public Point3d GetPointonLinebyAngle(Point3d ptbiSect, double angle, Point3d ptNearestPine)
  {
    double num = ((Point3d) ref ptbiSect).DistanceTo(ptNearestPine) / Math.Tan(angle);
    Vector3d vector3d = ((Point3d) ref this.startPt3Plines).GetVectorTo(ptNearestPine);
    vector3d = ((Vector3d) ref vector3d).DivideBy(((Vector3d) ref vector3d).Length);
    vector3d = ((Vector3d) ref vector3d).MultiplyBy(num);
    Matrix3d matrix3d = Matrix3d.Displacement(vector3d);
    return ((Point3d) ref ptNearestPine).TransformBy(matrix3d);
  }

  public Point3d GetEnfPointOfLine(Point3d startPt3Plines, Polyline pline)
  {
    return !((Point3d) ref startPt3Plines).IsEqualTo(((Curve) pline).StartPoint) ? ((Curve) pline).StartPoint : ((Curve) pline).EndPoint;
  }

  public bool GetStartPt3dOfPolyLines()
  {
    Point3dCollection point3dCollection = new Point3dCollection();
    ((Entity) this.pLine1).IntersectWith((Entity) this.pLine2, (Intersect) 0, point3dCollection, IntPtr.Zero, IntPtr.Zero);
    if (point3dCollection.Count <= 0)
      return false;
    this.startPt3Plines = point3dCollection[0];
    return true;
  }
}
