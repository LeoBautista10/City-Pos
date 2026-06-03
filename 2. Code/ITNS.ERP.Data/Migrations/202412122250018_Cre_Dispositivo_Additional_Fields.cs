namespace ITNS.ERP.Data.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Cre_Dispositivo_Additional_Fields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelPantalla", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelRAM", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelCamaraFrontal", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelCamaraTrasera", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelSistemaOperativo", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelProcesador", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelRed", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelBateria", c => c.String(maxLength: 300));
            AddColumn("dbo.Tb_Cre_Dispositivo", "CelHuella", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelMarca", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelModelo", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelColor", c => c.String(maxLength: 300));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelCapacidad", c => c.String(maxLength: 300));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelCapacidad", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelColor", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelModelo", c => c.String(maxLength: 50));
            AlterColumn("dbo.Tb_Cre_Dispositivo", "CelMarca", c => c.String(maxLength: 50));
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelHuella");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelBateria");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelRed");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelProcesador");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelSistemaOperativo");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelCamaraTrasera");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelCamaraFrontal");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelRAM");
            DropColumn("dbo.Tb_Cre_Dispositivo", "CelPantalla");
        }
    }
}
