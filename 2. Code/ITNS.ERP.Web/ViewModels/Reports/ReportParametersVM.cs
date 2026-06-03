using ITNS.ERP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace ITNS.ERP.Web.ViewModels.Reports
{
    public class ReportParametersVM
    {
        public int Id { get; set; }
        public string Year { get; set; }
        public int IndicatorId { get; set; }
        public string Indicator { get; set; }
        public List<ReportParametersItemsVM> Items { get; set; }
        public string ItemJson { get; set; }
        public string Area { get; set; }
        public int AreaId { get; set; }

        //Valor colores
        //1=verde
        //2= amarillo
        //3=rojo

        public ReportParametersVM(Model.KPIS_Parameters p, DateTime start, DateTime end)
        {
            List<ReportParametersItemsVM> list = new List<ReportParametersItemsVM>();
            this.IndicatorId = p.Cat_IndicatorId_FK;
            this.Indicator = p.Indicators.Name;
            this.Year = p.Year.ToString();
            this.Area = p.Indicators.KPIS_Areas.Name;


            if (p.KPIS_ParametersItems != null)
            {
                foreach (var item in p.KPIS_ParametersItems.Where(a => a.ParameterOrValue == false))
                {
                    bool AddToListKPIs = false;
                    if (p.Year == start.Year)
                    {
                        if (item.Month >= start.Month)
                            AddToListKPIs = true;
                    }
                    else
                    {
                        if (p.Year == end.Year)
                            if (item.Month <= end.Month)
                                AddToListKPIs = true;

                    }

                    if (AddToListKPIs)
                    {
                        list.Add(new ReportParametersItemsVM()
                        {
                            ReportParameterId = item.Id,
                            Month = item.Month,
                            MonthName = GetNameMonth(item.Month),
                            ParameterOrValue = false,
                            Value = item.Value,
                            ValueShort=Helpers.Utilities.AbbreviateNumber(item.Value),
                            Color = item.Color,
                            PercentageCompleted = item.PercentageComplete

                        });
                    }
                }
                this.Items = list;
            }
        }





        public ReportParametersVM(bool MonthYear)
        {
            Random r = new Random();

            List<ReportParametersItemsVM> list = new List<ReportParametersItemsVM>();

            int color = 0;

            if (MonthYear)
            {
                for (int i = 1; i < 13; i++)
                {

                    int Value = r.Next(50, 100);

                    if (Value < 80)
                        color = 3;
                    else if (Value > 80 && Value < 90)
                        color = 2;
                    else
                        color = 1;

                    list.Add(new ReportParametersItemsVM()
                    {
                        ReportParameterId = this.Id,
                        Month = i,
                        MonthName = GetNameMonth(i),
                        ParameterOrValue = false,
                        Value = Value,
                        Color = color

                    });
                }
            }
            else
            {

                int CurrentMotnh = DateTime.Now.Month;
                int mesFin = 12;
                int i = CurrentMotnh + 1;

                while (i < mesFin + 1) {

                    int Value = r.Next(50, 100);

                    if (Value < 80)
                        color = 3;
                    else if (Value > 80 && Value < 90)
                        color = 2;
                    else
                        color = 1;

                    list.Add(new ReportParametersItemsVM()
                    {
                        ReportParameterId = this.Id,
                        Month = i,
                        MonthName = GetNameMonth(i),
                        ParameterOrValue = false,
                        Value = Value,
                        Color = color

                    });

                    if (i == 12)
                    {
                        i = 1;
                        mesFin = CurrentMotnh;
                    } else
                        i++;
                }



            }

            this.Items = list;
            this.ItemJson = JsonConvert.SerializeObject(list.Select(a => a.Value));
        }

        public ReportParametersVM(bool MonthYear, int EndMonth)
        {


            List<ReportParametersItemsVM> list = new List<ReportParametersItemsVM>();
            Random r = new Random();



            int color = 0;

            if (MonthYear)
            {
                for (int i = 1; i < 13; i++)
                {


                    int Value = r.Next(50, 100);

                    if (Value < 80)
                        color = 3;
                    else if (Value > 80 && Value < 90)
                        color = 2;
                    else
                        color = 1;

                    list.Add(new ReportParametersItemsVM()
                    {
                        ReportParameterId = this.Id,
                        Month = i,
                        MonthName = GetNameMonth(i),
                        ParameterOrValue = false,
                        Value = Value,
                        Color = color

                    });
                }
            }
            else
            {

                int CurrentMotnh = EndMonth;// DateTime.Now.Month;
                int mesFin = 12;
                int i = CurrentMotnh + 1;

                while (i < mesFin + 1)
                {


                    int Value = r.Next(50, 100);


                    if (Value < 80)
                        color = 3;
                    else if (Value > 80 && Value < 90)
                        color = 2;
                    else
                        color = 1;


                    list.Add(new ReportParametersItemsVM()
                    {
                        ReportParameterId = this.Id,
                        Month = i,
                        MonthName = GetNameMonth(i),
                        ParameterOrValue = false,
                        Value = Value,
                        Color = color

                    });
                    if (i == 12)
                    {
                        i = 1;
                        mesFin = CurrentMotnh;
                    }
                    else
                        i++;

                }



            }

            this.Items = list;
            this.ItemJson = JsonConvert.SerializeObject(list.Select(a => a.Value));
        }

        public string GetNameMonth(int NumberMonth)
        {

            switch (NumberMonth)
            {
                case 1:
                    return Resource.January;

                case 2:
                    return Resource.February;
                case 3:
                    return Resource.March;
                case 4:
                    return Resource.April;

                case 5:
                    return Resource.May;

                case 6:
                    return Resource.June;

                case 7:
                    return Resource.July; ;

                case 8:
                    return Resource.August;

                case 9:
                    return Resource.September;

                case 10:
                    return Resource.October;

                case 11:
                    return Resource.November;

                case 12:
                    return Resource.December;
                default:
                    return "";




            }
        }
        public ReportParametersVM() { }

    }
}



