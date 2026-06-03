using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Services.Credit.Enums
{
    public enum PayTriggerActions
    {
        PreEnroll = 1,
        Unenroll = 2,
        ChangeRepaymentStatus = 3,
        NotifyPartner = 4,
        PushMessage = 5,
        QueryDeviceLockStatus = 6,
        RemoveDeviceLock = 7
    }

    public enum PayTriggerPushType
    {
        PopUp = 1,
        Push = 2,
        Audio = 3
    }
}
