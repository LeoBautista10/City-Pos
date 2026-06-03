namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SBC_POS_comentarios : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_SA_POS", "Comments", c => c.String(maxLength: 250));
            AddColumn("dbo.Tb_SA_POSSwapPayJoy", "ReasonSwapId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_SA_POSSwapPayJoy", "ReasonSwapId_FK");
            DropColumn("dbo.Tb_SA_POS", "Comments");
        }
    }
}
