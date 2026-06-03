using System;
using ITNS.ERP.Localization;

namespace ITNS.ERP.Services.Notification.Entities
{
    class ReturnedSampleNotification
    {
        [NotificationEmailField("User")]
        public string User { get; set; }

        [NotificationEmailField("Folio")]
        public string Folio { get; set; }

        [NotificationEmailField("Department")]
        public string Department { get; set; }

        [NotificationEmailField("Observation")]
        public string Observation { get; set; }

        public ReturnedSampleNotification(Model.SampleApplication sa)
        {
            //corroborar la informacion solamente

            this.User = sa.RequestQuotation.User.FullName;
            this.Folio = string.Format("{0}", sa.Folio);

            switch (sa.Status.StatusId)
            {
                case 1:
                    this.Department = Resource.Engineer;
                    break;

                case 2: this.Department = Resource.Planning;
                    break;

                case 3:
                    this.Department = Resource.Material;
                    break;

                case 4:
                    this.Department = Resource.Production;
                    break;

                default:
                    break;
            }

            this.Observation = sa.ObservationsQuality;
        }
    }
}
