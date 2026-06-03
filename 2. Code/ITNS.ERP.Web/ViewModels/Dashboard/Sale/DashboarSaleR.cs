using ITNS.ERP.Web.Helpers;
using ITNS.ERP.Web.ViewModels.Finance;
using ITNS.ERP.Web.ViewModels.Invoice.Reports;
using ITNS.ERP.Web.ViewModels.Sales.Reports;
using System;
using System.Collections.Generic;
using System.Linq; 
using System.Web.Script.Serialization;

namespace ITNS.ERP.Web.ViewModels.Dashboard.Sale
{
    public class DashboarSaleR
    {
        public DashboarSaleR()
        {
            this.SellerResult = new List<Sale.SellerResult>(); 
            this.SellerInResultChart = new ResultChart(); 
            this.ClientResult = new List<Sale.ClientResult>();
        }

        public decimal AnualTotalQuantity { get; set; }
        public decimal LastQuantityPaid { get; set; }
        public decimal ActualQuantityPaid { get; set; }
        public decimal ActualSaleMounthQuantity { get; set; }

        public decimal AnualTotal { get; set; }
        public decimal AnualPaid { get; set; }
        public decimal AnualPaidPercentage { get; set; }

        public decimal LastMounth { get; set; }
        public decimal LastMounthSub { get; set; }
        public decimal LastMounthIVA { get; set; }
        public decimal LastPaid { get; set; }
        public decimal LastPaidPercentage { get; set; }
        public decimal ActualMounth { get; set; }
        public decimal ActualMounthSub { get; set; }
        public decimal ActualMounthIVA { get; set; }
        public decimal ActualPaid { get; set; }
        public decimal ActualPaidPercentage { get; set; }
        public decimal InvoiceTotal { get; set; }

