namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_AddFields_Label_Info : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cat_Label_Info", "Import_String", c => c.String());
            AddColumn("dbo.Tb_Cat_Label_Info", "Leyend_String", c => c.String());
            AddColumn("dbo.Tb_Cat_Label_Info", "Quantity", c => c.Boolean(nullable: false,defaultValue:false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cat_Label_Info", "Quantity");
            DropColumn("dbo.Tb_Cat_Label_Info", "Leyend_String");
            DropColumn("dbo.Tb_Cat_Label_Info", "Import_String");
        }
    }
}
