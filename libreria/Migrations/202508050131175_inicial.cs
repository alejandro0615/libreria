namespace libreria.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class inicial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Ejemplars",
                c => new
                    {
                        EjemplarId = c.Int(nullable: false, identity: true),
                        codigo = c.String(nullable: false, maxLength: 40),
                        cantidad = c.Int(nullable: false),
                        disponible = c.Boolean(nullable: false),
                        LibroId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.EjemplarId)
                .ForeignKey("dbo.Libroes", t => t.LibroId, cascadeDelete: true)
                .Index(t => t.codigo, unique: true, name: "IndexCodigo")
                .Index(t => t.LibroId);
            
            CreateTable(
                "dbo.Libroes",
                c => new
                    {
                        Libroid = c.Int(nullable: false, identity: true),
                        Titulo = c.String(nullable: false, maxLength: 40),
                        ISBN = c.String(nullable: false, maxLength: 12),
                        Fecha_Publicacion = c.DateTime(nullable: false),
                        Paginas = c.Int(nullable: false),
                        Genero = c.String(nullable: false, maxLength: 20),
                    })
                .PrimaryKey(t => t.Libroid)
                .Index(t => t.Titulo, unique: true, name: "IndexTitulo")
                .Index(t => t.ISBN, unique: true, name: "IndexISBN");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Ejemplars", "LibroId", "dbo.Libroes");
            DropIndex("dbo.Libroes", "IndexISBN");
            DropIndex("dbo.Libroes", "IndexTitulo");
            DropIndex("dbo.Ejemplars", new[] { "LibroId" });
            DropIndex("dbo.Ejemplars", "IndexCodigo");
            DropTable("dbo.Libroes");
            DropTable("dbo.Ejemplars");
        }
    }
}
