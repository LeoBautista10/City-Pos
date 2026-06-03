using ITNS.ERP.Localization;
using ITNS.ERP.Web.ViewModels.Catalog;
using ITNS.ERP.Web.ViewModels.Sales.POS;
using ITNS.ERP.Web.ViewModels.Sales.POSReports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ITNS.ERP.Web.Helpers.DownloadReports.Sales
{
    public static class POSReports
    {

        public static byte[] GetExcelItems(List<Model.SA_POSItems> Items, List<Model.RetailPaymentMethod> payMethods, string RFC)
        {

       

            DataTable DT = new DataTable();
            DT.Columns.Add("Codigo", typeof(string));
            DT.Columns.Add("Sucursal", typeof(string));
            DT.Columns.Add("Ticket", typeof(string));
            DT.Columns.Add("Referencia", typeof(string));
            DT.Columns.Add("Estatus", typeof(string));
            DT.Columns.Add("Codigo Artículo", typeof(string));
            DT.Columns.Add("Artículo", typeof(string));
            DT.Columns.Add("Descripcíón", typeof(string));
            DT.Columns.Add("Artículo con Descripcíón", typeof(string));
            DT.Columns.Add("Proveedor", typeof(string));
            DT.Columns.Add("SKU", typeof(string));
            DT.Columns.Add("Plan", typeof(string));
            DT.Columns.Add("Código Autorización", typeof(string));
            DT.Columns.Add("Serie", typeof(string));
           
            DT.Columns.Add("Marca", typeof(string));
            DT.Columns.Add("Modelo", typeof(string));
            DT.Columns.Add("Memoria RAM", typeof(string));
            DT.Columns.Add("Memoria ROM", typeof(string));

            DT.Columns.Add("Division", typeof(string));
            DT.Columns.Add("Zona", typeof(string));
            DT.Columns.Add("Plaza", typeof(string));
            DT.Columns.Add("Estado", typeof(string));
            DT.Columns.Add("Ciudad", typeof(string));
            DT.Columns.Add("Grupo 1", typeof(string));
            DT.Columns.Add("Grupo 2", typeof(string));
            DT.Columns.Add("Grupo 3", typeof(string));
            DT.Columns.Add("Tipo Venta", typeof(string));
            DT.Columns.Add("Fecha de creación", typeof(DateTime));
            DT.Columns.Add("Vendedor", typeof(string));
            DT.Columns.Add("Cliente", typeof(string));
            DT.Columns.Add("Prospectador", typeof(string));
            DT.Columns.Add("Cantidad", typeof(decimal));
            DT.Columns.Add("Precios", typeof(decimal));
            DT.Columns.Add("Costo Unitario", typeof(decimal));
            DT.Columns.Add("IVA", typeof(decimal));
            DT.Columns.Add("Total", typeof(decimal));
            DT.Columns.Add("Folio Corte Caja", typeof(string));
            DT.Columns.Add("Fecha Corte Caja", typeof(string));
          



            foreach (var payMethod in payMethods)
            {
                DT.Columns.Add(payMethod.Name.ToUpper(), typeof(decimal));
            }
            DT.Columns.Add("Factura", typeof(string));
            DT.Columns.Add("Folio Factura", typeof(string));
            DT.Columns.Add("Regalo", typeof(string));
            DT.Columns.Add("Comentario", typeof(string));
            DT.Columns.Add("TAG", typeof(string));
            DT.Columns.Add("TPV", typeof(string));
            if (RFC == "RIGR880531N59")
            {
                DT.Columns.Add("Motivo", typeof(string));
                DT.Columns.Add("Beneficiario", typeof(string));
            }

           
            string Folio = "";

            Items.ForEach(item =>
            {
                POSReportItemsVM Arti = new POSReportItemsVM(item);

                var paymentAmounts = payMethods.ToDictionary(
                    payMethod => payMethod.Code,
                    payMethod =>
                    {
                        if (Folio != Arti.Folio)
                        {
                            var pagos = Arti.Lst_PaymentMethods
                                     .Where(p => p.Cat_RetailPaymentMethod_Code == payMethod.Code);

                            return pagos.Any() ? pagos.Sum(s => s.Amount) : 0m;
                        }
                        else
                        {
                            return 0m;
                        }
                    }
                    );
                Folio = Arti.Folio;
                var row = DT.NewRow();
              
                row["Codigo"] = Arti.CodeBranch;
                row["Sucursal"] = Arti.BranchOffice;
                row["Ticket"] = Arti.Folio;
                row["Referencia"] = Arti.SA_POS_OriginFolio;
                row["Estatus"] = Arti.StatusName;
                row["Codigo Artículo"] = Arti.CodeItem;
                row["Artículo"] = Arti.NameItem;
                row["Descripcíón"] = Arti.Description;
                row["Artículo con Descripcíón"] = Arti.IsItSellingTelephoneRecharges
                                                ? Arti.ItemDescription
                                                : (Arti.TypePos==1?  Arti.ItemDescriptionAnalisis + "/" + item.PhoneNumber: Arti.ItemDescription);
                row["Proveedor"] = Arti.Provider;
                row["SKU"] = Arti.Sku;
                row["Plan"] = Arti.Plan;
                row["Código Autorización"] = Arti.Autthorization;
                row["Serie"] = Arti.Serie;
               
                row["Marca"] = Arti.Brand;
                row["Modelo"] = Arti.Model;

                row["Memoria RAM"] = Arti.Cl4;
                row["Memoria ROM"] = Arti.Cl5;

                row["Division"] = Arti.Division;
                row["Zona"] = Arti.Zona;
                row["Plaza"] = Arti.Plaza;
                row["Estado"] = Arti.Estado;
                row["Ciudad"] = Arti.Ciudad;
                row["Grupo 1"] = Arti.Group;
                row["Grupo 2"] = Arti.Group2;
                row["Grupo 3"] = Arti.Group3;
                row["Tipo Venta"] = Arti.RetailTypeSale;
                row["Fecha de creación"] = Arti.CreatedDate;
                row["Vendedor"] = Arti.CreatedUserName;
                row["Cliente"] = Arti.Cat_Customer;
                row["Prospectador"] = Arti.Prospectador;
                row["Cantidad"] = Arti.TypeSaleReturn? Arti.Quantity*-1: Arti.Quantity;
                row["Precios"] = Arti.Price;
                row["Costo Unitario"] = Arti.Cost;
                row["IVA"] = Arti.IVA;
                row["Total"] = Arti.TypeSaleReturn ? Arti.Total * -1 : Arti.Total;
                row["Folio Corte Caja"] = Arti.FolioCut;
                row["Fecha Corte Caja"] = Arti.DateCut;
               




                foreach (var payMethod in payMethods)
                {
                    row[payMethod.Name.ToUpper()] = paymentAmounts[payMethod.Code];
                }
                
                row["Factura"] = Arti.RequireInvoice == true ? "SI" : "NO";
                row["Folio Factura"] = Arti.InvoiceFolioString;
                row["Regalo"] = Arti.Gift == true ? "SI" : "NO";
                row["Comentario"] = Arti.PosComments;
                row["TAG"] = Arti.Tag;
                row["TPV"] = Arti.TPV;

                if (RFC == "RIGR880531N59")
                {
                    row["Motivo"] = Arti.ReasonCancelation;
                    row["Beneficiario"] = Arti.Prospectador;
                }

                DT.Rows.Add(row);
            });

            string FileName = "Analisis de Ventas";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }


        public static byte[] GetExcelItemsByBranchSale(List<PosBranchSaleVM> Items)
        {
         
            DataTable dt = new DataTable();

            dt.Columns.Add("Codigo Artículo", typeof(string));
            dt.Columns.Add("Artículo", typeof(string));
            dt.Columns.Add("Descripcion", typeof(string));
            dt.Columns.Add("Artículo Descripcion", typeof(string));
            dt.Columns.Add("Total Venta", typeof(decimal));

            
            var uniqueBranches = Items.Select(i => i.Branch).Distinct().ToList();
            foreach (var branch in uniqueBranches)
            {
                dt.Columns.Add($"Venta ({branch})", typeof(decimal));
                dt.Columns.Add($"Stock ({branch})", typeof(decimal));
            }

     
            var uniqueArticles = Items.Select(i => i.Artcile).Distinct().ToList();
            foreach (var article in uniqueArticles)
            {
        
                DataRow row = dt.NewRow();
                var Item = Items.First(i => i.Artcile == article);

                row["Codigo Artículo"] = Item.CodeArtcile;
                row["Artículo"] = Item.NameArtcile;
                row["Descripcion"] = Item.Descrption;
                row["Artículo Descripcion"] = Item.DescriptionArticlePOS;
                row["Total Venta"] = Items.Where(i => i.Artcile == article).Sum(i => i.SaleCount);

                foreach (var branch in uniqueBranches)
                {
                    var branchItem = Items.SingleOrDefault(i => i.Artcile == article && i.Branch == branch);
                    row[$"Venta ({branch})"] = branchItem?.SaleCount ?? 0;
                    row[$"Stock ({branch})"] = branchItem?.StockCount ?? 0;
                }

                dt.Rows.Add(row);
            }

            DataRow totalRow = dt.NewRow();
            totalRow["Artículo"] = "Total";
            totalRow["Total Venta"] = Items.Sum(i => i.SaleCount);

            foreach (var branch in uniqueBranches)
            {
                totalRow[$"Venta ({branch})"] = Items.Where(i => i.Branch == branch).Sum(i => i.SaleCount);
                totalRow[$"Stock ({branch})"] = Items.Where(i => i.Branch == branch).Sum(i => i.StockCount);
            }

            dt.Rows.Add(totalRow);

          
            string fileName = "Venta por Cantidad";
            return Utilities.DataTableToExcel(dt, fileName, true);

        }


        public static byte[] GetExcelItemsPOSbyPaymethod(List<Model.SA_POS> Items, List<Model.RetailPaymentMethod> payMethods)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add("Ticket", typeof(string));
            DT.Columns.Add(Resource.Status, typeof(string));
            DT.Columns.Add(Resource.TypeSale, typeof(string));
            DT.Columns.Add(Resource.Reference, typeof(string));
            DT.Columns.Add(Resource.Customer, typeof(string));
            DT.Columns.Add(Resource.Date, typeof(DateTime));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add(Resource.Code, typeof(string));
            DT.Columns.Add(Resource.BranchOffice, typeof(string));
            DT.Columns.Add(Resource.Division, typeof(string));
            DT.Columns.Add(Resource.Zone, typeof(string));
            DT.Columns.Add(Resource.Plaza, typeof(string));
            DT.Columns.Add(Resource.State, typeof(string));
            DT.Columns.Add(Resource.City, typeof(string));
            DT.Columns.Add(Resource.Quantity, typeof(int));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(Resource.Invoice, typeof(string));

           
            foreach (var payMethod in payMethods)
            {
                DT.Columns.Add(payMethod.Name.ToUpper(), typeof(decimal));
            }

            Items.ForEach(item =>
            {
                POSReportVM Arti = new POSReportVM(item);

           
                var paymentAmounts = payMethods.ToDictionary(
                    payMethod => payMethod.Code,
                    payMethod => Arti.Lst_PaymentMethods.FirstOrDefault(p => p.Cat_RetailPaymentMethod_Code == payMethod.Code)?.Amount ?? 0
                );

               
                var row = DT.NewRow();
                row["Ticket"] = Arti.Folio;
                row[Resource.Status] = Arti.StatusName;
                row[Resource.TypeSale] = Arti.RetailTypeSale;
                row[Resource.Reference] = Arti.SA_POS_OriginFolio;
                row[Resource.Customer] = Arti.Cat_Customer;
                row[Resource.Date] = Arti.CreatedDate;
                row[Resource.Seller] = Arti.CreatedUserName;
                row[Resource.Code] = Arti.BranchCode;
                row[Resource.BranchOffice] = Arti.BranchOffice;
                row[Resource.Division] = Arti.Division;
                row[Resource.Zone] = Arti.Zona;
                row[Resource.Plaza] = Arti.Plaza;
                row[Resource.State] = Arti.Estado;
                row[Resource.City] = Arti.Ciudad;
                row[Resource.Quantity] = Arti.QuantityItems;
                row[Resource.Total] = Arti.POSSwapVM != null ? Arti.Lst_PaymentMethods.Sum(a => a.AmountMXN) : Arti.Total;
                row[Resource.Invoice] = Arti.RequireInvoice ? Resource.Yes : Resource.No;

                
                foreach (var payMethod in payMethods)
                {
                    row[payMethod.Name.ToUpper()] = paymentAmounts[payMethod.Code];
                }

                DT.Rows.Add(row);
            });

            string FileName = "Ventas con método de pago";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }



        public static byte[] GetExcelPOSIncomeExpenseReport(List<Model.SA_POSItems> Items, List<Model.CFDI_InvoiceItem> InvItems)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add(Resource.BranchOffice, typeof(string));
            DT.Columns.Add(Resource.Division, typeof(string));
            DT.Columns.Add(Resource.Zone, typeof(string));
            DT.Columns.Add(Resource.Plaza, typeof(string));
            DT.Columns.Add(Resource.State, typeof(string));
            DT.Columns.Add(Resource.City, typeof(string));
            DT.Columns.Add("Ticket", typeof(string)); 
            DT.Columns.Add(Resource.Status, typeof(string));
            DT.Columns.Add(Resource.Article, typeof(string));
            DT.Columns.Add(Resource.Serie, typeof(string));
            DT.Columns.Add(Resource.Quantity, typeof(string));
            DT.Columns.Add(Resource.Brand, typeof(string));
            DT.Columns.Add(Resource.Model, typeof(string));
            DT.Columns.Add(Resource.Group +" 1", typeof(string));
            DT.Columns.Add(Resource.Group + " 2", typeof(string));
            DT.Columns.Add(Resource.Group + " 3", typeof(string));
            DT.Columns.Add(Resource.TypeSale, typeof(string));
            DT.Columns.Add(Resource.Prices, typeof(decimal));
            DT.Columns.Add("IVA", typeof(decimal));
            DT.Columns.Add(Resource.Subtotal, typeof(decimal));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(Resource.UnitCost + " " + Resource.Purchase, typeof(decimal));
            DT.Columns.Add(Resource.Total +" "+Resource.Cost+" "+ Resource.Purchase, typeof(decimal));
            DT.Columns.Add(Resource.AverageCost, typeof(decimal));
            DT.Columns.Add(Resource.Total + " " + Resource.AverageCost, typeof(decimal));


            Items.ForEach(item =>
            {
                POSReportItemsVM Arti = new POSReportItemsVM(item,true); 

                var row = DT.NewRow();
                row[Resource.BranchOffice] = Arti.BranchOffice;
                row[Resource.Division] = Arti.Division;
                row[Resource.Zone] = Arti.Zona;
                row[Resource.Plaza] = Arti.Plaza;
                row[Resource.State] = Arti.Estado;
                row[Resource.City] = Arti.Ciudad;
                row["Ticket"] = Arti.Folio;
                row[Resource.Status] = Arti.StatusName;
                row[Resource.Article] = Arti.ItemDescription;
                row[Resource.Serie] = Arti.Serie;
                row[Resource.Quantity] = Arti.Quantity;
                row[Resource.Brand] = Arti.Brand + "";
                row[Resource.Model] = Arti.Model+"";
                row[Resource.Group + " 1"] = Arti.Group;
                row[Resource.Group + " 2"] = Arti.Group2;
                row[Resource.Group + " 3"] = Arti.Group3;
                row[Resource.TypeSale] = Arti.RetailTypeSale;
                row[Resource.Prices] = Arti.Price;
                row["IVA"] = Arti.IVA;
                row[Resource.Subtotal] = Arti.Subtotal;
                row[Resource.Total] = Arti.Total;
                row[Resource.UnitCost + " " + Resource.Purchase] = Arti.Cost;
                row[Resource.Total + " " + Resource.Cost + " " + Resource.Purchase] = Arti.TotalCost;
                row[Resource.AverageCost] = Arti.AverageCost;
                row[Resource.Total + " " + Resource.AverageCost] = Arti.TotalAverageCost;



                DT.Rows.Add(row);
            });

            InvItems.ForEach(itemf =>
            {
                POSReportItemsVM Arti = new POSReportItemsVM(itemf,true);

                var row = DT.NewRow();
                row[Resource.BranchOffice] = Arti.BranchOffice;
                row[Resource.Division] = Arti.Division;
                row[Resource.Zone] = Arti.Zona;
                row[Resource.Plaza] = Arti.Plaza;
                row[Resource.State] = Arti.Estado;
                row[Resource.City] = Arti.Ciudad;
                row["Ticket"] = Arti.Folio;
                row[Resource.Status] = Arti.StatusName;
                row[Resource.Article] = Arti.ItemDescription;
                row[Resource.Serie] = Arti.Serie;
                row[Resource.Quantity] = Arti.Quantity;
                row[Resource.Brand] = Arti.Brand + "";
                row[Resource.Model] = Arti.Model + "";
                row[Resource.Group + " 1"] = Arti.Group;
                row[Resource.Group + " 2"] = Arti.Group2;
                row[Resource.Group + " 3"] = Arti.Group3;
                row[Resource.TypeSale] = Arti.RetailTypeSale;
                row[Resource.Prices] = Arti.Price;
                row["IVA"] = Arti.IVA;
                row[Resource.Subtotal] = Arti.Subtotal;
                row[Resource.Total] = Arti.Total;
                row[Resource.UnitCost + " " + Resource.Purchase] = Arti.Cost;
                row[Resource.Total + " " + Resource.Cost + " " + Resource.Purchase] = Arti.TotalCost;
                row[Resource.AverageCost] = Arti.AverageCost;
                row[Resource.Total + " " + Resource.AverageCost] = Arti.TotalAverageCost;  
                DT.Rows.Add(row);
            });

            string FileName = "Ventas con método de pago";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }


        public static byte[] GetExcelPOSByTag(List<POSByTagVM> Items)
        {
            DataTable DT = new DataTable();
            DT.Columns.Add(Resource.TypeSale, typeof(string));
            DT.Columns.Add("TAG", typeof(string));
            DT.Columns.Add(Resource.Date+" "+ Resource.Sale, typeof(string));
            DT.Columns.Add(Resource.Name, typeof(string));
            DT.Columns.Add(Resource.CellPhone, typeof(string));
            DT.Columns.Add(Resource.Email, typeof(string));
            DT.Columns.Add("Ticket", typeof(string));
            DT.Columns.Add(Resource.BranchOffice, typeof(string));
            DT.Columns.Add(Resource.Division, typeof(string));
            DT.Columns.Add(Resource.Zone, typeof(string));
            DT.Columns.Add(Resource.Plaza, typeof(string));
            DT.Columns.Add(Resource.Seller, typeof(string));
            DT.Columns.Add(Resource.Order, typeof(string));
            DT.Columns.Add(Resource.Total, typeof(decimal));
            DT.Columns.Add(Resource.Hitch, typeof(decimal));
            DT.Columns.Add(Resource.Weekly, typeof(decimal));
            DT.Columns.Add(Resource.Week, typeof(int));
            DT.Columns.Add(string.Format("{0} {1}", Resource.Date, Resource.Final), typeof(string));
            DT.Columns.Add(Resource.IMEI, typeof(string));
            DT.Columns.Add(Resource.AnnualOrdinaryInterest, typeof(decimal));
            DT.Columns.Add(Resource.CreditAmount, typeof(decimal));
            DT.Columns.Add(string.Format("{0} {1}", Resource.TotalTo, Resource.Pay2), typeof(decimal));


            Items.ForEach(item =>
            {
                var row = DT.NewRow();
                row[Resource.TypeSale] = item.TypeSale;
                row["TAG"] = item.Tag;
                row[Resource.Date + " " + Resource.Sale] = item.Date;
                row[Resource.Name] = item.Name;
                row[Resource.CellPhone] = item.CellPhone;
                row[Resource.Email] = item.Email;
                row["Ticket"] = item.Ticket;
                row[Resource.BranchOffice] = item.BranchOffice;
                row[Resource.Division] = item.Division;
                row[Resource.Zone] = item.Zone;
                row[Resource.Plaza] = item.Plaza;
                row[Resource.Seller] = item.Seller;
                row[Resource.Order] = item.Order;
                row[Resource.Total] = item.Total;
                row[Resource.Hitch] = item.Hitch;
                row[Resource.Weekly] = item.Weekly;
                row[Resource.Week] = item.Week;
                row[Resource.Date + " " + Resource.Final] = item.DateFinal;
                row[Resource.IMEI] = item.IMEI;
                row[Resource.AnnualOrdinaryInterest] = item.OrdinaryFixedAnnualRate??0;
                row[Resource.CreditAmount] = item.CreaditAmount ?? 0;
                row[string.Format("{0} {1}", Resource.TotalTo, Resource.Pay2)] = item.TotalAmaountToPay ?? 0;

                DT.Rows.Add(row);

                if (item.SA_POSMonthlyPayment != null)
                {  
                    foreach (var pay in item.SA_POSMonthlyPayment)
                    {

                        var rowP = DT.NewRow();
                        rowP[Resource.TypeSale] = pay.TypeSale;
                        rowP["TAG"] = pay.Tag;
                        rowP[Resource.Date + " " + Resource.Sale] = pay.Date;
                        rowP[Resource.Name] = " ";
                        rowP[Resource.CellPhone] = pay.CellPhone;
                        rowP[Resource.Email] = pay.Email;
                        rowP["Ticket"] = pay.Ticket;
                        rowP[Resource.BranchOffice] = pay.BranchOffice;
                        rowP[Resource.Division] = pay.Division;
                        rowP[Resource.Zone] = pay.Zone;
                        rowP[Resource.Plaza] = pay.Plaza;
                        rowP[Resource.Seller] = pay.Seller;
                        rowP[Resource.Order] = pay.Order;
                        rowP[Resource.Total] = pay.Total;
                        rowP[Resource.Hitch] = pay.Hitch;
                        rowP[Resource.Weekly] = pay.Weekly;
                        rowP[Resource.Week] = pay.Week;
                        rowP[Resource.Date + " " + Resource.Final] = pay.DateFinal;
                        rowP[Resource.IMEI] = pay.IMEI;
                        row[Resource.AnnualOrdinaryInterest] = pay.OrdinaryFixedAnnualRate ?? 0;
                        row[Resource.CreditAmount] = pay.CreaditAmount ?? 0;
                        row[string.Format("{0} {1}", Resource.TotalTo, Resource.Pay2)] = pay.TotalAmaountToPay ?? 0;


                        DT.Rows.Add(rowP);
                    }
                }
            });
             

            string FileName = "POS Reporte PayJoy con Venta PJ TAG Pagos PJ semanales";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }

        public static byte[] GetExcelPOSBySoriana(List<Model.SA_POS> Items, List<Model.RetailPaymentMethod> payMethods, string RFC)
        {



            DataTable DT = new DataTable();
            DT.Columns.Add("SORIANA", typeof(string));
            DT.Columns.Add("Fecha", typeof(DateTime));
            DT.Columns.Add("Referencia", typeof(string));
            DT.Columns.Add("Marca", typeof(string));
            DT.Columns.Add("Modelo", typeof(string));
            DT.Columns.Add("Cantidad", typeof(decimal));
            DT.Columns.Add("Precio", typeof(decimal));
            DT.Columns.Add("Comision", typeof(decimal));
            DT.Columns.Add("Pago Monto", typeof(decimal));
            DT.Columns.Add("Sucursal", typeof(string));
            //string Folio = "";

            Items.ForEach(item =>
            {
                POSBySorianaVM Arti = new POSBySorianaVM(item);

                //Folio = Arti.Folio;
                var row = DT.NewRow();

                row["SORIANA"] = Arti.BranchSoriana;
                row["Fecha"] = Arti.CreatedDate;
                row["Referencia"] = Arti.Reference;
                row["Marca"] = Arti.Brand;
                row["Modelo"] = Arti.Model;
                row["Cantidad"] = ((bool)Arti.TypeSaleItsAReturn ? Arti.QuantityItems * -1 : Arti.QuantityItems);
                row["Precio"] = ((bool)Arti.TypeSaleItsAReturn ? Arti.Total * -1 : Arti.Total);
                row["Comision"] = 0;
                row["Pago Monto"] = Arti.Lst_PaymentMethods
                                    .Where(x => x.ItsClubPago)
                                    .Select(x => x.Amount)
                                    .FirstOrDefault();
                row["Sucursal"] = $"{Arti.CodeBranch} | {Arti.BranchOffice}";







                DT.Rows.Add(row);
            });

            string FileName = "Reporte Soriana";
            return Utilities.DataTableToExcel(DT, FileName, true);
        }


    }
}