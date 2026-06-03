namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class rename_Tb_Cat_Seguros : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.Tb_Cat_SegurosConfigurations", newName: "Tb_Cat_Seguros");
        }
        
        public override void Down()
        {
            RenameTable(name: "dbo.Tb_Cat_Seguros", newName: "Tb_Cat_SegurosConfigurations");
        }
    }
}
