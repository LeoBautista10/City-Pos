namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JSM_Add_table_Transit : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Tb_Sys_Transit",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Code = c.String(),
                        Name = c.String(nullable: false, maxLength: 120),
                        Active = c.Boolean(nullable: false),
                        Created_User = c.Int(nullable: false),
                        Created_Date = c.DateTime(nullable: false),
                        Modified_User = c.Int(),
                        Modified_Date = c.DateTime(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Tb_PiL_PickingList", "Cat_TransitId_FK", c => c.Int());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_PiL_PickingList", "Cat_TransitId_FK");
            DropTable("dbo.Tb_Sys_Transit");
        }
    }
}
