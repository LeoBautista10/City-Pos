using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Model.System.enums;
using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.Identity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Controllers
{
    [Authorize]
    [AjaxAuthorize]
    [CustomActionFilter]
    public class BaseController : Controller
    {
        protected readonly IUnitOfWork _unitOfWork;

        public BaseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public int CurrentUserId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetUserId());
                return -1;
            }
        } 
        
        public bool CurrentUserShowCosts
        {
            get
            {
                if (User != null)
                    return bool.Parse(User.Identity.GetUserShowCost());

                return false;
            }
        }

        public string CurrentUserFullName
        {
            get
            {
                if (User != null)
                    return this.User.Identity.GetFullName();
                return string.Empty;
            }
        }
        public int CurrentUserWarehouseId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetUserWareHouseId());
                return -1;
            }
        }
        public int CurrentCompanyId
        {
            get
            {
                if (User != null)
                    return int.Parse(User.Identity.GetCompanyId());
                return -1;
            }
        } 
        public string CurrentPathFiles
        {
            get
            {
                if (User != null)
                    return User.Identity.GetPathFiles();
                return "";
            }
        }

        public Model.System.enums.CfdiVersion CurrentCfdiVersion
        {
            get
            {
                if (User != null)
                {
                    Model.System.enums.CfdiVersion currentVersion =
                        (Model.System.enums.CfdiVersion)
                        Enum.Parse(typeof(Model.System.enums.CfdiVersion), User.Identity.GetCfdiVersion());

                    return currentVersion;

                   
                }
            
                return Model.System.enums.CfdiVersion.cfdi_33;
            }
        }
        public int NoWeek (DateTime Date )
        {
            int week = CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            if (week == 53)
                week = 1;
            return week; // CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        }
        public int NoWeek2(DateTime Date)
        {
            int week = CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
            if (week == 52)
                week = 1;
            return week; // CultureInfo.CurrentUICulture.Calendar.GetWeekOfYear(Date, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
        } 
        public bool CurrentAppPruduction
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["ProjectInProduction"] ?? "false";

                return bool.Parse(result);
            }
        }
        public string CurrentPortalPURL
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["PortalPURL"];

                return result;
            }
        }
        public string CurrentPortalPDic
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["PortalPDic"];

                return result;
            }
        }
        public bool CurrentConsultaCFDIService
        {
            get
            {
                var appSettings = ConfigurationManager.AppSettings;
                string result = appSettings["ConsultaCFDIService"];

                return Convert.ToBoolean(result);
            }
        }
        public int CurrentUserPlazaId
        {
            get
            {
                if (User != null && !string.IsNullOrEmpty(User.Identity.GetPlazaId()))
                    return int.Parse(User.Identity.GetPlazaId());

                return -1;
            }
        }
        public int CurrentUserZoneId
        {
            get
            {
                if (User != null && !string.IsNullOrEmpty(User.Identity.GetZoneId()))
                    return int.Parse(User.Identity.GetZoneId());

                return -1;
            }
        }
        public ActionResult SaveLogDowload(string title)
        {
            string Log = ViewBag.CompanyRFC + " ; " + ViewBag.FullUserName + " ; " + CurrentUserId + " ; " + DateTime.Now
                + "; Descargar ; " + title + " ; ";
            Utilities.SaveLogger(Log, CurrentPathFiles + "/" + CurrentCompanyId + "/Bitacora/");
            return Json("");
        } 
        public DateTime Date_Now(string Zone)
        {
            return (Zone=="" || Zone==null) ? DateTime.Now: System.TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById(Zone));
        } 
        public List<SelectListItem> GetTimeZone()
        {
            return TimeZoneInfo.GetSystemTimeZones().Select(s => new SelectListItem { Value = s.Id, Text = s.DisplayName }).ToList();
        }


        public bool CurrentZeroRate
        {
            get
            {
                if (User != null )
                    return Convert.ToBoolean(User.Identity.GetZeroRateId());

                return false;
            }
        }

        public Languages CurrentLaguage
        {

            get
            {
                Languages _CurrentLaguage = Languages.esp_mx;

                HttpCookie CookieLanguage = HttpContext.Request.Cookies["Language"];
                if(CookieLanguage==null || CookieLanguage.Value==null)
                    return _CurrentLaguage;

                string CookieLanguageValue = CookieLanguage.Value;

                foreach (Languages language in Enum.GetValues(typeof(Languages)))
                {
                    if (string.Equals(language.GetDisplayName(), CookieLanguageValue, StringComparison.OrdinalIgnoreCase))
                    {
                        _CurrentLaguage = language;
                        break;
                    }
                }
                
                

               

                return _CurrentLaguage;
            }

        }

        public string CurrentFormatDate
        {
            get
            {
                if (User != null && User.Identity!=null&&!string.IsNullOrEmpty(User.Identity.GetFormatDate()))
                    return User.Identity.GetFormatDate();

                return "yyyy-MM-dd";
            }
        }

    }
}