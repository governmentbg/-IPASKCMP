using Kontrax.InfoCenter.DAL;
using System;
using System.Collections.Generic;
using System.Data.Entity.Spatial;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Kontrax.InfoCenter.Portal.Utils
{
    public class Geography
    {
        InfoCenterEntities context = new InfoCenterEntities();

        private bool Contains(int district, DbGeography point)
        {
            var current_district = context.DISTRICTs.Find(district);

            if (current_district.POLYGON != null)
            {
                try
                {
                    return current_district.POLYGON.Intersects(point);
                }
                catch
                {
                    return false;
                }
            }
            else
            {
                var points = from i in context.DISTRICT_POINT
                             where i.DISTRICT_ID == district
                             select i.NODE;

                var mem_points = from i in points.ToList()
                                 select String.Format("{0} {1}", i.Longitude.Value, i.Latitude.Value).Replace(",", ".");

                var list_points = mem_points.ToList();
                if (list_points.Count() > 0)
                {
                    list_points.Add(list_points[0]);

                    var array_points = String.Join(",", list_points.ToArray());
                    try
                    {
                        var polygon = DbGeography.PolygonFromText("POLYGON((" + array_points + "))", 4326);
                        try
                        {
                            return polygon.Intersects(point);
                        }
                        catch
                        {
                            return false;
                        }
                    }
                    catch
                    {
                        return false;
                    }

                }
                else
                {
                    return false;
                }
            }
        }

        public DISTRICT Contains(string point, string CODE)
        {
            var coordinates = point.Split(',');
            var item = DbGeography.PointFromText(String.Format("POINT({0} {1})", coordinates[1], coordinates[0]), 4326);

            DISTRICT selected_district = null;

            //Parallel.ForEach(context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == CODE), (district, loopState) =>
            //{
            //    if (Contains(district.ID, item))
            //    {
            //        selected_district = district;
            //        loopState.Stop();
            //    }
            //});

            // Sequential
            foreach (var district in context.DISTRICTs.Where(i => i.DISTRICT_TYPE.CODE == CODE && i.EFECTIVE == true))
            {
                if (Contains(district.ID, item))
                {
                    selected_district = district;
                    break;
                }
            }

            if (selected_district != null)
            {
                return selected_district;
            }
            else
            {
                return selected_district;
            }
        }

        public bool IsClockwisePolygon(string[] points)
        {
            if (points != null || points.Length == 0) return true;
            var coordPoints = new List<Point>();
            NumberFormatInfo nfi = new NumberFormatInfo();
            nfi.NumberDecimalSeparator = ".";
            foreach (var point in points)
            {
                var coordinates = point.Split(',');
                Point p = new Point();
                try
                {
                    p.Y = Convert.ToDouble(coordinates[1], nfi);
                    p.X = Convert.ToDouble(coordinates[0], nfi);
                }
                catch
                {
                    p.Y = Convert.ToDouble(coordinates[1].Replace(".",","));
                    p.X = Convert.ToDouble(coordinates[0].Replace(".",","));
                }
                coordPoints.Add(p);
            }

            bool isClockwise = false;

            double sum = 0;

            for (int i = 0; i < coordPoints.Count - 1; i++)
            {

                sum += (coordPoints[i + 1].X - coordPoints[i].X) * (coordPoints[i + 1].Y + coordPoints[i].Y);

            }
            sum += (coordPoints.First().X - coordPoints.Last().X) * (coordPoints.First().Y + coordPoints.Last().Y);

            isClockwise = (sum > 0) ? true : false;

            return isClockwise;

        }



    }

    public class Point
    {
        public double X { get; set; }
        public double Y { get; set; }
    }
}