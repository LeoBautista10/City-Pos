namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CAG_Cre_TbSocio_EmailMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Tb_Cre_Socio", "Email", c => c.String(maxLength: 2000));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Socio", "Email", c => c.String(maxLength: 100));
        }
    }
}
