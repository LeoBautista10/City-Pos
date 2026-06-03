using ITNS.ERP.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using ITNS.ERP.Model;
using System.Transactions;
using System.Data.Entity;
using static ITNS.ERP.Services.PolicyServices.Constantes;

namespace ITNS.ERP.Synchronizer
{
    public class PolicyCreate
    {
        Helpers _Helpers;
        ERPContext Context;
        public PolicyCreate(ERPContext Context)
        {
            this._Helpers = new Helpers(Context);
            this.Context = Context;
        }
        /// <summary>
        /// Poliza de Factura de proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy220(int Id, bool Period = false)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 220;
            int TypeAccountId = 0;
            string TypeAccountAccount = "";
            bool ND = false;

            try
            {
                var NewInvoice = Context.PPInvoice.Single(a => a.Id == Id);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "Factura Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;
                bool Gastos = false;
                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = NewInvoice.UUID == null ? "" : NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += NewInvoice.Cat_CurrencyId_FK == 1 ? "-1" : "-2";

                if (NewInvoice.Pedimento)
                {
                    PolicyTemplateCode += "P";
                }
                else
                if (NewInvoice.Provider.Account_Expense != null && NewInvoice.Complement)
                {
                    Gastos = true;
                    PolicyTemplateCode += "G";
                }

                if (NewInvoice.PPTaxs.Count() > 0)
                {
                    Ammount = Ammount - NewInvoice.PPTaxs.Where(a => a.IVA).Sum(s => s.Total) + NewInvoice.PPTaxs.Where(a => a.Retention).Sum(s => s.Total);
                }

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);


                if (!Gastos)
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);

