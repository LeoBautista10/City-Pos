using ITNS.ERP.Services.ETL.DatabaseConfig;
using ITNS.ERP.Services.ReportsServices;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.ETL
{
    public interface ITestConnectionService
    {
        void Test();
    }


    public class TestConnectionService : DataWorker, ITestConnectionService
    {

        private readonly IReportService _ReportService;
        public TestConnectionService(IReportService ReportService)
        {
            _ReportService = ReportService;
        }

        public void Test()
        {
            using (IDbConnection connection = database.CreateOpenConnection())
            {
                using (IDbCommand command = database.CreateCommand("select*From Test_ETL", connection))
                {
                    using (IDataReader reader = command.ExecuteReader())
                    {
                        Console.WriteLine("Hola");
                    }
                }
            }
        }
    }
}
