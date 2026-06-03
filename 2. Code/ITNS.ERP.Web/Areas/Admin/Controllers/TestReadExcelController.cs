using ITNS.ERP.Controllers;
using ITNS.ERP.Data.Infrastructure;
using ITNS.ERP.Data.Repositories;
using ITNS.ERP.Model;
using ITNS.ERP.Web.Helpers;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Areas.Admin.Controllers
{
    public class TestReadExcelController : BaseController
    {

        #region Properties 
        
        private readonly IEntityBaseRepository<Warehouse> _WarehouseRepository;
        protected readonly IComboBox _IComboBox;
        protected readonly IUnitOfWork _UnitOfWork;
        #endregion

        #region Constructor 
        public TestReadExcelController(

             IEntityBaseRepository<Warehouse> WarehouseRepository
            , IComboBox IComboBox
            , IUnitOfWork unitOfWork
            )
            : base(unitOfWork)
        {

            _WarehouseRepository = WarehouseRepository;
        
            _UnitOfWork = unitOfWork;
        }
       
        #endregion
        // GET: Admin/TestReadExcel
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(HttpPostedFileBase fileToUpload)
        {

            string FileExtension = "";

            FileExtension = Path.GetExtension(fileToUpload.FileName);

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Original Nombre", typeof(string));
            dataTable.Columns.Add("Posible Nombre", typeof(string));
            dataTable.Columns.Add("Posible Codigo", typeof(string));
            dataTable.Columns.Add("Serie", typeof(string));

           
         
                XSSFWorkbook hssfwb = new XSSFWorkbook(fileToUpload.InputStream); //XSSFWorkBook will read 2007 Excel format 
                int totalSheet= hssfwb.NumberOfSheets;

            for (int i = 0; i < totalSheet; i++)
            {
               var sheet= hssfwb.GetSheetAt(i);
                string SheetName = sheet.SheetName.ToUpper();
              var PossibleWarehouse=  _WarehouseRepository.FindBy(a => sheet.SheetName.Contains(a.Name.ToUpper())).Select(a=>new { a.Code, a.Name}).FirstOrDefault();
                string PossibleWarehouseName = "", PossibleWarehouseCode="";

                if (PossibleWarehouse != null)
                {
                    PossibleWarehouseName = PossibleWarehouse.Name;
                    PossibleWarehouseCode = PossibleWarehouse.Code;
                }

                int LastRowIndex = sheet.LastRowNum + 1;
                for (int row = 0; row < LastRowIndex; row++)             
                    dataTable.Rows.Add(SheetName, PossibleWarehouseName, PossibleWarehouseCode, Utilities.ValidateTextCellNPOI(sheet.GetRow(row).GetCell(0)));
            }

            

            var fileBytes = Utilities.DataTableToExcel(dataTable, "Series", true);

            if (fileBytes == null)
                return Content("No file name provided");
            else
                return File(fileBytes, System.Net.Mime.MediaTypeNames.Application.Octet, string.Format("{0}.xlsx", "SeriesTest"));

        }
    }
}