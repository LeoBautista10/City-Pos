
using ITNS.ERP.Data;
using ITNS.ERP.Model;
using ITNS.ERP.Services;
using ITNS.ERP.Synchronizer.Notification.Entities;
using ITNS.ERP.Synchronizer.Notification.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace ITNS.ERP.Synchronizer.Notification
{
    class Notification
    {
        #region Synchronizer

        public bool SendMail(List<VMInvoice> Result, int CompanyId)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("CustumerCXC");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                { 
                    var Role = _context.UserRole.Where(s => s.Role.Name == "Notificar_CXC"
                        && s.User.Warehouse.Cat_CompanyId_FK == CompanyId
                       && !s.User.Locked
                       );

                    List<string> UsersToSendCC = new List<string>();
                    UsersToSendCC = Role.Select(a => a.User.Email).ToList();

                    foreach (var item in Result.Select(s=> s.CustumerEmail).Distinct())
                    {
                        List<string> to = new List<string>();
                        Data.CustumerEmail = item;
                        Data.Fecha = DateTime.Now.ToShortDateString();
                        Data.CustumerName = Result.FirstOrDefault(s => s.CustumerEmail == item).CustumerName;
                        Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>"+
                                        "<thead style = 'background-color: #333333; color: #ffffff;' > "+
                                        "<tr style = 'height: 18px;' > "+
                                        "<th style = 'width: 20%; height: 18px;' > Folio </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Fecha Compromiso </th> "+
                                        "<th style = 'width: 20%; height: 18px;' > Dias de vencimiento</th> "+
                                        "</tr> </thead><tbody>";
                        foreach (var inv in Result.Where(s => s.CustumerEmail == item).OrderBy(o => o.Day))
                        {
                            Data.TbBody += "<tr>";
                            Data.TbBody += "<td>"+inv.Folio+"</td>";
                            Data.TbBody += "<td>" + inv.Currency + "</td>";
                            Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Total) + "</td>";
                            Data.TbBody += "<td>" + inv.InvoiceDate + "</td>";
                            Data.TbBody += "<td>" + inv.PaidDate + "</td>";
                            Data.TbBody += "<td>" + inv.Day*-1 + "</td>";
                            Data.TbBody += "</tr>";


                        }
                        Data.TbBody += "</tbody></table>";
                        Data.Total = string.Format("{0:c2}", Result.Where(s => s.CustumerEmail == item).Sum(s => s.Total));

                        string body = BindDataToNotification(Data, NT.Body);
                        string subject = BindDataToNotification(Data, NT.Subject);

                        foreach (var ue in UsersToSendCC)
                        {

                            to.Add(ue);
                        }
                        //to.Add("karla.donato@lamexfoods.us");
                        //to.Add("mariana.mendez@lamexfoods.us");
                        //to.Add("jessica.felipe@lamexfoods.us");
                        //to.Add("jessica.felipe@lamexfoods.us");


                        if (Result.FirstOrDefault(s => s.CustumerEmail == item).SellerEmail != "")
                        {
                            to.Add(Result.FirstOrDefault(s => s.CustumerEmail == item).SellerEmail);
                        }

                        string[] subs = item.Split(';'); 
                        foreach (var sub in subs)
                        {
                            if (sub != "")
                            {
                                to.Add(sub);
                            }
                        }

                       SendEmailtoUsers(to, subject, body);
                    }
                }
                 
            }
            catch(Exception e) { return false; }

            return true;
        }

        public bool SendMailCXCType1(List<VMInvoice> Result, int CompanyId)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("CustumerCXC");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                {
                    var Role = _context.UserRole.Where(s => s.Role.Name == "Notificar_CXC"
                        && s.User.Warehouse.Cat_CompanyId_FK == CompanyId
                       && !s.User.Locked
                       );

                    List<string> UsersToSendCC = new List<string>();
                    UsersToSendCC = Role.Select(a => a.User.Email).ToList();

                    foreach (var item in Result.Select(s => s.CustumerName).Distinct())
                    {
                        List<string> to = new List<string>();
                        Data.CustumerEmail = Result.FirstOrDefault(s => s.CustumerName == item).CustumerEmail;
                        Data.Fecha = DateTime.Now.ToShortDateString();
                        Data.CustumerName = Result.FirstOrDefault(s => s.CustumerName == item).CustumerName;
                        Data.TbBody = "";

                        if (Result.Where(s => s.CustumerName == item).Any(a => a.Day < 0))
                        {

                            Data.TbBody += "<h5><b>Vencidas</b></h5> </br>";
                            Data.TbBody += @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                            "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                            "<tr style = 'height: 18px;' > " +
                                            "<th style = 'width: 20%; height: 18px;' > Folio </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Fecha Compromiso Cobro </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Dias de Cobro</th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Orden de compra</th> " +
                                            "</tr> </thead><tbody>";
                            foreach (var inv in Result.Where(s => s.CustumerName == item && s.Day < 0).OrderBy(o => o.Day))
                            {
                                Data.TbBody += "<tr>";
                                Data.TbBody += "<td>" + inv.Folio + "</td>";
                                Data.TbBody += "<td>" + inv.Currency + "</td>";
                                Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Total) + "</td>";
                                Data.TbBody += "<td>" + inv.InvoiceDate + "</td>";
                                Data.TbBody += "<td>" + inv.PaidDate + "</td>";
                                Data.TbBody += "<td>" + inv.Day   + "</td>";
                                Data.TbBody += "<td>" + inv.OrdenCompra + "</td>";
                                Data.TbBody += "</tr>";
                            }
                            Data.TbBody += "</tbody></table>";


                            Data.TbBody += "</br> <strong><b>TOTAL : " + string.Format("{0:c2}", Result.Where(s => s.CustumerName == item && s.Day < 0).Sum(s => s.Total)) + "</b></strong> </br>";
                           
                        }


                        if (Result.Where(s => s.CustumerName == item).Any(a => a.Day >0 && a.Day<=7))
                        {

                            Data.TbBody += "<h5><b>Proximas a vencer</b></h5> </br>";
                            Data.TbBody += @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                            "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                            "<tr style = 'height: 18px;' > " +
                                            "<th style = 'width: 20%; height: 18px;' > Folio </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Fecha Compromiso Cobro </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Dias de Cobro</th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Orden de compra</th> " +
                                            "</tr> </thead><tbody>";
                            foreach (var inv in Result.Where(s => s.CustumerName == item && (s.Day > 0 && s.Day <= 7)).OrderBy(o => o.Day))
                            {
                                Data.TbBody += "<tr>";
                                Data.TbBody += "<td>" + inv.Folio + "</td>";
                                Data.TbBody += "<td>" + inv.Currency + "</td>";
                                Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Total) + "</td>";
                                Data.TbBody += "<td>" + inv.InvoiceDate + "</td>";
                                Data.TbBody += "<td>" + inv.PaidDate + "</td>";
                                Data.TbBody += "<td>" + inv.Day   + "</td>";
                                Data.TbBody += "<td>" + inv.OrdenCompra + "</td>";
                                Data.TbBody += "</tr>";
                            }
                            Data.TbBody += "</tbody></table>";
                            Data.TbBody += "</br> <strong><b>TOTAL : " + string.Format("{0:c2}", Result.Where(s => s.CustumerName == item && (s.Day > 0 && s.Day <= 7)).Sum(s => s.Total)) + "</b></strong> </br>";
                        }


                        if (Result.Where(s => s.CustumerName == item).Any(a => a.Day > 7))
                        {

                            Data.TbBody += "<h5><b>Vigentes</b></h5> </br>";
                            Data.TbBody += @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                            "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                            "<tr style = 'height: 18px;' > " +
                                            "<th style = 'width: 20%; height: 18px;' > Folio </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Fecha Compromiso Cobro</th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Dias de Cobro</th> " +
                                            "<th style = 'width: 20%; height: 18px;' > Orden de compra</th> " +
                                            "</tr> </thead><tbody>";

                            foreach (var inv in Result.Where(s => s.CustumerName == item && s.Day > 7).OrderBy(o => o.Day))
                            {
                                Data.TbBody += "<tr>";
                                Data.TbBody += "<td>" + inv.Folio + "</td>";
                                Data.TbBody += "<td>" + inv.Currency + "</td>";
                                Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Total) + "</td>";
                                Data.TbBody += "<td>" + inv.InvoiceDate + "</td>";
                                Data.TbBody += "<td>" + inv.PaidDate + "</td>";
                                Data.TbBody += "<td>" + inv.Day  + "</td>";
                                Data.TbBody += "<td>" + inv.OrdenCompra + "</td>";
                                Data.TbBody += "</tr>";
                            }
                            Data.TbBody += "</tbody></table>";
                            Data.TbBody += "</br> <strong><b>TOTAL : " + string.Format("{0:c2}", Result.Where(s => s.CustumerName == item    && s.Day > 7).Sum(s => s.Total)) + "</b></strong> </br>";
                        }

                        Data.Total = string.Format("{0:c2}", Result.Where(s => s.CustumerName == item).Sum(s => s.Total));

                        string body =  BindDataToNotification(Data, NT.Body);
                        string subject = BindDataToNotification(Data, NT.Subject);

                        foreach (var ue in UsersToSendCC)
                        {
                            to.Add(ue);
                        }

                        //to.Add("tania.alvarez@itns.com.mx");
                        //to.Add("egalvez@irubber.com.mx"); 
                        //to.Add("arocha@rubber.com.mx");

                        if (Result.FirstOrDefault(s => s.CustumerName == item).SellerEmail != "")
                        {
                            to.Add(Result.FirstOrDefault(s => s.CustumerName == item).SellerEmail);
                        }

                        string[] subs = Data.CustumerEmail.Split(';');
                        foreach (var sub in subs)
                        {
                            if (sub != "")
                            {
                                to.Add(sub);
                            }
                        }

                        SendEmailtoUsers(to, subject, body);
                    }
                }

            }
            catch (Exception e) { return false; }

            return true;
        }

        public bool SendMailCXP(List<Provider> Result)
        {
            try
            {
                int count = 1;
                NotificationTemplate NT = GetTemplate("ComunicadoCXP");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                {

                    List<Attachment> Attachments = new List<Attachment>();
                    string FullFilePath = @"D:\ITNS\ERP\2. Code\ITNS.ERP.Synchronizer.Notification\Files\1\MailLegends\0\" + NT.SpanishLegend;
                    if (System.IO.File.Exists(FullFilePath)) 
                    Attachments.Add(new Attachment(FullFilePath, "application/pdf"));


                     FullFilePath = @"D:\ITNS\ERP\2. Code\ITNS.ERP.Synchronizer.Notification\Files\1\MailLegends\0\" + NT.EnglishLegend;
                    if (System.IO.File.Exists(FullFilePath))
                        Attachments.Add(new Attachment(FullFilePath, "application/pdf")); 
                     

                    foreach (var item in Result)
                    {

                        Console.WriteLine("Procesado:" + count + "/" + Result.Count());
                        List<string> to = new List<string>();
                        List<string> CC = new List<string>();
                        Data.CustumerEmail = item.Email;
                        Data.Fecha = DateTime.Now.ToShortDateString();
                        Data.CustumerName = item.Name;
                        Data.TbBody = "";
                        Data.Total = "";

                        string body = BindDataToNotification(Data, NT.Body);
                        string subject = BindDataToNotification(Data, NT.Subject);
                         
                        CC.Add("cxp@lamexfoods.us");
                        CC.Add("mariana.mendez@lamexfoods.us"); 

                        string[] subs = item.Email.Split(';');
                        foreach (var sub in subs)
                        {
                            if (sub != "")
                            {
                                to.Add(sub);
                            }
                        }

                        SendEmailtoUsersWithAttachment(to, subject, body,Attachments, CC);
                        count++;
                    }
                }

            }
            catch (Exception e)
            { return false; }

            return true;
        }


        public bool SendMailSeller(List<VMInvoice> Result, int CompanyId)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("CustumerCXC");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                {

                    var Role = _context.UserRole.Where(s => s.Role.Name == "Notificar_CXC_Seller"
                        && s.User.Warehouse.Cat_CompanyId_FK == CompanyId
                       && !s.User.Locked
                       );

                    List<string> UsersToSendCC = new List<string>();
                    UsersToSendCC = Role.Select(a => a.User.Email).ToList();

                    foreach (var item in Result.Where(w => w.SellerEmail != "").Select(s => s.SellerEmail).Distinct())
                    {
                        var us = _context.User.Where(s => s.Email == item).FirstOrDefault();
                        List<string> to = new List<string>();
                        Data.CustumerEmail = item;
                        Data.Fecha = DateTime.Now.ToShortDateString();
                        Data.CustumerName = us.FullName;
                        Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                        "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                        "<tr style = 'height: 18px;' > " +
                                        "<th style = 'width: 20%; height: 18px;' > Cliente </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Folio </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Moneda </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Total </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Fecha Factura </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Fecha Compromiso </th> " +
                                        "<th style = 'width: 20%; height: 18px;' > Dias de vencimiento</th> " +
                                        "</tr> </thead><tbody>";
                        foreach (var invt in Result.Where(s => s.SellerEmail == item).Select(s => s.CustumerName).Distinct())
                        {
                            foreach (var inv in Result.Where(s => s.SellerEmail == item && s.CustumerName == invt).OrderBy(o => o.Day))
                            {
                                Data.TbBody += "<tr>";
                                Data.TbBody += "<td>" + Result.Where(s => s.SellerEmail == item && s.CustumerName == invt).FirstOrDefault().CustumerName + "</td>";
                                Data.TbBody += "<td>" + inv.Folio + "</td>";
                                Data.TbBody += "<td>" + inv.Currency + "</td>";
                                Data.TbBody += "<td>" + string.Format("{0:c2}", inv.Total) + "</td>";
                                Data.TbBody += "<td>" + inv.InvoiceDate + "</td>";
                                Data.TbBody += "<td>" + inv.PaidDate + "</td>";
                                Data.TbBody += "<td>" + inv.Day * -1 + "</td>";
                                Data.TbBody += "</tr>";
                            }


                        }
                        Data.TbBody += "</tbody></table>";
                        Data.Total = string.Format("{0:c2}", Result.Where(s => s.SellerEmail == item).Sum(s => s.Total));


                        string body = BindDataToNotification(Data, NT.Body);
                        string subject = BindDataToNotification(Data, NT.Subject) + " | Vendedor";
                         
                        to.Add("janus.pereznunez@lamexfoods.us"); 
                        foreach (var ue in UsersToSendCC)
                        {
                            to.Add(ue);
                        } 

                        string[] subs = item.Split(';');
                        foreach (var sub in subs)
                        {
                            if (sub != "")
                            {
                                to.Add(sub);
                            }
                        }

                        Console.WriteLine("correo armado de " + item);
                        SendEmailtoUsers(to, subject, body);
                    }
                }

            }
            catch { return false; }

            return true;
        }

        

        public bool SendMailReception(List<VMReception> Result)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("ReceptionPending");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                {
                    //var us = _context.User.Where(s => s.Email == item).FirstOrDefault();
                    List<string> to = new List<string>();
                    Data.CustumerEmail = "";
                    Data.Fecha = DateTime.Now.ToShortDateString();
                    Data.CustumerName = "";
                    Data.TbBody = @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Orden de compra </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha requerida </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Almacen </th> " + 
                                    "</tr> </thead><tbody>";

                    foreach (var inv in Result.OrderBy(o => o.PurchaseOrderFolio))
                    {
                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.PurchaseOrderFolio + "</td>";
                        Data.TbBody += "<td>" + inv.DatePurchaseOrder.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrderRequiredDate.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + inv.Provider + "</td>";
                        Data.TbBody += "<td>" + inv.Warehouse + "</td>";
                        Data.TbBody += "</tr>";
                    }
                     
                    Data.TbBody += "</tbody></table>";
                    Data.Total = "";
                     
                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);

                    to.Add("tania.alvarez@itns.com.mx");
                    to.Add("francisco.carreon@lamexfoods.us");
                    to.Add("jorg.schmid@lamexfoods.us");

                    SendEmailtoUsers(to, subject, body);

                }

            }
            catch { return false; }

            return true;
        }

        public bool SendMailTansitoStock()
        {
            try
            {
                List<string> to = new List<string>();
                string body = "Existencia de inventario en Almacen de transito | " + DateTime.Now.ToShortDateString();
                string subject = "Existencia de inventario en Almacen de transito | "+ DateTime.Now.ToShortDateString();

                to.Add("tania.alvarez@itns.com.mx");
                to.Add("francisco.carreon@lamexfoods.us");
                to.Add("jorg.schmid@lamexfoods.us");

                SendEmailtoUsers(to, subject, body);

            }
            catch { return false; }

            return true;
        }


        public bool SendMailLogisticETD(List<Logistic> pOETD, List<Logistic> pOATD, int id)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("LogisticETD");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                { 
                    List<string> to = new List<string>();
                    Data.CustumerEmail = "";
                    Data.Fecha = DateTime.Now.ToShortDateString();
                    Data.CustumerName = "";
                    Data.TbBody = "<h5> ETD sin fecha ATD a 15 Dias de vencer </h5></br>";
                    Data.TbBody +=   @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Estatus </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Orden de compra </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ETD </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ATD </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Dias </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Total KG </th> " +
                                    "</tr> </thead><tbody>";

                    foreach (var inv in pOETD.OrderBy(o => o.PurchaseOrder.Folio))
                    {
                        DateTime fecha = inv.ETD.Value; // Ejemplo
                        DateTime hoy = DateTime.Today; // Solo fecha, sin hora

                        int diasDiferencia = (fecha - hoy).Days * -1;

                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.Logistic_Status.Name + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Folio + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Provider.Name+ "</td>";
                        Data.TbBody += "<td>" + inv.ETD.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td> </td>"; 
                        Data.TbBody += "<td>" + diasDiferencia + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:n2}", inv.PurchaseOrder.PurchaseOrderItem.Sum(s=> s.Quantity*s.UnitOfMeasureConversion.Equivalent)) + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";


                    Data.TbBody += " </br></br><h5> ATD posterior a ETD </h5></br>";
                    Data.TbBody += @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Estatus </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Orden de compra </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ETD </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ATD </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Dias </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Total KG </th> " +
                                    "</tr> </thead><tbody>";

                    foreach (var inv in pOATD.OrderBy(o => o.PurchaseOrder.Folio))
                    {
                        DateTime fecha = inv.ETD.Value; // Ejemplo
                        DateTime hoy = inv.ATD.Value; // Solo fecha, sin hora

                        int diasDiferencia = (fecha - hoy).Days *-1;

                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.Logistic_Status.Name + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Folio + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Provider.Name + "</td>";
                        Data.TbBody += "<td>" + inv.ETD.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + inv.ATD.Value.ToShortDateString() + "</td>"; 
                        Data.TbBody += "<td>" + diasDiferencia + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:n2}", inv.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity * s.UnitOfMeasureConversion.Equivalent)) + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";

                    Data.Total = "";

                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);

                    to.Add("tania.alvarez@itns.com.mx");
                    foreach (var user in _context.UserRole.Where(w => w.Role.Name == "Logistic_NOT" && w.User.Locked == false))
                    {
                        to.Add(user.User.Email);
                    }

                    SendEmailtoUsers(to, subject, body);

                }

            }
            catch { return false; }

            return true;
        }


        public bool SendMailLogisticATA(List<Logistic> pOETD, List<Logistic> pOATD, int id)
        {
            try
            {
                NotificationTemplate NT = GetTemplate("LogisticATA");
                InvoceCXCNotification Data = new InvoceCXCNotification();
                using (var _context = new ERPContext())
                {
                    List<string> to = new List<string>();
                    Data.CustumerEmail = "";
                    Data.Fecha = DateTime.Now.ToShortDateString();
                    Data.CustumerName = "";
                    Data.TbBody = "<h5> ETA sin fecha ATA a 15 Dias de vencer </h5></br>";
                    Data.TbBody += @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Estatus </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Orden de compra </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ETA </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ATA </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Dias </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Total KG </th> " +
                                    "</tr> </thead><tbody>";

                    foreach (var inv in pOETD.OrderBy(o => o.PurchaseOrder.Folio))
                    {
                        DateTime fecha = inv.ETA.Value; // Ejemplo
                        DateTime hoy = DateTime.Today; // Solo fecha, sin hora

                        int diasDiferencia = (fecha - hoy).Days * -1;

                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.Logistic_Status.Name + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Folio + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Provider.Name + "</td>";
                        Data.TbBody += "<td>" + inv.ETA.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td> </td>";
                        Data.TbBody += "<td>" + diasDiferencia + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:n2}", inv.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity * s.UnitOfMeasureConversion.Equivalent)) + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";


                    Data.TbBody += " </br></br><h5> ATA posterior a ETA </h5></br>";
                    Data.TbBody += @"<table style='border-collapse: collapse; width: 100 %; height: 18px; ' border='1'>" +
                                    "<thead style = 'background-color: #333333; color: #ffffff;' > " +
                                    "<tr style = 'height: 18px;' > " +
                                    "<th style = 'width: 20%; height: 18px;' > Estatus </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Orden de compra </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Proveedor </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ETA </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Fecha ATA </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Dias </th> " +
                                    "<th style = 'width: 20%; height: 18px;' > Total KG </th> " +
                                    "</tr> </thead><tbody>";

                    foreach (var inv in pOATD.OrderBy(o => o.PurchaseOrder.Folio))
                    {
                        DateTime fecha = inv.ETA.Value; // Ejemplo
                        DateTime hoy = inv.ATA.Value; // Solo fecha, sin hora

                        int diasDiferencia = (fecha - hoy).Days * -1;

                        Data.TbBody += "<tr>";
                        Data.TbBody += "<td>" + inv.Logistic_Status.Name + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Folio + "</td>";
                        Data.TbBody += "<td>" + inv.PurchaseOrder.Provider.Name + "</td>";
                        Data.TbBody += "<td>" + inv.ETA.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + inv.ATA.Value.ToShortDateString() + "</td>";
                        Data.TbBody += "<td>" + diasDiferencia + "</td>";
                        Data.TbBody += "<td>" + string.Format("{0:n2}", inv.PurchaseOrder.PurchaseOrderItem.Sum(s => s.Quantity * s.UnitOfMeasureConversion.Equivalent)) + "</td>";
                        Data.TbBody += "</tr>";
                    }

                    Data.TbBody += "</tbody></table>";

                    Data.Total = "";

                    string body = BindDataToNotification(Data, NT.Body);
                    string subject = BindDataToNotification(Data, NT.Subject);

                    to.Add("tania.alvarez@itns.com.mx");

                    foreach (var user in _context.UserRole.Where(w => w.Role.Name == "Logistic_NOT" && w.User.Locked == false))
                    {
                        to.Add(user.User.Email);
                    } 

                    SendEmailtoUsers(to, subject, body);

                }

            }
            catch { return false; }

            return true;
        }

        public bool SendExample()
        {
            List<string> to = new List<string>();
            to.Add("tania.alvarez@itns.com.mx");
            return SendEmailtoUsers(to, "Ejemplo subjet", "ejemplo body");
        }

    
        #endregion

        #region Private

        private string BindDataToNotification<T>(T input, string template)
        {
            var result = string.Empty;
            if (input == null || string.IsNullOrEmpty(template))
            {
                return "";
            }

            try
            {
                var members = input.GetType().GetProperties();
                result = template;

                foreach (var member in members)
                {
                    var attributes = member.GetCustomAttributes(true);
                    foreach (var attribute in attributes)
                    {
                        if (attribute is NotificationEmailFieldAttribute)
                        {
                            var value = member.GetValue(input).ToString();
                            var proprName = string.Format("[{0}]", ((NotificationEmailFieldAttribute)attribute).FieldName);

                            result = result.Replace(proprName, value);
                        }
                    }
                }
            }
            catch { return ""; }

            return result;
        }
        private NotificationTemplate GetTemplate(string TemplaName)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    return _context.NotificationTemplate.Single(a => a.TemplateName == TemplaName);
                }
            }
            catch { return null; }
        }
        private bool SendEmailtoUsers(List<string> to, string subject, string body)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    string Server = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationServer").FirstOrDefault().Value;
                    string Email = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationUser").FirstOrDefault().Value;


                    string AliasEmailSend = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationAlias").FirstOrDefault().Value;
                    string Pass = EncryptionService.Decrypt(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPassword").FirstOrDefault().Value);
                    int Port = Convert.ToInt32(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPort").FirstOrDefault().Value);
                    bool UseSSL = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationSSL").FirstOrDefault().Value);
                    bool SMTPAuthorization = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationExitSMTPAuthorization").FirstOrDefault().Value);

                    if (!SMTPAuthorization)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    }

                    var SmptClient = new SmtpClient(Server, Port)
                    {
                        EnableSsl = UseSSL
                    };

                    if (SMTPAuthorization)
                    {
                        SmptClient.UseDefaultCredentials = false;
                        SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    }
                    SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);


                    MailMessage Message = new MailMessage()
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    Message.From = new MailAddress(Email, AliasEmailSend);
                    
                    foreach (var item in to.Distinct())
                        Message.To.Add(item);
                     
                    SmptClient.Send(Message);
                    Console.WriteLine("correo enviado");
                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message); 
                return false; 
            }

            return true;
        }


        private bool SendEmailtoUsersWithAttachment(List<string> to, string subject, string body, List<Attachment> attachments, List<string> CC)
        {
            try
            {
                using (var _context = new ERPContext())
                {
                    string PatternEmail = "^([0-9a-zA-Z]([-\\.\\w]*[0-9a-zA-Z])*@([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,9})$";
                    string Server = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationServer").FirstOrDefault().Value;
                    string Email = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationUser").FirstOrDefault().Value;  
                    string AliasEmailSend = _context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationAlias").FirstOrDefault().Value;
                    string Pass = EncryptionService.Decrypt(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPassword").FirstOrDefault().Value);
                    int Port = Convert.ToInt32(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationPort").FirstOrDefault().Value);
                    bool UseSSL = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationSSL").FirstOrDefault().Value);
                    bool SMTPAuthorization = Convert.ToBoolean(_context.Parameter.Where(a => a.Category == "Notification" && a.Name == "MailNotificationExitSMTPAuthorization").FirstOrDefault().Value);

                    if (!SMTPAuthorization)
                    {
                        System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                    }
                    var SmptClient = new SmtpClient(Server, Port)
                    {
                        EnableSsl = UseSSL
                    };

                    if (SMTPAuthorization)
                    {
                        SmptClient.UseDefaultCredentials = false;
                        SmptClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                    }
                    SmptClient.Credentials = new System.Net.NetworkCredential(Email, Pass);

                    MailMessage Message = new MailMessage()
                    {
                        Subject = subject,
                        Body = body,
                        IsBodyHtml = true
                    };

                    Message.From = new MailAddress(Email, AliasEmailSend);

                    //enviar a
                    foreach (var item in to.Distinct().ToList())
                    {
                        if (!string.IsNullOrEmpty(item) && !string.IsNullOrWhiteSpace(item))
                        {
                            if (System.Text.RegularExpressions.Regex.IsMatch(item, PatternEmail))
                                Message.To.Add(item.Trim());
                        } 
                    }


                    //archivos adjuntos
                    if (attachments != null)
                    {
                        if (attachments.Count > 0)
                        {
                            foreach (var item in attachments)
                                Message.Attachments.Add(item);
                        }
                    }

                    //con copia a
                    if (CC != null)
                    {
                        if (CC.Count > 0)
                        {
                            foreach (var item in CC.Distinct().ToList())
                                if (!string.IsNullOrEmpty(item) && !string.IsNullOrWhiteSpace(item))
                                    Message.CC.Add(item.Trim());

                        }
                    }

                    SmptClient.Send(Message);
                }
            }
            catch (Exception E) { return false; }

            return true;
        }
        #endregion
    }
}
