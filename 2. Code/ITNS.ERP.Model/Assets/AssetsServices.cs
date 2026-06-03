using System;
using System.Collections.Generic;

namespace ITNS.ERP.Model
{
    public class AssetsServices : CommonTableTrackingWithId
    {
        public AssetsServices() { }

        public int AssetsId_FK { get; set; }
        public int Sys_AssetsStatusId_FK { get; set; }
        public string Description { get; set; }
        public string Comment { get; set; }
        public DateTime DatePrograming { get; set; }
        public int Assets_UserManagerId_FK { get; set; }
        public int Assets_UserNotificationId_FK { get; set; }

        public virtual Assets Assets { get; set; }
        public virtual AssetsManagers Manager { get; set; }
        public virtual AssetsManagers Notification { get; set; }
        public virtual AssetsStatus AssetsStatus { get; set; }
    }
}
