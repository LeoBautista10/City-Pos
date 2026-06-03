namespace ITNS.ERP.Web.ViewModels.Catalog
{
    public class CompanyDefaultVM
    {
        public string Location_Code { get; set; }
        public string Location_Name { get; set; }
        public string Department_Code { get; set; }
        public string Department_Name { get; set; }
        //public string UserName { get; set; }
        //public string User_Name { get; set; }
        //public string User_LastName { get; set; }
        //public string User_Email { get; set; }

        #region Accounts
        public int Segments { get; set; }
        public string Account_Description { get; set; }
        public int? Account_Size_Position_1 { get; set; }
        public int? Account_Size_Position_2 { get; set; }
        public int? Account_Size_Position_3 { get; set; }
        public int? Account_Size_Position_4 { get; set; }
        public string Account_Position_1 { get; set; }
        public string Account_Position_2 { get; set; }
        public string Account_Position_3 { get; set; }
        public string Account_Position_4 { get; set; }
        #endregion

        #region Warehouse PT
        public string PT_WHS_Code { get; set; }
        public string PT_WHS_Name { get; set; }
        public int? PT_WHS_InitialReceipt { get; set; }
        public int? PT_WHS_InitialLot { get; set; }

        #region Address PT
        public int? PT_WHS_CountryId { get; set; }
        public int? PT_WHS_StateId { get; set; }
        public int? PT_WHS_CityId { get; set; }
        public string PT_WHS_Street { get; set; }
        public string PT_WHS_OutdoorNumber { get; set; }
        public string PT_WHS_InteriorNumber { get; set; }
        public string PT_WHS_ReferenceStreet { get; set; }
        public string PT_WHS_Colony { get; set; }
        public int? PT_WHS_PostalCode { get; set; }
        public string PT_WHS_PhoneNumber { get; set; }
        #endregion
        #endregion

        #region Warehouse MP
        public string MP_WHS_Code { get; set; }
        public string MP_WHS_Name { get; set; }
        public int? MP_WHS_InitialReceipt { get; set; }
        public int? MP_WHS_InitialLot { get; set; }

        #region Address MP
        public int? MP_WHS_CountryId { get; set; }
        public int? MP_WHS_StateId { get; set; }
        public int? MP_WHS_CityId { get; set; }
        public string MP_WHS_Street { get; set; }
        public string MP_WHS_OutdoorNumber { get; set; }
        public string MP_WHS_InteriorNumber { get; set; }
        public string MP_WHS_ReferenceStreet { get; set; }
        public string MP_WHS_Colony { get; set; }
        public int? MP_WHS_PostalCode { get; set; }
        public string MP_WHS_PhoneNumber { get; set; }
        #endregion
        #endregion
    }
}