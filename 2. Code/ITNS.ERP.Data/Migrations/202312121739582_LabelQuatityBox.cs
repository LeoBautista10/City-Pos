namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LabelQuatityBox : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Label_Info", "QuantityBox", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Label_Info", "QuantityBox");
        }
    }
}