        public decimal ActualSaleMounth { get; set; }
        public int ActualCountMounth { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public DateTime StartLM { get; set; }

        public string StartMName { get; set; }
        public string EndMName { get; set; }
        public string StartLMMName { get; set; }

        public decimal Invoice { get; set; }
        public decimal CreditNote { get; set; }
        public decimal InvoiceCancel { get; set; }

        public List<SellerResult> SellerResult { get; set; }
        public List<ClientResult> ClientResult { get; set; }
        public List<ClientResult> NewClientResult { get; set; }
        public List<ArticleResult> ArticleResult { get; set; }
        public ResultChart SellerInResultChart { get; set; }


        public decimal UnitCost { get; set; }
        public decimal Utility { get; set; }
        public decimal PU_MXN { get; set; }
        public decimal UtilityPercentage { get; set; }


        public decimal Last_UnitCost { get; set; }
        public decimal Last_Utility { get; set; }
        public decimal Last_PU_MXN { get; set; }
        public decimal Last_UtilityPercentage { get; set; }


        public decimal DirectSale { get; set; }
        public decimal DirectSalePercentage { get; set; }
        public decimal DirectSaleCost { get; set; } 
        public decimal DirectSaleUtility { get; set; }
        public decimal DirectSaleUtilityPercentage { get; set; }


        public decimal DistributionSale { get; set; }
        public decimal DistributionSalePercentage { get; set; }
        public decimal DistributionSaleCost { get; set; }
        public decimal DistributionSaleUtility { get; set; }
        public decimal DistributionSaleUtilityPercentage { get; set; }

        public decimal ActCantObjetive { get; set; }
        public decimal ActPercentageCal { get; set; }
        public decimal? ActPercentageCompleted { get; set; }
        public decimal LastCantObjetive { get; set; }
        public decimal LastPercentageCal { get; set; }
        public decimal? LastPercentageCompleted { get; set; }
        public int? Color { get; set; }

        public DashboarSaleR(List<InvoiceReportVM> result,  DateTime Start, DateTime End, DateTime StartLM, List<InvoiceReportVM>LasMounthTotal, string PathFiles, List<CXCVM> ResultSales, List<InvoiceReportVM> ResultPaid)
        {
            #region Inicialización
            this.SellerResult = new List<Sale.SellerResult>(); 
            this.SellerInResultChart = new ResultChart();
            this.ClientResult = new List<Sale.ClientResult>();
            this.NewClientResult = new List<Sale.ClientResult>();
            this.ArticleResult = new List<Sale.ArticleResult>();
            JavaScriptSerializer js = new JavaScriptSerializer();
            #endregion

            List<int> Invoice = new List<int>();
            Invoice.Add(1);
            Invoice.Add(4);
            Invoice.Add(5);

            List<int> NC = new List<int>();
            NC.Add(2);
            NC.Add(3);

            this.ActualMounth = result.Sum(s => s.Total-s.IVA_MX);
            this.ActualMounthSub = result.Sum(s => s.Subtotal_MX);
            this.ActualMounthIVA = result.Sum(s => s.IVA_MX);

            this.LastMounth = LasMounthTotal.Sum(s => s.Total - s.IVA_MX);
            this.LastMounthSub = LasMounthTotal.Sum(s => s.Subtotal_MX);
            this.LastMounthIVA = LasMounthTotal.Sum(s => s.IVA_MX);


            this.ActualSaleMounth = ResultSales.Sum(s => s.Total);
            this.ActualCountMounth = ResultSales.Count();

            this.InvoiceTotal = result.Count();
              

            #region Fechas
            this.End = End;
            this.Start = Start;
            this.StartLM = StartLM;

            this.StartMName = ConstName.GetMount(this.Start.Month);
            this.EndMName = ConstName.GetMount(this.End.Month);
            this.StartLMMName = ConstName.GetMount(this.StartLM.Month);
            #endregion
             
            #region Vendedor
            List<string> Sellers = result.Select(s => s.Seller).Distinct().ToList();
            List<int> Clients = result.Select(s => s.CustomerId).Distinct().ToList();

            Sellers.AddRange(ResultSales.Select(s => s.Seller).Distinct().ToList());

            foreach (var S in Sellers.Distinct())
            {
                if (S == "Leonardo Orellana")
                    Console.WriteLine("xx");

                SellerResult Seller = new Sale.SellerResult();
                if (result.Any(w => w.Seller == S))
                {
                    var salebySeller = result.Where(w => w.Seller == S).ToList();
                    Seller.SAmount = salebySeller.Sum(s => s.Total - s.IVA_MX);
                    Seller.SCode = result.Where(w => w.Seller == S).FirstOrDefault().SellerId.ToString();
                    Seller.SName = result.Where(w => w.Seller == S).FirstOrDefault().Seller;
                    Seller.SImg = result.Where(w => w.Seller == S).FirstOrDefault().SellerImagen;
                    Seller.SPercentage = (Seller.SAmount * 100) / (this.ActualMounth == 0 ? 1 : this.ActualMounth);
                    Seller.SInvoiceNumber = result.Where(w => w.Seller == S).Count();
                    Seller.SInvoicePercentage = (Seller.SInvoiceNumber * 100) / (this.InvoiceTotal == 0 ? 1 : this.InvoiceTotal);
                    Seller.SClientNumber = result.Where(s => s.NewClient && s.Seller== S).Select(s => s.Customer).Distinct().Count();
                    decimal S_Utility = result.Where(w => w.Seller == S).Sum(s => s.Utility.Value);
                    decimal S_PUMXN = result.Where(w => w.Seller == S).Sum(s => s.PU_MXN);
                    Seller.SUtility = (S_Utility * 100) / (S_PUMXN == 0 ? 1 : S_PUMXN);
                }
                else
                if (ResultSales.Any(w => w.Seller == S))
                {
                    Seller.SCode = ResultSales.Where(w => w.Seller == S).FirstOrDefault().SellerId.ToString();
                    Seller.SName = ResultSales.Where(w => w.Seller == S).FirstOrDefault().Seller;
                }
                if (ResultPaid.Any(w => w.Seller == S))
                {
                    Seller.PaidPending = ResultPaid.Where(w => w.Seller == S).Sum(s => s.ToPay);
                }

                if (Seller.SImg != null)
                {
                    Seller.SImg = Utilities.ConvertImageToBase64(PathFiles + "Admin/UserImagen/" + Seller.SImg);
                }

                #region LastMount 
                Seller.SLastAmount = LasMounthTotal.Where(w => w.Seller == S).Sum(s => s.Total - s.IVA_MX);
                Seller.SLastPercentage = (Seller.SLastAmount * 100) / (this.LastMounth == 0 ? 1 : this.LastMounth);

                decimal LS_Utility = LasMounthTotal.Where(w => w.Seller == S).Sum(s => s.Utility.Value);
                decimal LS_PUMXN = LasMounthTotal.Where(w => w.Seller == S).Sum(s => s.PU_MXN); 
                Seller.SLastUtility = (LS_Utility * 100) / (LS_PUMXN==0?1:LS_PUMXN); 
                #endregion

                #region Pending
                Seller.SalePending = ResultSales.Where(w => w.Seller == S).Sum(s => s.SubTotal);
                Seller.SalePercentagePending = (Seller.SalePending * 100) / (this.ActualSaleMounth == 0 ? 1 : this.ActualSaleMounth);
                #endregion
                SellerResult.Add(Seller);
            }
            #endregion

            #region Cliente 
            List<int> Clientes = result.OrderByDescending(o => (o.Total - o.ToPay)).Select(s => s.CustomerId).Distinct().ToList();

            foreach (var S in Clientes)
            {
                ClientResult Client = new Sale.ClientResult();
                Client.CInvoiceAmount = result.Where(w => w.CustomerId == S).Sum(s => s.Subtotal_MX);
                Client.CPercentage = (Client.CInvoiceAmount * 100) / (this.ActualMounth == 0 ? 1 : this.ActualMounth);
                Client.CCode = result.Where(w => w.CustomerId == S).FirstOrDefault().CustomerId.ToString();
                Client.CName = result.Where(w => w.CustomerId == S).FirstOrDefault().Customer;
                if (Client.CName == "20138 | ALIANZA CARNICA SA DE CV")
                Client.CName = result.Where(w => w.CustomerId == S).FirstOrDefault().Customer;
                Client.CInvoiceNumber = result.Where(w => w.CustomerId == S).Count();
                Client.CInvoicePercentage = (Client.CInvoiceNumber * 100) / (this.InvoiceTotal == 0 ? 1 : this.InvoiceTotal);
                decimal S_Utility = result.Where(w => w.CustomerId == S).Sum(s => s.Utility.Value);
                Client.CCostFinal = result.Where(w => w.CustomerId == S).Sum(s => s.UnitCost);
                Client.CPUMXN = result.Where(w => w.CustomerId == S).Sum(s => s.PU_MXN);
                Client.CUtility = S_Utility;
                if(Client.CPUMXN!=0)
                Client.CUtilityPercentage = (S_Utility * 100) / (Client.CPUMXN == 0 ? 1 : Client.CPUMXN);
                if (S_Utility < 0 && Client.CUtilityPercentage > 0)
                    Client.CUtilityPercentage= Client.CUtilityPercentage * -1;

                ClientResult.Add(Client);
            }

            List<int> NewClientes = result.Where(s => s.NewClient).Select(s => s.CustomerId).Distinct().ToList();

            foreach (var S in NewClientes)
            {
                ClientResult Client = new Sale.ClientResult();
                Client.CInvoiceAmount = result.Where(w => w.CustomerId == S && w.NewClient).Sum(s => s.Subtotal_MX); 
                Client.CCode = result.Where(w => w.CustomerId == S).FirstOrDefault().CustomerId.ToString();
                Client.CName = result.Where(w => w.CustomerId == S).FirstOrDefault().Customer;
                Client.CInvoiceNumber = result.Where(w => w.CustomerId == S && w.NewClient).Count();
                foreach (var Ss in result.Where(w => w.CustomerId == S && w.NewClient).Select(s=> s.Seller).Distinct())
                {
                    Client.Sellers += Ss+ " | ";
                }
                NewClientResult.Add(Client);
            }

            foreach (var w in SellerResult.OrderByDescending(o => o.SAmount))
            {
                decimal total = w.SInvoiceNumber;
                decimal totalInv = w.SAmount; 
                if (total != 0)
                {
                    SellerInResultChart.lable.Add(w.SCode);
                    SellerInResultChart.data.Add(decimal.Round(total, 2));
                    SellerInResultChart.data2.Add(decimal.Round(totalInv, 2));
                }
            } 
            SellerInResultChart.labelJson = js.Serialize(SellerInResultChart.lable);
            SellerInResultChart.dataJson = js.Serialize(SellerInResultChart.data);
            SellerInResultChart.data2Json = js.Serialize(SellerInResultChart.data2); 
            #endregion

            #region Facturas
            this.Invoice = result.Where(w => Invoice.Contains(w.TypeInvoiceId)).Count(); 
            this.CreditNote = result.Where(w => NC.Contains(w.TypeInvoiceId)).Count();
            #endregion

            #region Margen 
            this.UnitCost = result.Sum(s => s.UnitCost);
            this.Utility = result.Sum(s => s.Utility.Value);
            this.PU_MXN = result.Sum(s => s.PU_MXN);
            if(this.PU_MXN!=0)
            this.UtilityPercentage = (Utility * 100) / PU_MXN;


            this.Last_UnitCost = LasMounthTotal.Sum(s => s.UnitCost);
            this.Last_Utility = LasMounthTotal.Sum(s => s.Utility.Value);
            this.Last_PU_MXN = LasMounthTotal.Sum(s => s.PU_MXN);
            this.Last_UtilityPercentage = (Last_Utility * 100) / (Last_PU_MXN==0?1:Last_PU_MXN);

            List<CommitionItemVM> Margen = new List<CommitionItemVM>();
            if(result.Any(a=> a.Margen!=null))
            Margen = result.SelectMany(s => s.Margen).ToList();

            List<string> Article = Margen.Select(s => s.ArticleCode).Distinct().ToList();

            foreach (var S in Article)
            {
                ArticleResult Articleitem = new Sale.ArticleResult(); 
                Articleitem.CCode = Margen.Where(w => w.ArticleCode == S).FirstOrDefault().ArticleCode.ToString();
                Articleitem.CName = Margen.Where(w => w.ArticleCode == S).FirstOrDefault().ArticleName; 
                decimal S_Utility = Margen.Where(w => w.ArticleCode == S).Sum(s => s.Utility);
                Articleitem.CCostFinal = Margen.Where(w => w.ArticleCode == S).Sum(s => s.CostFinal);
                Articleitem.CPUMXN = Margen.Where(w => w.ArticleCode == S).Sum(s => s.TotalMXN);
                Articleitem.CUtility = S_Utility;
                if (Articleitem.CPUMXN != 0)
                    Articleitem.CUtilityPercentage = (S_Utility * 100) / (Articleitem.CPUMXN == 0 ? 1 : Articleitem.CPUMXN);
                if (S_Utility < 0 && Articleitem.CUtilityPercentage>0)
                    Articleitem.CUtilityPercentage = Articleitem.CUtilityPercentage * -1;

                ArticleResult.Add(Articleitem);
            }
            #endregion

            #region DirectSale
            this.DirectSale = result.Where(w=> w.Direct_POR>=95).Sum(s => s.Total - s.IVA_MX);
            this.DirectSalePercentage = (DirectSale * 100) / (this.ActualMounth <= 0 ? 1 : this.ActualMounth); 
            this.DirectSaleCost = result.Where(w => w.Direct_POR >= 95).Sum(s => s.UnitCost); 
            this.DirectSaleUtility = this.DirectSale - this.DirectSaleCost;
            this.DirectSaleUtilityPercentage = (DirectSaleUtility * 100) / (this.DirectSale <= 0 ? 1 : this.DirectSale);

            this.DistributionSale = result.Where(w => w.Direct_POR < 95).Sum(s => s.Total - s.IVA_MX);
            this.DistributionSalePercentage = (DistributionSale *100)/(this.ActualMounth<=0?1: this.ActualMounth);
            this.DistributionSaleCost = result.Where(w => w.Direct_POR < 95).Sum(s => s.UnitCost);
            this.DistributionSaleUtility = this.DistributionSale - this.DistributionSaleCost;
            this.DistributionSaleUtilityPercentage = (DistributionSaleUtility * 100) / (this.DistributionSale <= 0 ? 1 : this.DistributionSale);
            #endregion
        }

        public DashboarSaleR(List<InvoiceReportVM> result, DateTime Start, DateTime End, DateTime StartLM, List<InvoiceReportVM> LasMounthTotal, string PathFiles, List<CXCVM> ResultSales, List<InvoiceReportVM> ResultPaid, bool USD)
        {
            #region Inicialización
            this.SellerResult = new List<Sale.SellerResult>();
            this.SellerInResultChart = new ResultChart();
            this.ClientResult = new List<Sale.ClientResult>();
            this.NewClientResult = new List<Sale.ClientResult>();
            this.ArticleResult = new List<Sale.ArticleResult>();
            JavaScriptSerializer js = new JavaScriptSerializer();
            #endregion

            List<int> Invoice = new List<int>();
            Invoice.Add(1);
            Invoice.Add(4);
            Invoice.Add(5);

            List<int> NC = new List<int>();
            NC.Add(2);
            NC.Add(3);

            this.ActualMounth = result.Sum(s => s.Total);
            this.ActualMounthSub = result.Sum(s => s.Subtotal_MX);
            this.ActualMounthIVA = result.Sum(s => s.IVA);

            this.LastMounth = LasMounthTotal.Sum(s => s.Total);
            this.LastMounthSub = LasMounthTotal.Sum(s => s.Subtotal_MX);
            this.LastMounthIVA = LasMounthTotal.Sum(s => s.IVA);


            this.ActualSaleMounth = ResultSales.Sum(s => s.Total);
            this.ActualCountMounth = ResultSales.Count();

            this.InvoiceTotal = result.Count();


            #region Fechas
            this.End = End;
            this.Start = Start;
            this.StartLM = StartLM;

            this.StartMName = ConstName.GetMount(this.Start.Month);
            this.EndMName = ConstName.GetMount(this.End.Month);
            this.StartLMMName = ConstName.GetMount(this.StartLM.Month);
            #endregion

            #region Vendedor
            List<string> Sellers = result.Select(s => s.Seller).Distinct().ToList();
            List<int> Clients = result.Select(s => s.CustomerId).Distinct().ToList();

            Sellers.AddRange(ResultSales.Select(s => s.Seller).Distinct().ToList());

            foreach (var S in Sellers.Distinct())
            { 

                SellerResult Seller = new Sale.SellerResult();
                if (result.Any(w => w.Seller == S))
                {
                    var salebySeller = result.Where(w => w.Seller == S).ToList();
                    Seller.SAmount = salebySeller.Sum(s => s.Total - s.IVA_MX);
                    Seller.SCode = result.Where(w => w.Seller == S).FirstOrDefault().SellerId.ToString();
                    Seller.SName = result.Where(w => w.Seller == S).FirstOrDefault().Seller;
                    Seller.SImg = result.Where(w => w.Seller == S).FirstOrDefault().SellerImagen;
                    Seller.SPercentage = (Seller.SAmount * 100) / (this.ActualMounth == 0 ? 1 : this.ActualMounth);
                    Seller.SInvoiceNumber = result.Where(w => w.Seller == S).Count();
                    Seller.SInvoicePercentage = (Seller.SInvoiceNumber * 100) / (this.InvoiceTotal == 0 ? 1 : this.InvoiceTotal);
                    Seller.SClientNumber = result.Where(s => s.NewClient && s.Seller == S).Select(s => s.Customer).Distinct().Count();
                    decimal S_Utility = result.Where(w => w.Seller == S).Sum(s => s.Utility.Value);
                    decimal S_PUMXN = result.Where(w => w.Seller == S).Sum(s => s.PU_MXN);
                    Seller.SUtility = (S_Utility * 100) / (S_PUMXN == 0 ? 1 : S_PUMXN);
                }
                else
                if (ResultSales.Any(w => w.Seller == S))
                {
                    Seller.SCode = ResultSales.Where(w => w.Seller == S).FirstOrDefault().SellerId.ToString();
                    Seller.SName = ResultSales.Where(w => w.Seller == S).FirstOrDefault().Seller;
                }
                if (ResultPaid.Any(w => w.Seller == S))
                {
                    Seller.PaidPending = ResultPaid.Where(w => w.Seller == S).Sum(s => s.ToPay);
                }

                if (Seller.SImg != null)
                {
                    Seller.SImg = Utilities.ConvertImageToBase64(PathFiles + "Admin/UserImagen/" + Seller.SImg);
                }

                #region LastMount 
                Seller.SLastAmount = LasMounthTotal.Where(w => w.Seller == S).Sum(s => s.Total - s.IVA_MX);
                Seller.SLastPercentage = (Seller.SLastAmount * 100) / (this.LastMounth == 0 ? 1 : this.LastMounth);

                decimal LS_Utility = LasMounthTotal.Where(w => w.Seller == S).Sum(s => s.Utility.Value);
                decimal LS_PUMXN = LasMounthTotal.Where(w => w.Seller == S).Sum(s => s.PU_MXN);
                Seller.SLastUtility = (LS_Utility * 100) / (LS_PUMXN == 0 ? 1 : LS_PUMXN);
                #endregion

                #region Pending
                Seller.SalePending = ResultSales.Where(w => w.Seller == S).Sum(s => s.SubTotal);
                Seller.SalePercentagePending = (Seller.SalePending * 100) / (this.ActualSaleMounth == 0 ? 1 : this.ActualSaleMounth);
                #endregion
                SellerResult.Add(Seller);
            }
            #endregion

            #region Cliente 
            List<int> Clientes = result.OrderByDescending(o => (o.Total - o.ToPay)).Select(s => s.CustomerId).Distinct().ToList();

            foreach (var S in Clientes)
            {
                ClientResult Client = new Sale.ClientResult();
                Client.CInvoiceAmount = result.Where(w => w.CustomerId == S).Sum(s => s.Subtotal_MX);
                Client.CPercentage = (Client.CInvoiceAmount * 100) / (this.ActualMounth == 0 ? 1 : this.ActualMounth);
                Client.CCode = result.Where(w => w.CustomerId == S).FirstOrDefault().CustomerId.ToString();
                Client.CName = result.Where(w => w.CustomerId == S).FirstOrDefault().Customer;
                if (Client.CName == "20138 | ALIANZA CARNICA SA DE CV")
                    Client.CName = result.Where(w => w.CustomerId == S).FirstOrDefault().Customer;
                Client.CInvoiceNumber = result.Where(w => w.CustomerId == S).Count();
                Client.CInvoicePercentage = (Client.CInvoiceNumber * 100) / (this.InvoiceTotal == 0 ? 1 : this.InvoiceTotal);
                decimal S_Utility = result.Where(w => w.CustomerId == S).Sum(s => s.Utility.Value);
                Client.CCostFinal = result.Where(w => w.CustomerId == S).Sum(s => s.UnitCost);
                Client.CPUMXN = result.Where(w => w.CustomerId == S).Sum(s => s.PU_MXN);
                Client.CUtility = S_Utility;
                if (Client.CPUMXN != 0)
                    Client.CUtilityPercentage = (S_Utility * 100) / (Client.CPUMXN == 0 ? 1 : Client.CPUMXN);
                if (S_Utility < 0 && Client.CUtilityPercentage > 0)
                    Client.CUtilityPercentage = Client.CUtilityPercentage * -1;

                ClientResult.Add(Client);
            }

            List<int> NewClientes = result.Where(s => s.NewClient).Select(s => s.CustomerId).Distinct().ToList();

            foreach (var S in NewClientes)
            {
                ClientResult Client = new Sale.ClientResult();
                Client.CInvoiceAmount = result.Where(w => w.CustomerId == S && w.NewClient).Sum(s => s.Subtotal_MX);
                Client.CCode = result.Where(w => w.CustomerId == S).FirstOrDefault().CustomerId.ToString();
                Client.CName = result.Where(w => w.CustomerId == S).FirstOrDefault().Customer;
                Client.CInvoiceNumber = result.Where(w => w.CustomerId == S && w.NewClient).Count();
                foreach (var Ss in result.Where(w => w.CustomerId == S && w.NewClient).Select(s => s.Seller).Distinct())
                {
                    Client.Sellers += Ss + " | ";
                }
                NewClientResult.Add(Client);
            }

            foreach (var w in SellerResult.OrderByDescending(o => o.SAmount))
            {
                decimal total = w.SInvoiceNumber;
                decimal totalInv = w.SAmount;
                if (total != 0)
                {
                    SellerInResultChart.lable.Add(w.SCode);
                    SellerInResultChart.data.Add(decimal.Round(total, 2));
                    SellerInResultChart.data2.Add(decimal.Round(totalInv, 2));
                }
            }
            SellerInResultChart.labelJson = js.Serialize(SellerInResultChart.lable);
            SellerInResultChart.dataJson = js.Serialize(SellerInResultChart.data);
            SellerInResultChart.data2Json = js.Serialize(SellerInResultChart.data2);
            #endregion

            #region Facturas
            this.Invoice = result.Where(w => Invoice.Contains(w.TypeInvoiceId)).Count();
            this.CreditNote = result.Where(w => NC.Contains(w.TypeInvoiceId)).Count();
            #endregion

            #region Margen 
            this.UnitCost = result.Sum(s => s.UnitCost);
            this.Utility = result.Sum(s => s.Utility.Value);
            this.PU_MXN = result.Sum(s => s.PU_MXN);
            if (this.PU_MXN != 0)
                this.UtilityPercentage = (Utility * 100) / PU_MXN;


            this.Last_UnitCost = LasMounthTotal.Sum(s => s.UnitCost);
            this.Last_Utility = LasMounthTotal.Sum(s => s.Utility.Value);
            this.Last_PU_MXN = LasMounthTotal.Sum(s => s.PU_MXN);
            this.Last_UtilityPercentage = (Last_Utility * 100) / (Last_PU_MXN == 0 ? 1 : Last_PU_MXN);

            List<CommitionItemVM> Margen = new List<CommitionItemVM>();
            if (result.Any(a => a.Margen != null))
                Margen = result.SelectMany(s => s.Margen).ToList();

            List<string> Article = Margen.Select(s => s.ArticleCode).Distinct().ToList();

            foreach (var S in Article)
            {
                ArticleResult Articleitem = new Sale.ArticleResult();
                Articleitem.CCode = Margen.Where(w => w.ArticleCode == S).FirstOrDefault().ArticleCode.ToString();
                Articleitem.CName = Margen.Where(w => w.ArticleCode == S).FirstOrDefault().ArticleName;
                decimal S_Utility = Margen.Where(w => w.ArticleCode == S).Sum(s => s.Utility);
                Articleitem.CCostFinal = Margen.Where(w => w.ArticleCode == S).Sum(s => s.CostFinal);
                Articleitem.CPUMXN = Margen.Where(w => w.ArticleCode == S).Sum(s => s.TotalMXN);
                Articleitem.CUtility = S_Utility;
                if (Articleitem.CPUMXN != 0)
                    Articleitem.CUtilityPercentage = (S_Utility * 100) / (Articleitem.CPUMXN == 0 ? 1 : Articleitem.CPUMXN);
                if (S_Utility < 0 && Articleitem.CUtilityPercentage > 0)
                    Articleitem.CUtilityPercentage = Articleitem.CUtilityPercentage * -1;

                ArticleResult.Add(Articleitem);
            }
            #endregion

            #region DirectSale
            this.DirectSale = result.Where(w => w.Direct_POR >= 95).Sum(s => s.Total - s.IVA_MX);
            this.DirectSalePercentage = (DirectSale * 100) / (this.ActualMounth <= 0 ? 1 : this.ActualMounth);
            this.DirectSaleCost = result.Where(w => w.Direct_POR >= 95).Sum(s => s.UnitCost);
            this.DirectSaleUtility = this.DirectSale - this.DirectSaleCost;
            this.DirectSaleUtilityPercentage = (DirectSaleUtility * 100) / (this.DirectSale <= 0 ? 1 : this.DirectSale);

            this.DistributionSale = result.Where(w => w.Direct_POR < 95).Sum(s => s.Total - s.IVA_MX);
            this.DistributionSalePercentage = (DistributionSale * 100) / (this.ActualMounth <= 0 ? 1 : this.ActualMounth);
            this.DistributionSaleCost = result.Where(w => w.Direct_POR < 95).Sum(s => s.UnitCost);
            this.DistributionSaleUtility = this.DistributionSale - this.DistributionSaleCost;
            this.DistributionSaleUtilityPercentage = (DistributionSaleUtility * 100) / (this.DistributionSale <= 0 ? 1 : this.DistributionSale);
            #endregion
        }
    }

