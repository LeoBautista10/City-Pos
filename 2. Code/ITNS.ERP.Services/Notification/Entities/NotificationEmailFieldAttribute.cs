using System;

namespace ITNS.ERP.Services.Notification.Entities
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    class NotificationEmailFieldAttribute : Attribute
    {
        #region Properties
        public string FieldName { get; set; }
        #endregion

        #region Constructor
        public NotificationEmailFieldAttribute(string fieldName)
        {
            FieldName = fieldName;
        }
        #endregion
    }
}
