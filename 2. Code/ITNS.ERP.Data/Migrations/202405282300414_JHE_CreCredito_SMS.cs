namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class JHE_CreCredito_SMS : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Credito", "SMSCode", c => c.String(maxLength: 10));
            AddColumn("dbo.Tb_Cre_Credito", "VigenciaCodigoSMS", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Tb_Cre_Credito", "VigenciaCodigoSMS");
            DropColumn("dbo.Tb_Cre_Credito", "SMSCode");
        }
    }
}