    public class SellerResult
    {
        public SellerResult()
        { }

        public string SCode { get; set; }
        public string SName { get; set; }
        public string SImg { get; set; }

        #region Sale
        public decimal SAmount { get; set; }  
        public decimal SPercentage { get; set; }
        public decimal SUtility { get; set; }
        #endregion

        #region Sale
        public decimal SLastAmount { get; set; }
        public decimal SLastPercentage { get; set; }
        public decimal SLastUtility { get; set; }
        #endregion

        #region Pending
        public decimal SalePending { get; set; }
        public decimal SalePercentagePending { get; set; }
        public decimal PaidPending { get; set; }
        #endregion

        public decimal SInvoiceNumber { get; set; }
        public decimal SInvoicePercentage { get; set; }
        public decimal SClientNumber { get; set; }
    }

    public class ResultChart
    {
        public ResultChart()
        {
            lable = new List<string>();
            data = new List<decimal>();
            data2 = new List<decimal>();
            data3 = new List<decimal>();
        }

        public List<string> lable { get; set; }
        public List<decimal> data { get; set; }
        public List<decimal> data2 { get; set; }
        public List<decimal> data3 { get; set; }
        public string labelJson { get; set; }
        public string dataJson { get; set; }
        public string data2Json { get; set; }
        public string data3Json { get; set; }
    }

