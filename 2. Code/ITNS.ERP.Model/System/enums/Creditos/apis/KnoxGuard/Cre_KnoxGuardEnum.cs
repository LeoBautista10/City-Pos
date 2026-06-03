using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITNS.ERP.Model.System.enums.Creditos
{
    public enum Cre_KnoxGuardEnum
    {
        UploadDevice = 1,
        UploadInformation = 2,
        Relock = 3,
        SendMessageToDevice = 4,
        DeviceInfo = 5,
        CompleteDeviceManagement = 6,
        GetPinWithPassKey = 7,
        GetPinWithoutPassKey = 8
    }

    public enum KgRelockActions
    {
        @lock = 1,
        unLock = 2
    }

    public enum KgDeviceState
    {
        Pending = 1,
        Rejected = 2,
        Accepted = 3,
        Enrolled = 4,
        Exchanging = 5,
        Resetting = 6,
        StartingReminder = 7,
        StoppingReminder = 8,
        Blinked = 9,
        Locking = 10,
        Locked = 11,
        Unlocking = 12,
        Completing = 13,
        Completed = 14,

        Unknown = 100
    }

    public enum KgUploadStatus
    {
        Progress = 1,
        Complete = 2,
        Rejected = 3,

        Unknown = 100
    }

    public enum KgResultStatus
    {
        SUCCESS = 1,
        FAIL = 2,

        Unknown = 100
    }

}
