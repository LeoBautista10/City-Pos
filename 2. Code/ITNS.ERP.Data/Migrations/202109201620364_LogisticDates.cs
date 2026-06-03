namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LogisticDates : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_LO_Logistic", "Date_Delivery", c => c.DateTime());
            AddColumn("dbo.Tb_LO_Logistic", "Date_DeliveryReal", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_LO_Logistic", "Date_DeliveryReal");
            DropColumn("dbo.Tb_LO_Logistic", "Date_Delivery");
        }
    }
}
