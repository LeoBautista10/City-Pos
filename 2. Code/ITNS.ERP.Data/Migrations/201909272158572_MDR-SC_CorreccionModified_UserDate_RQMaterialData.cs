namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class MDRSC_CorreccionModified_UserDate_RQMaterialData : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Modified_User", c => c.Int());
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Modified_Date", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Modified_Date", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Tb_RQ_RequestQuotation_MaterialData", "Modified_User", c => c.Int(nullable: false));
        }
    }
}