                    int Com_AccountUSDId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                }
                else
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);
                    string ExpenseAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_Expense_Id_FK.Value);


                    int Com_AccountUSDId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);

                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }

                    int Com_AccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;

                    if (NewInvoice.Cat_TypeInvoiceId_FK != null)
                    {
                        switch (NewInvoice.Cat_TypeInvoiceId_FK.Value)
                        {
                            case 1://Producto 
                                break;
                            case 2: //Gastos de importación
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 45).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 3://Fletes con retención
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 46).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 4://Honorarios aduanales
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 47).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 5://Almacenaje
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 48).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 6://Pedimento 
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 53).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 7://Anticipo 
                                break;
                            case 8://Nota de credito 
                                break;
                            case 9://Otro 
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ExpenseAccount;
                                break;
                            case 10://Fletes sin retención 
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 49).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 11://Demoras (Estadias)
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 50).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 12://Honorarios PF
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 52).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 13://Honorarios PM
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 51).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 14://Pago de derechos y aprovechamientos
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 54).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 15://Pago de derechos y aprovechamientos Extras
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 55).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 16://Demoras en Puerto
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 56).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 17://Muestreo
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 57).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 18://Comision Bancaria  en importacion
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 58).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 19://Limpieza del Contenedor
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 59).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 20://Maniobras de Vacio
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 60).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 21://Punto de Inspeccion
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 61).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 22://Reconocimiento aduanero
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 62).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 23://Reconocimiento aduanero
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 63).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 24://Almacenaje PO
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 48).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 25://servicio de maquila
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 64).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 28://Almacenaje y Servicios  Portuarios   
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 72).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            case 29://No deducible   
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 73).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                ND = true;
                                break;
                            case 31://Servicios Intercompanias   
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 78).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 32://Servicio de custodia   
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 79).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 33://Servicios Intercompanias  105 
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 80).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 34://Servicios Intercompanias 111  
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 81).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 35://Servicios Intercompanias 107  
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 82).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;

                                break;
                            case 36://Servicios Logísticos Aduanales 107  
                                TypeAccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                                    .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 83).Cat_AccountId_FK;
                                TypeAccountAccount = _Helpers.GetAccountString(TypeAccountId);
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = TypeAccountAccount;
                                break;
                            default:
                                Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ExpenseAccount;
                                break;
                        }
                    }
                }

                foreach (var iva in NewInvoice.PPTaxs.Where(w => w.IVA && w.Tasa != 0))
                {
                    string polyceIVa = "220-IV";

                    if (iva.Tasa.ToString().Contains("16"))
                    {
                        polyceIVa += "16";
                    }
                    else
                    if (iva.Tasa.ToString().Contains("8"))
                    {
                        polyceIVa += "8";
                    }

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceIVa);
                    PolicyTemplateGP.Ammount = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        //int Com_AccountId = 0;
                        //if (NewInvoice.Third_Parties)
                        //{
                        //    if (iva.Tasa.ToString().Contains("16"))
                        //        Com_AccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                        //        .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 67).Cat_AccountId_FK;
                        //    else if (iva.Tasa.ToString().Contains("8"))
                        //        Com_AccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                        //        .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 68).Cat_AccountId_FK;

                        //    if (Com_AccountId != 0)
                        //    {
                        //        string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                        //        i.Account = ComplementAccount;
                        //    }
                        //}

                        Policy.PolicyItems.Add(i);
                    }
                    break;
                }
                foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                {
                    string polyceRet = "220-R";

                    if (iva.Tasa.ToString().Contains("106"))
                        polyceRet += "106";
                    else
                    if (iva.Tasa.ToString().Contains("10"))
                        polyceRet += "10";
                    else
                    if (iva.Tasa.ToString().Contains("4"))
                        polyceRet += "4";
                    else
                    if (iva.Tasa.ToString().Contains("125"))
                        polyceRet += "125";

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                    PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        //int Com_AccountId = 0;
                        //if (NewInvoice.Third_Parties)
                        //{
                        //    if (iva.Tasa.ToString().Contains("4"))
                        //        Com_AccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault()
                        //        .CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 69).Cat_AccountId_FK;

                        //    if (Com_AccountId != 0)
                        //    {
                        //        string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);
                        //        i.Account = ComplementAccount;
                        //    }
                        //}
                        Policy.PolicyItems.Add(i);
                    }
                }
                foreach (var item in Policy.PolicyItems)
                {
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                Policy.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
                if (Period)
                {
                    if (Policy.OriginalDate.Value.Year == (DateTime.Now.Year - 1))
                    {
                        Policy.OriginalDate = new DateTime((DateTime.Now.Year - 1), 12, 1);
                    }
                    else
                    {
                        Policy.OriginalDate = DateTime.Now;
                    }
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }

                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex)
            { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }

            return result;

        }

        /// <summary>
        /// Poliza de reclasificación de factura Proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy227(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 227;
            try
            {
                var NewInvoice = Context.PPInvoice.Single(a => a.Id == Id);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                string Concept = "Reclasificacion Factura: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;

                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;
                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString() + "-" + NewInvoice.Cat_CurrencyId_FK;


                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                Policy.OriginalDate = DateTime.Now;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                PolicyTemplate.Name = Concept;
                Policy.ExchangeRate = NewInvoice.Rate;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);

                if (NewInvoice.Provider.AccountAA.Cat_Account_ParentId_FK != null)
                {
                    //Proveedor
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountAA.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_AA_Id_FK.Value);
                    Policy.PolicyItems.Single(s => s.MovementType == 2).Account = CustummerAccount;
                }

                SyncPOL PI = Context.SyncPOL.Single(s => s.Sys_PolicyProcessTypeId_FK == 220 && s.ReferenceId == NewInvoice.Id);

                if (!PI.SyncPOLDetail.Any(a => a.DETCTACODIGO == "2011226"))
                {
                    Policy.PolicyItems.Single(s => s.MovementType == 1).Account = PI.SyncPOLDetail.Where(w => w.CargoAbono == 2).FirstOrDefault().DETCTACODIGO;
                }


                //foreach (var iva in NewInvoice.PPTaxs.Where(w => w.IVA && w.Tasa != 0))
                //{
                //    if (!PI.SyncPOLDetail.Any(a => a.DETCTACODIGO == "1080005"))
                //    {
                //        string polyceIVa = "227-IV";
                //        if (iva.Tasa.ToString().Contains("16"))
                //        {
                //            polyceIVa += "16";
                //        }
                //        else
                //        if (iva.Tasa.ToString().Contains("8"))
                //        {
                //            polyceIVa += "8";
                //        }
                //        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceIVa);
                //        PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                //        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                //        foreach (var i in Item)
                //        {
                //            Policy.PolicyItems.Add(i);
                //        }
                //    }
                //}
                //foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                //{
                //    if (!PI.SyncPOLDetail.Any(a => a.DETCTACODIGO == "2030017"))
                //    {
                //        string polyceRet = "227-R";

                //        if (iva.Tasa.ToString().Contains("4"))
                //            polyceRet += "4";

                //        PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                //        PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                //        var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                //        foreach (var i in Item)
                //        {
                //            Policy.PolicyItems.Add(i);
                //        }
                //    }

                //}


                result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);

            }
            catch (Exception ex)
            {
                result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id);
            }

            return result;
        }


        /// <summary>
        /// Poliza de NC de proveedor
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public int CreatePolicy224(int Id)
        {
            int result = 0;
            int Sys_PolicyProcessTypeId_FK = 220;
            int Sys_PolicyProcessTypeRealId_FK = 224;
            try
            {
                var NewInvoice = Context.PPInvoice.Single(a => a.Id == Id);
                if (NewInvoice == null)
                    return _Helpers.RecordNotFound(Sys_PolicyProcessTypeRealId_FK, Id);

                List<decimal> Values = new List<decimal>();

                decimal Ammount = NewInvoice.Rate * NewInvoice.Amount;
                decimal Retention = NewInvoice.Rate * NewInvoice.Retention;
                string Concept = "NC Proveedor: " + NewInvoice.InvoiceFolio + " | " + NewInvoice.ProviderName;
                bool Gastos = false;
                if (_Helpers.PolicyExists(Sys_PolicyProcessTypeRealId_FK, Id, NewInvoice.Cat_CompanyId_FK))
                    return 0;

                _Helpers._UUID = NewInvoice.UUID == null ? "" : NewInvoice.UUID;
                _Helpers._REFERENCE = NewInvoice.InvoiceFolio;

                string PolicyTemplateCode = Sys_PolicyProcessTypeId_FK.ToString();
                PolicyTemplateCode += NewInvoice.Cat_CurrencyId_FK == 1 ? "-1" : "-2";

                if (NewInvoice.Pedimento)
                {
                    PolicyTemplateCode += "P";
                }
                else
                if (NewInvoice.Provider.Account_Expense != null)
                {
                    Gastos = true;
                    PolicyTemplateCode += "G";
                }

                if (NewInvoice.PPTaxs.Count() > 0)
                {
                    Ammount = Ammount - NewInvoice.PPTaxs.Where(a => a.IVA).Sum(s => s.Total) + NewInvoice.PPTaxs.Where(a => a.Retention).Sum(s => s.Total);
                }

                Policy Policy = new Policy();
                Policy.Concept = Concept;
                Policy.PolicyType = Convert.ToInt32(AccountingPolicyType.Diario);
                Policy.RecordType = Sys_PolicyProcessTypeRealId_FK;
                Policy.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeRealId_FK;
                Policy.OriginalDate = NewInvoice.InvoiceDate;
                PolicyTemplate PolicyTemplate = _Helpers.GetPolicyTemplate(PolicyTemplateCode);
                PolicyTemplate.Ammount = Ammount;
                Policy.ExchangeRate = NewInvoice.Rate;
                PolicyTemplate.Name = Concept;
                Policy.PolicyItems = _Helpers.GetPolicyItems(PolicyTemplate, Values);
                if (!Gastos)
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);

                    int Com_AccountUSDId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);

                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }

                    Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                }
                else
                {
                    string ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.Account.Cat_Account_ParentId_FK.Value);
                    string CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountId_FK);
                    string ExpenseAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_Expense_Id_FK.Value);


                    int Com_AccountId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 6).Cat_AccountId_FK;
                    string ComplementAccount = _Helpers.GetAccountString(Com_AccountId);


                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Ammount = Ammount;
                    Policy.PolicyItems.Single(s => s.Account == ComplementAccount).Account = ExpenseAccount;

                    int Com_AccountUSDId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                    string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                    int Com_AccountEURId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 41).Cat_AccountId_FK;
                    string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);

                    if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        if (NewInvoice.Provider.Cat_AccountUSDId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountUSD.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountUSDId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        if (NewInvoice.Provider.Cat_Account_EURId_FK != null)
                        {
                            ParentAccount = _Helpers.GetAccountString(NewInvoice.Provider.AccountEUR.Cat_Account_ParentId_FK.Value);
                            CustummerAccount = _Helpers.GetAccountString(NewInvoice.Provider.Cat_Account_EURId_FK.Value);
                        }
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountUSD).Account = ComplementAccountEUR;
                        Policy.PolicyItems.Single(s => s.Account == ComplementAccountEUR).Ammount = (NewInvoice.Amount * NewInvoice.Rate) - NewInvoice.Amount;
                    }

                    if (Policy.PolicyItems.Any(a => a.Account == ParentAccount))
                    {
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Ammount = NewInvoice.Amount;
                        Policy.PolicyItems.Single(s => s.Account == ParentAccount).Account = CustummerAccount;
                    }
                }
                foreach (var iva in NewInvoice.PPTaxs.Where(w => w.IVA && w.Tasa != 0))
                {
                    string polyceIVa = "220-IV";

                    if (iva.Tasa.ToString().Contains("16"))
                        polyceIVa += "16";
                    else
                    if (iva.Tasa.ToString().Contains("8"))
                        polyceIVa += "8";

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceIVa);
                    PolicyTemplateGP.Ammount = NewInvoice.PPTaxs.Where(w => w.IVA).Sum(s => s.Total) * NewInvoice.Rate;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        Policy.PolicyItems.Add(i);
                    }
                    break;
                }
                foreach (var iva in NewInvoice.PPTaxs.Where(w => w.Retention))
                {
                    string polyceRet = "220-R";

                    if (iva.Tasa.ToString().Contains("106"))
                        polyceRet += "106";
                    else
                    if (iva.Tasa.ToString().Contains("10"))
                        polyceRet += "10";
                    else
                    if (iva.Tasa.ToString().Contains("4"))
                        polyceRet += "4";
                    else
                    if (iva.Tasa.ToString().Contains("125"))
                        polyceRet += "125";

                    PolicyTemplate PolicyTemplateGP = _Helpers.GetPolicyTemplate(polyceRet);
                    PolicyTemplateGP.Ammount = iva.Total * NewInvoice.Rate;
                    var Item = _Helpers.GetPolicyItems(PolicyTemplateGP).ToList();
                    foreach (var i in Item)
                    {
                        Policy.PolicyItems.Add(i);
                    }
                }
                foreach (var item in Policy.PolicyItems)
                {
                    item.Ammount = Math.Round(item.Ammount, 2, MidpointRounding.ToEven);
                }
                Policy.Ammount = Policy.PolicyItems.Where(w => w.MovementType == 1).Sum(s => s.Ammount);
                foreach (var item in Policy.PolicyItems)
                {
                    item.MovementType = item.MovementType == 1 ? 2 : 1;
                }

                if (NewInvoice.Cat_TypeInvoiceId_FK == 27)
                {
                    if (NewInvoice.Cat_CurrencyId_FK == 3)
                    {
                        decimal ValorOriginal = NewInvoice.Amount * NewInvoice.CN_PPInvoice.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 26).FirstOrDefault().PPInvoice.Rate;
                        decimal MontoANT = NewInvoice.Amount;
                        PolicyItem NPANT1 = Policy.PolicyItems.FirstOrDefault();
                        PolicyItem NPANT = new PolicyItem();
                        Policy.PolicyItems.Remove(NPANT1);
                        string AccountANT = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountANTEURId_FK.Value);
                        NPANT.Account = AccountANT;
                        NPANT.Ammount = MontoANT;
                        NPANT.Concept = NPANT1.Concept;
                        NPANT.MovementType = 2;
                        Policy.PolicyItems.Add(NPANT);
                        int Com_AccountEURId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 65).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        PolicyItem NPEUR = new PolicyItem();
                        NPEUR.Account = ComplementAccountEUR;
                        NPEUR.Concept = NPANT1.Concept;
                        NPEUR.Ammount = ValorOriginal - MontoANT;
                        NPEUR.MovementType = 2;
                        Policy.PolicyItems.Add(NPEUR);
                    }
                    else if (NewInvoice.Cat_CurrencyId_FK == 2)
                    {
                        decimal ValorOriginal = NewInvoice.Amount * NewInvoice.CN_PPInvoice.Where(w => w.PPInvoice.Cat_TypeInvoiceId_FK == 26).FirstOrDefault().PPInvoice.Rate;
                        decimal MontoANT = NewInvoice.Amount;
                        PolicyItem NPANT1 = Policy.PolicyItems.FirstOrDefault();
                        PolicyItem NPANT = new PolicyItem();
                        Policy.PolicyItems.Remove(NPANT1);
                        string AccountANT = _Helpers.GetAccountString(NewInvoice.Provider.Cat_AccountANTUSAId_FK.Value);
                        NPANT.Account = AccountANT;
                        NPANT.Ammount = MontoANT;
                        NPANT.Concept = NPANT1.Concept;
                        NPANT.MovementType = 2;
                        Policy.PolicyItems.Add(NPANT);
                        int Com_AccountEURId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 66).Cat_AccountId_FK;
                        string ComplementAccountEUR = _Helpers.GetAccountString(Com_AccountEURId);
                        PolicyItem NPEUR = new PolicyItem();
                        NPEUR.Account = ComplementAccountEUR;
                        NPEUR.Concept = NPANT1.Concept;
                        NPEUR.Ammount = ValorOriginal - MontoANT;
                        NPEUR.MovementType = 2;
                        Policy.PolicyItems.Add(NPEUR);

                        int Com_AccountUSDId = Context.Company.Where(s => s.Id == NewInvoice.Cat_CompanyId_FK).FirstOrDefault().CompanyGeneralAccount.SingleOrDefault(s => s.Sys_GeneralAccountId_FK == 37).Cat_AccountId_FK;
                        string ComplementAccountUSD = _Helpers.GetAccountString(Com_AccountUSDId);

                        Policy.PolicyItems.Where(w => w.Account == ComplementAccountUSD).FirstOrDefault().Ammount = ValorOriginal - MontoANT;
                    }
                }

                foreach (var item in Policy.PolicyItems)
                {
                    item.Concept = Policy.Concept;
                }

                    result = _Helpers.CreatePolicyWhitTemplate(NewInvoice.Cat_CompanyId_FK, Policy, Id);
            }
            catch (Exception ex) { result = 0; _Helpers.Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }
    }

    public class Helpers
    {
        #region propeties   
        public DateTime _PolicyDate { get; set; }

        public int _CompanyId { get; set; }
        public string _ChargeAccount { get; set; }
        public string _SubscriptionAccount { get; set; }
        public string _Concept { get; set; }
        public decimal _Ammount { get; set; }
        public int _PolicyType { get; set; }
        public string _UUID { get; set; }
        public string _REFERENCE { get; set; }
        public int _RecordType { get; set; }
        public int _ReferenceId { get; set; }
        public decimal _ExchangeRate { get; set; }
        public int _Original_Sys_PolicyProcessTypeId_FK { get; set; }

        public ERPContext _Context;
        #endregion

        #region Contructor 
        public Helpers(ERPContext Context)
        {
            _Context = Context;
        }
        #endregion

        #region Helpers

        public int NextFolio(int CompanyId)
        {
            var CurrentFolio = _Context.SyncPOL.Where(a => a.Cat_CompanyId_FK == CompanyId).Max(a => (int?)a.Folio) ?? 0;

            if (CurrentFolio == 0)
                return Convert.ToInt32(_Context.Parameter.Single(a => a.Category == "SyncPOL" && a.Name == "InitialFolio").Value.ToString().Trim());
            else
                return CurrentFolio + 1;

        }

        public List<PolicyItem> TaxItems(decimal Ammount, string Concept, string PolicyTemplateCode)
        {
            PolicyTemplate PolicyTemplate = GetPolicyTemplate(PolicyTemplateCode);
            PolicyTemplate.Ammount = Ammount;
            PolicyTemplate.Name = "IVA: " + Concept;
            return GetPolicyItems(PolicyTemplate);
        }

        #region Validaciones 

        public bool PolicyExists(int Sys_PolicyProcessTypeId_FK, int ReferenceId, int CompanyId)
        {
            bool PolicyExists = false;

            var record = _Context.SyncPOL
                .Where(a =>
                a.Sys_PolicyProcessTypeId_FK == Sys_PolicyProcessTypeId_FK
                && a.ReferenceId == ReferenceId
                && a.Cat_CompanyId_FK == CompanyId).FirstOrDefault();

            if (record != null)
                PolicyExists = true;

            if (PolicyExists)
                SaveLog(Sys_PolicyProcessTypeId_FK, "Ya existe una póliza con ReferenceId " + ReferenceId + " para el proceso " + Sys_PolicyProcessTypeId_FK + " con fecha " + record.Record_Original_Date.ToString("yyyy-MM-dd hh:mm tt"), ReferenceId);

            return PolicyExists;
        }
        public int RecordNotFound(int Sys_PolicyProcessTypeId_FK, int Id)
        {
            SaveLog(Sys_PolicyProcessTypeId_FK, "Registro no encontrado. Id: " + Id.ToString(), Id);
            return 0;
        }
        public int ZeroAmmount(int Sys_PolicyProcessTypeId_FK, int Id)
        {
            SaveLog(Sys_PolicyProcessTypeId_FK, "El valor de la póliza no puede ser 0. Id: " + Id.ToString(), Id);
            return 0;
        }
        public int UnbalancedAmmount(int Sys_PolicyProcessTypeId_FK, int Id, decimal Ammount1, decimal Ammount2)
        {
            SaveLog(Sys_PolicyProcessTypeId_FK, "Cargo " + Ammount1.ToString("C") + ", Abono " + Ammount2.ToString("C") + " no coinciden. Id: " + Id.ToString(), Id);
            return 0;
        }
        public decimal CalculateIVA(decimal Total)
        {
            return (Total / Convert.ToDecimal(1.16)) * Convert.ToDecimal(.16);
        }

        #endregion

        #region obtiene cuentas
        public string GetAccountString(int AccountId)
        {
            string result = "";
            var AccountItem = _Context.Account.Single(a => a.Id == AccountId);
            if (AccountItem != null)
                result = string.Format("{0}{1}{2}{3}"
                       , AccountItem.Position1
                       , AccountItem.Position2
                       , AccountItem.Position3
                       , AccountItem.Position4
                       );

            return result;
        }
        public string[] GetAccountsFor(int PolicyProcessId)
        {
            string[] accounts = new string[2];
            var record = _Context.PolicyProcessType.Single(a => a.Code == PolicyProcessId);
            if (record != null)
            {
                accounts[0] = GetAccountString(record.ChargeAccount);
                accounts[1] = GetAccountString(record.SubscriptionAccount);
            }
            return accounts;
        }
        public string GetParentAccountString(Account AccountItem)
        {
            if (AccountItem == null)
                return "";

            var account = AccountItem.ParentAccount;
            if (account == null)
                return "";

            return account.Position1 + AccountItem.ParentAccount.Position2 + AccountItem.ParentAccount.Position3;//  "2106000000000";            
        }
        public Account GetAccount(string Account)
        {
            try
            {
                double dAccount = Convert.ToInt64(Account);
                string mask = dAccount.ToString("0000-000-0000");
                string[] positions = mask.Split('-');
                string position1 = positions[0].ToString().Trim();
                string position2 = positions[1].ToString().Trim();
                string position3 = positions[2].ToString().Trim();

                return _Context.Account.Single(a => a.Position1 + a.Position2 + a.Position3 == Account);
            }
            catch { return null; }
        }
        #endregion

        #region Guarda error en log 

        public void Log(int PolicyProcess, Exception ex, int ReferenceId = 0)
        {
            SaveLog(PolicyProcess, ex.Message + " " + ex.InnerException + " " + ex.StackTrace, ReferenceId);
        }
        public void SaveLog(int PolicyProcess, string Error, int ReferenceId = 0)
        {
            using (TransactionScope scope = new TransactionScope())
            {
                try
                {
                    ErrorLog err = new ErrorLog
                    {
                        AppName = "ERP",
                        ControllerName = "PolicyService",
                        ProcessId = PolicyProcess,
                        ErrorDescription = Error,
                        ReferenceId = Convert.ToInt32(ReferenceId),
                        Created_Date = DateTime.Now,
                        Created_User = 1

                    };
                    _Context.ErrorLog.Add(err);
                    _Context.Commit();
                    scope.Complete();
                }
                catch { }
            }
        }
        #endregion

        #region inicialización 

        public SyncPOLDetail CreateDetail(SyncPOL e)
        {

            SyncPOLDetail detail = new SyncPOLDetail();

            detail.Sys_SyncPOLId_FK = e.Id;
            detail.Created_Date = DateTime.Now;
            detail.Created_User = 1;

            detail.IDEMPRESA = "";
            detail.NOMEMPRESA = "";

            detail.ENCIDPOLIZA = "";
            detail.ENCAJUSTE = "0";
            detail.ENCCLASE = "";
            detail.ENCCONCEPTO = "";
            detail.ENCDIARIO = "";
            detail.ENCFECHA = e.Record_Original_Date;
            detail.ENCIMPRESA = "";
            detail.ENCNUMERO = e.Folio.ToString();
            detail.ENCSISTORIGEN = "11";
            detail.ENCTIPO = "";
            detail.ENCUUID = "";
            detail.ENCUUIDADIC = "";

            detail.DETTIPOMOVTO = "";
            detail.DETCTACODIGO = "";
            detail.DETCTACODIGOCTAACUMULADA = "";

            detail.DETCTAAPLICASEGNEGOCIO = "";
            detail.DETCTADEMAYOR = "";
            detail.DETCTAAGRUPADORSAT = "000";
            detail.DETCTADIGITOAGRUPADOR = "0";
            detail.DETCTADIGITOFISCAL1 = "0";
            detail.DETCTADIGITOFISCAL2 = "0";
            detail.DETCTABAJA = "0";
            detail.DETCTAMONEDA = "1";
            detail.DETCTANOMBRE = "";
            detail.DETCTASEGMENTONEGOCIO = "0";
            detail.DETCTASISTEMAORIGEN = "11";
            detail.DETCTATIPO = "";
            detail.DETCODIGODIARIO = "";
            detail.DETCONCEPTO = "";
            detail.DETDIARIO = "0";
            detail.DETIMPORTE = 0;
            detail.DETIMPORTEME = 0;
            detail.DETREFERENCIA = "";
            detail.DETSEGMENTONEGOCIO = "";
            detail.DETUUID = "";
            detail.DETUUIDADIC = "";

            detail.EGRFOLIO = "";
            detail.EGRORIGEN = "";
            detail.EGRFECHA = "";
            detail.EGRCODIGOPERSONA = "";
            detail.EGRBENEFICIARIOPAGADOR = "";
            detail.EGRIDCUENTACHEQUES = "";
            detail.EGRCODIGOMONEDATIPOCAMBIO = "";
            detail.EGRTOTAL = 0;
            detail.EGRREFERENCIA = "";
            detail.EGREJERCICIO = "";
            detail.EGRPERIODO = "";
            detail.EGRMETODOPAGO = "";
            detail.EGRBANCODESTINO = "";
            detail.EGRCTADESTINO = "";
            detail.EGRTIPOCAMBIO = 0;

            detail.CHQFOLIO = "";
            detail.CHQFECHA = "";
            detail.CHQCODIGOPERSONA = "";
            detail.CHQBENEFICIARIOPAGADOR = "";
            detail.CHQIDCUENTACHEQUES = "";
            detail.CHQCODIGOMONEDATIPOCAMBIO = "";
            detail.CHQTOTAL = 0;
            detail.CHQREFERENCIA = "";
            detail.CHQEJERCICIO = "";
            detail.CHQPERIODO = "";
            detail.CHQTIPOCAMBIO = 0;

            detail.INGFOLIO = "";
            detail.INGORIGEN = "";
            detail.INGFECHA = "";
            detail.INGCODIGOPERSONA = "";
            detail.INGBENEFICIARIOPAGADOR = "";
            detail.INGIDCUENTACHEQUES = "";
            detail.INGCODIGOMONEDATIPOCAMBIO = "";
            detail.INGTOTAL = 0;
            detail.INGREFERENCIA = "";
            detail.INGEJERCICIO = "";
            detail.INGPERIODO = "";
            detail.INGMETODOPAGO = "";
            detail.INGBANCOORIGEN = "";
            detail.INGCTAORIGEN = "";
            detail.INGTIPOCAMBIO = 0;
            detail.INGNUMEROCHEQUE = "";

            return detail;

        }
        #endregion

        #region Plantillas 
        #region Retencion clase 2 
        public List<PolicyItem> GetPolicyItemsRetention_2(PolicyTemplate PolicyTemplate, decimal Retention)
        {
            List<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (PolicyTemplate != null)
            {
                string Concept = PolicyTemplate.Name;
                decimal Ammount = PolicyTemplate.Ammount;
                decimal Porcente = PolicyTemplate.PolicyItemTemplate.Where(w => w.Type == 1).Sum(s => s.Percent);

                int i = 0;

                foreach (var item in PolicyTemplate.PolicyItemTemplate)
                {

                    decimal thisAmmount = 0;
                    decimal percent = item.Percent;
                    int itemType = item.Type;
                    int Cat_AccountId_FK = item.Cat_AccountId_FK;

                    string AccountString = GetAccountString(Cat_AccountId_FK);
                    thisAmmount = Math.Round(Ammount, 2);
                    if (AccountString.StartsWith("2106"))
                    {
                        thisAmmount = Retention;
                    }
                    else
                    if (AccountString.StartsWith("2102"))
                    {
                        thisAmmount = Math.Round((thisAmmount * (decimal)1.16), 2) - Retention;
                    }
                    else
                    if (percent != 100)
                    {
                        if (percent < 0)
                            percent = percent * -1;

                        percent = Math.Abs(percent);

                        decimal Ammount1 = thisAmmount * (percent * Convert.ToDecimal(0.01));
                        thisAmmount = Math.Round(Ammount1, 2);
                    }
                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AccountString,
                        Concept = Concept,
                        Ammount = thisAmmount,
                        MovementType = itemType
                    });
                    i++;
                }
            }

            return PolicyItems;
        }
        #endregion
        public PolicyTemplate GetPolicyTemplate(string PolicyTemplateCode)
        {
            PolicyTemplate result = new PolicyTemplate();
            List<PolicyItemTemplate> items = new List<PolicyItemTemplate>();
            try
            {
                var PolicyTemplate = _Context.PolicyTemplate.Single(a => a.Code == PolicyTemplateCode);
                if (PolicyTemplate != null)
                {
                    result.Name = PolicyTemplate.Name;
                    foreach (var item in PolicyTemplate.PolicyItemTemplate)
                    {
                        PolicyItemTemplate PolicyItemTemplate = new PolicyItemTemplate();
                        PolicyItemTemplate.Cat_AccountId_FK = item.Cat_AccountId_FK;
                        PolicyItemTemplate.Percent = item.Percent;
                        PolicyItemTemplate.Type = item.Type;
                        items.Add(PolicyItemTemplate);
                    }
                    result.PolicyItemTemplate = items;
                }

            }
            catch { }
            return result;
        }
        public List<PolicyItem> GetPolicyItems(PolicyTemplate PolicyTemplate, List<decimal> Values = null)
        {
            List<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (PolicyTemplate != null)
            {
                string Concept = PolicyTemplate.Name;
                decimal Ammount = PolicyTemplate.Ammount;

                int AccountType_1_Id = Convert.ToInt32(PolicyTemplate.Created_User);
                int AccountType_2_Id = 0;

                if (PolicyTemplate.Modified_User != null)
                    AccountType_2_Id = Convert.ToInt32(PolicyTemplate.Modified_User);

                int i = 0;

                foreach (var item in PolicyTemplate.PolicyItemTemplate)
                {

                    decimal thisAmmount = 0;
                    decimal percent = item.Percent;
                    int itemType = item.Type;
                    int Cat_AccountId_FK = item.Cat_AccountId_FK;

                    if (AccountType_1_Id != 0 && i == 0)
                    {
                        Cat_AccountId_FK = AccountType_1_Id;
                    }
                    if (AccountType_2_Id != 0 && i == 1)
                    {
                        Cat_AccountId_FK = AccountType_2_Id;
                    }

                    string AccountString = GetAccountString(Cat_AccountId_FK);

                    if (Values == null || Values.Count == 0)
                    {
                        thisAmmount = Ammount;
                        if (percent != 100)
                        {
                            if (percent < 0)
                                percent = percent * -1;

                            percent = Math.Abs(percent);

                            decimal Ammount1 = thisAmmount * (percent * Convert.ToDecimal(0.01));
                            thisAmmount = Math.Round(Ammount1, 2, MidpointRounding.ToEven);
                        }
                    }
                    else
                    {
                        thisAmmount = Values[i];
                    }

                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AccountString,
                        Concept = Concept,
                        Ammount = Math.Round(thisAmmount, 2, MidpointRounding.AwayFromZero),
                        MovementType = itemType
                    });
                    i++;
                }
            }

            return PolicyItems;
        }
        public List<PolicyItem> GetPolicyItemsRetention(PolicyTemplate PolicyTemplate, decimal Retention)
        {
            List<PolicyItem> PolicyItems = new List<PolicyItem>();
            if (PolicyTemplate != null)
            {
                string Concept = PolicyTemplate.Name;
                decimal Ammount = PolicyTemplate.Ammount;
                decimal Porcente = PolicyTemplate.PolicyItemTemplate.Where(w => w.Type == 1).Sum(s => s.Percent);

                int i = 0;

                foreach (var item in PolicyTemplate.PolicyItemTemplate)
                {

                    decimal thisAmmount = 0;
                    decimal percent = item.Percent;
                    int itemType = item.Type;
                    int Cat_AccountId_FK = item.Cat_AccountId_FK;

                    string AccountString = GetAccountString(Cat_AccountId_FK);
                    thisAmmount = Math.Round(Ammount, 2);
                    if (AccountString.StartsWith("2104"))
                    {
                        thisAmmount = Retention;
                    }
                    else
                    if (percent != 100)
                    {
                        if (percent < 0)
                            percent = percent * -1;

                        percent = Math.Abs(percent);

                        decimal Ammount1 = thisAmmount * (percent * Convert.ToDecimal(0.01));
                        thisAmmount = Math.Round(Ammount1, 2);
                    }

                    if (AccountString.StartsWith("2111"))
                    {
                        thisAmmount = thisAmmount - Retention;
                    }
                    PolicyItems.Add(new PolicyItem
                    {
                        Account = AccountString,
                        Concept = Concept,
                        Ammount = thisAmmount,
                        MovementType = itemType
                    });
                    i++;
                }
            }

            return PolicyItems;
        }
        #endregion

        #region Cancelacion 
        public int CancelPolicy(SyncPOL record, int Sys_PolicyProcessTypeId_FK, string ConceptType, DateTime? DatePolice)
        {
            int result = 0;
            int Id = 0;

            try
            {

                if (record == null)
                    return 0;

                Id = record.Id;

                var detail = _Context.SyncPOLDetail.Where(a => a.Sys_SyncPOLId_FK == Id);
                if (detail == null)
                    return 0;

                string Concept = "CAN" + record.Folio + " | " + ConceptType;
                if (Sys_PolicyProcessTypeId_FK == 910)
                {
                    Concept = "POLIZA DE CANCELACION | Póliza original: " + record.Folio + " | " + record.Concept;
                }
                if (Concept.Length > 100)
                    Concept.Substring(0, 99);

                SyncPOL SyncPOL = new SyncPOL();
                List<SyncPOLDetail> SyncPOLDetail = new List<SyncPOLDetail>();

                int nFolio = this.NextFolio(record.Company.Id);
                SyncPOL.Ammount = record.Ammount;
                SyncPOL.Cat_CompanyId_FK = record.Cat_CompanyId_FK;
                SyncPOL.Cat_PolicyTypeId_FK = record.Cat_PolicyTypeId_FK;
                SyncPOL.Company = record.Company;
                SyncPOL.Concept = Concept;
                SyncPOL.Created_Date = DateTime.Now;
                SyncPOL.Created_User = 1;
                SyncPOL.ExchangeRate = record.ExchangeRate;
                SyncPOL.Folio = nFolio;
                SyncPOL.PolicyType = record.PolicyType;
                SyncPOL.Record_Original_Date = DatePolice != null ? DatePolice.Value : record.Record_Original_Date;
                SyncPOL.ReferenceId = record.ReferenceId;
                SyncPOL.Status = 100;
                SyncPOL.SyncPOLResult = "";
                SyncPOL.Sys_PolicyProcessTypeId_FK = Sys_PolicyProcessTypeId_FK;
                SyncPOL.Sys_SyncPOLStatusId_FK = 100;

                foreach (var i in detail)
                {
                    SyncPOLDetail d = new SyncPOLDetail();

                    d.CargoAbono = i.CargoAbono == 1 ? 2 : 1;
                    d.CHQBENEFICIARIOPAGADOR = i.CHQBENEFICIARIOPAGADOR;
                    d.CHQCODIGOMONEDATIPOCAMBIO = i.CHQCODIGOMONEDATIPOCAMBIO;
                    d.CHQCODIGOPERSONA = i.CHQCODIGOPERSONA;
                    d.CHQEJERCICIO = i.CHQEJERCICIO;
                    d.CHQFECHA = i.CHQFECHA;
                    d.CHQFOLIO = i.CHQFOLIO;
                    d.CHQIDCUENTACHEQUES = i.CHQIDCUENTACHEQUES;
                    d.CHQPERIODO = i.CHQPERIODO;
                    d.CHQREFERENCIA = i.CHQREFERENCIA;
                    d.CHQTIPOCAMBIO = i.CHQTIPOCAMBIO;
                    d.CHQTOTAL = i.CHQTOTAL;
                    d.Created_Date = DateTime.Now;
                    d.Created_User = 1;
                    d.DETCODIGODIARIO = i.DETCODIGODIARIO;
                    d.DETCONCEPTO = i.DETCONCEPTO;
                    d.DETCTAAGRUPADORSAT = i.DETCTAAGRUPADORSAT;
                    d.DETCTAAPLICASEGNEGOCIO = i.DETCTAAPLICASEGNEGOCIO;
                    d.DETCTABAJA = i.DETCTABAJA;
                    d.DETCTACODIGO = i.DETCTACODIGO;
                    d.DETCTACODIGOCTAACUMULADA = i.DETCTACODIGOCTAACUMULADA;
                    d.DETCTADEMAYOR = i.DETCTADEMAYOR;
                    d.DETCTADIGITOAGRUPADOR = i.DETCTADIGITOAGRUPADOR;
                    d.DETCTADIGITOFISCAL1 = i.DETCTADIGITOFISCAL1;
                    d.DETCTADIGITOFISCAL2 = i.DETCTADIGITOFISCAL2;
                    d.DETCTAMONEDA = i.DETCTAMONEDA;
                    d.DETCTANOMBRE = i.DETCTANOMBRE;
                    d.DETCTASEGMENTONEGOCIO = i.DETCTASEGMENTONEGOCIO;
                    d.DETCTASISTEMAORIGEN = i.DETCTASISTEMAORIGEN;
                    d.DETCTATIPO = i.DETCTATIPO;
                    d.DETDIARIO = i.DETDIARIO;
                    d.DETIMPORTE = i.DETIMPORTE;
                    d.DETIMPORTEME = i.DETIMPORTEME;
                    d.DETREFERENCIA = i.DETREFERENCIA;
                    d.DETSEGMENTONEGOCIO = i.DETSEGMENTONEGOCIO;
                    d.DETTIPOMOVTO = i.CargoAbono == 1 ? "2" : "1";
                    d.DETUUID = i.DETUUID;
                    d.DETUUIDADIC = i.DETUUIDADIC;
                    d.EGRBANCODESTINO = i.EGRBANCODESTINO;
                    d.EGRBENEFICIARIOPAGADOR = i.EGRBENEFICIARIOPAGADOR;
                    d.EGRCODIGOMONEDATIPOCAMBIO = i.EGRCODIGOMONEDATIPOCAMBIO;
                    d.EGRCODIGOPERSONA = i.EGRCODIGOPERSONA;
                    d.EGRCTADESTINO = i.EGRCTADESTINO;
                    d.EGREJERCICIO = i.EGREJERCICIO;
                    d.EGRFECHA = i.EGRFECHA;
                    d.EGRFOLIO = i.EGRFOLIO;
                    d.EGRIDCUENTACHEQUES = i.EGRIDCUENTACHEQUES;
                    d.EGRMETODOPAGO = i.EGRMETODOPAGO;
                    d.EGRORIGEN = i.EGRORIGEN;
                    d.EGRPERIODO = i.EGRPERIODO;
                    d.EGRREFERENCIA = i.EGRREFERENCIA;
                    d.EGRTIPOCAMBIO = i.EGRTIPOCAMBIO;
                    d.EGRTOTAL = i.EGRTOTAL;
                    d.ENCAJUSTE = i.ENCAJUSTE;
                    d.ENCCLASE = i.ENCCLASE;
                    d.ENCCONCEPTO = i.ENCCONCEPTO;
                    d.ENCDIARIO = i.ENCDIARIO;
                    d.ENCFECHA = i.ENCFECHA;
                    d.ENCIDPOLIZA = SyncPOL.Id + "";
                    d.ENCIMPRESA = i.ENCIMPRESA;
                    d.ENCNUMERO = nFolio.ToString();
                    d.ENCSISTORIGEN = i.ENCSISTORIGEN;
                    d.ENCTIPO = i.ENCTIPO;
                    d.ENCUUID = i.ENCUUID;
                    d.ENCUUIDADIC = i.ENCUUIDADIC;
                    d.IdCuentaContable = i.IdCuentaContable;
                    d.IDEMPRESA = i.IDEMPRESA;
                    d.INGBANCOORIGEN = i.INGBANCOORIGEN;
                    d.INGBENEFICIARIOPAGADOR = i.INGBENEFICIARIOPAGADOR;
                    d.INGCODIGOMONEDATIPOCAMBIO = i.INGCODIGOMONEDATIPOCAMBIO;
                    d.INGCODIGOPERSONA = i.INGCODIGOPERSONA;
                    d.INGCTAORIGEN = i.INGCTAORIGEN;
                    d.INGEJERCICIO = i.INGEJERCICIO;
                    d.INGFECHA = i.INGFECHA;
                    d.INGFOLIO = i.INGFOLIO;
                    d.INGIDCUENTACHEQUES = i.INGIDCUENTACHEQUES;
                    d.INGMETODOPAGO = i.INGMETODOPAGO;
                    d.INGNUMEROCHEQUE = i.INGNUMEROCHEQUE;
                    d.INGORIGEN = i.INGORIGEN;
                    d.INGPERIODO = i.INGPERIODO;
                    d.INGREFERENCIA = i.INGREFERENCIA;
                    d.INGTIPOCAMBIO = i.INGTIPOCAMBIO;
                    d.INGTOTAL = i.INGTOTAL;
                    d.NOMEMPRESA = i.NOMEMPRESA;

                    SyncPOLDetail.Add(d);

                }

                SyncPOL.SyncPOLDetail = SyncPOLDetail;

                _Context.SyncPOL.Add(SyncPOL);

                _Context.Commit();

                result = SyncPOL.Id;
            }
            catch (Exception ex) { result = 0; Log(Sys_PolicyProcessTypeId_FK, ex, Id); }
            return result;

        }
        #endregion


        #region CrearPoliza

        public int CreatePolicyWhitTemplate(int CompanyId, Policy Policy, int ReferenceId = 0, bool DoublePolicy = false)
        {
            try
            {
                #region Validaciones previas 
                //  *********************************************
                //  Verificar que la compañía exista
                //  *********************************************
                Company Company = _Context.Company.Single(a => a.Id == CompanyId);
                if (Company == null)
                    return 0;

                //  *********************************************
                //  Verificar que no exista un registro previo
                //  *********************************************
                if (!DoublePolicy)
                {
                    if (PolicyExists(Policy.Sys_PolicyProcessTypeId_FK, ReferenceId, CompanyId))
                        return 0;
                }

                decimal importe = 0;
                importe = Policy.PolicyItems.Where(a => a.MovementType == 1).Select(a => a.Ammount).Sum();

                //  *********************************************
                //  Verificar que el valor de la póliza sea mayor a 0
                //  *********************************************
                if (importe <= 0)
                    return ZeroAmmount(Policy.Sys_PolicyProcessTypeId_FK, ReferenceId);

                decimal importeCargo = Policy.PolicyItems.Where(a => a.MovementType == 1).Select(a => a.Ammount).Sum();
                decimal importeAbono = Policy.PolicyItems.Where(a => a.MovementType == 2).Select(a => a.Ammount).Sum();

                //  *********************************************
                //  Verificar que el valor de cargos y abonos sea el mismo
                //  *********************************************
                if (importeCargo != importeAbono)
                {
                    decimal dis = importeCargo - importeAbono;
                    Policy.PolicyItems.Where(a => a.MovementType == 2).FirstOrDefault().Ammount += dis;
                    //if (dis >= (decimal).05)
                    //{
                    //    return UnbalancedAmmount(Policy.Sys_PolicyProcessTypeId_FK, ReferenceId, importeCargo, importeAbono);
                    //}
                }
                #endregion 

                DateTime PolicyDate = _PolicyDate;

                int _Currency = 1;
                int RecordType = Policy.RecordType;
                int folio = NextFolio(CompanyId);
                string ENCIDPOLIZA = folio.ToString();
                Account AccountItem;
                int InitialStatus = 100;
                int SinAfectar = 2;

                string concept = Policy.Concept;
                concept = concept.Length > 100 ? concept.Substring(0, 99) : Policy.Concept;
                Policy.Ammount = importe;

                //  *********************************************
                //  Encabezado
                //  *********************************************
                SyncPOL e = new SyncPOL
                {
                    Cat_CompanyId_FK = CompanyId,
                    Cat_PolicyTypeId_FK = Policy.PolicyType,
                    Created_User = 1,
                    Created_Date = DateTime.Now,
                    Sys_PolicyProcessTypeId_FK = Policy.Sys_PolicyProcessTypeId_FK,
                    Record_Original_Date = Policy.OriginalDate.Value,
                    Ammount = importe,
                    ExchangeRate = Policy.ExchangeRate,
                    Folio = folio,
                    Status = InitialStatus,
                    Sys_SyncPOLStatusId_FK = InitialStatus,
                    Concept = concept

                };
                e.ReferenceId = Convert.ToInt32(ReferenceId);

                //  *********************************************
                //  Detalle
                //  *********************************************
                ICollection<SyncPOLDetail> items = new List<SyncPOLDetail>();

                foreach (PolicyItem PolicyItem in Policy.PolicyItems)
                {
                    SyncPOLDetail detail = CreateDetail(e);

                    AccountItem = GetAccount(PolicyItem.Account);
                    detail.IdCuentaContable = AccountItem.Id;

                    detail.IDEMPRESA = CompanyId.ToString().Trim();
                    detail.NOMEMPRESA = Company.Name;

                    detail.ENCUUID = _UUID;
                    detail.DETREFERENCIA = _REFERENCE + PolicyItem.DETREFERENCIA;

                    detail.ENCIDPOLIZA = ENCIDPOLIZA;
                    detail.ENCCLASE = SinAfectar.ToString();
                    detail.ENCCONCEPTO = PolicyItem.Concept != "" && PolicyItem.Concept != null ? PolicyItem.Concept.Length > 100 ? PolicyItem.Concept.Substring(0, 99) : PolicyItem.Concept : concept;
                    detail.ENCTIPO = Policy.PolicyType.ToString();
                    detail.ENCFECHA = e.Record_Original_Date;

                    detail.DETCTACODIGO = PolicyItem.Account;
                    detail.DETCTACODIGOCTAACUMULADA = GetParentAccountString(AccountItem);

                    detail.DETCTADEMAYOR = Convert.ToInt32(CuentaDeMayor.No).ToString();
                    detail.DETCTATIPO = Convert.ToInt32(CuentaTipo.ActivoAcreedora).ToString();

                    detail.DETIMPORTE = PolicyItem.Ammount;
                    detail.DETCONCEPTO = detail.ENCCONCEPTO;
                    detail.DETCTANOMBRE = AccountItem.Description;

                    detail.DETTIPOMOVTO = Convert.ToInt32(PolicyItem.MovementType).ToString();

                    detail.DETCTAMONEDA = _Currency.ToString();

                    detail.CargoAbono = Convert.ToInt32(PolicyItem.MovementType);

                    items.Add(detail);
                }

                e.SyncPOLDetail = items;

                _Context.SyncPOL.Add(e);

                _Context.Commit();
                return e.Id;

            }
            catch (Exception ex)
            { Log(Policy.Sys_PolicyProcessTypeId_FK, ex, ReferenceId); }

            return 0;
        }

        #endregion
        #endregion
    }
}