    public class ClientResult
    {
        public ClientResult()
        { }

        public string CCode { get; set; }
        public string CName { get; set; }
        public string Sellers { get; set; }
        public decimal CInvoiceAmount { get; set; }
        public decimal CPercentage { get; set; }
        public decimal CInvoiceNumber { get; set; }
        public decimal CInvoicePercentage { get; set; }

        public decimal CCostFinal { get; set; }
        public decimal CPUMXN { get; set; }

        public decimal CUtilityPercentage { get; set; }
        public decimal CUtility { get; set; }

    }


    public class ArticleResult
    {
        public ArticleResult()
        { }

        public string CCode { get; set; }
        public string CName { get; set; } 

        public decimal CCostFinal { get; set; }
        public decimal CPUMXN { get; set; }

        public decimal CUtilityPercentage { get; set; }
        public decimal CUtility { get; set; }

    }

    public class DashboarSaleDetail
    {
        public DashboarSaleDetail() 
        {
            this.ResultActualMounth = new List<InvoiceReportVM>();
            this.ResultLasMounth = new List<InvoiceReportVM>();
            this.ResultSales = new List<CXCVM>();
            this.ResultPaid = new List<InvoiceReportVM>();
        }

        public List<InvoiceReportVM> ResultActualMounth { get; set; }
        public List<InvoiceReportVM> ResultLasMounth { get; set; }
        public List<CXCVM> ResultSales { get; set; }
        public List<InvoiceReportVM> ResultPaid { get; set; }
    }

}