namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Add_Table_CreSTPSolicitudes : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Cre_STPSolicitudes",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ClaveRastreo = c.Int(nullable: false),
                        FechaOperacion = c.DateTime(nullable: false),
                        Pagada = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Tb_Cre_STPSolicitudes");
        }
    }
}
