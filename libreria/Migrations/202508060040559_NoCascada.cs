namespace libreria.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NoCascada : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Ejemplars", "LibroId", "dbo.Libroes");
            AddForeignKey("dbo.Ejemplars", "LibroId", "dbo.Libroes", "Libroid");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ejemplars", "LibroId", "dbo.Libroes");
            AddForeignKey("dbo.Ejemplars", "LibroId", "dbo.Libroes", "Libroid", cascadeDelete: true);
        }
    }
}
