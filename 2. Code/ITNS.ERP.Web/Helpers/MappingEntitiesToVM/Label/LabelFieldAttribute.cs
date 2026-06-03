using System;

namespace ITNS.ERP.Web.Helpers.MappingEntitiesToVM.Label
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    class LabelFieldAttribute : Attribute
    {
        #region Properties
        public string FieldName { get; set; }
        #endregion

        #region Constructor
        public LabelFieldAttribute(string fieldName)
        {
            FieldName = fieldName;
        }
        #endregion
    }
}