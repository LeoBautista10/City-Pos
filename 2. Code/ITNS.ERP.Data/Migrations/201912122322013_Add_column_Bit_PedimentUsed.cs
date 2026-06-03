namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Add_column_Bit_PedimentUsed : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_PP_Invoice", "UsedPediment", c => c.Boolean());
            AddColumn("dbo.Tb_PP_Invoice", "DateFinish", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PP_Invoice", "DateFinish");
            DropColumn("dbo.Tb_PP_Invoice", "UsedPediment");
        }
    }
}
