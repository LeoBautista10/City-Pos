namespace ITNS.ERP.Model.System.enums.Finance
{
    public enum PettyCashRequestsStatus
    {
        Created=1,
        Requested=2,
        Approved=3,
        Rejected=4,
        PartialChecked=5,
        Checked=6,
        Canceled=7,
        NoAction=100,//NO se debe guardar en la DB, solo se usa en el backend como controaldor de accion

    }
}
