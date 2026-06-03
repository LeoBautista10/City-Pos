using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Creditos
{
    public enum Cre_DataCultrEnum
    {
        SearchRegistration = 01,
        AutoLockActivate = 02,
        ApplyUnlock = 03,
        Release = 04,
        SearchAutoLock = 05,
        GetLastOnline = 06,
        ApplyBulkNotification = 07
    }

    public enum Cre_DataCultrTabletEnum
    {
        SearchRegistration = 01,
        BulkLock = 02,
        BulkUnlock = 03,
        BulkRelease = 04
    }

}
