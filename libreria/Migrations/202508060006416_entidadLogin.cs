namespace libreria.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class entidadLogin : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Logins",
                c => new
                    {
                        LoginId = c.Int(nullable: false, identity: true),
                        Documento = c.String(nullable: false, maxLength: 12),
                        Nombres = c.String(nullable: false, maxLength: 30),
                        Apellidos = c.String(nullable: false, maxLength: 30),
                        Correo = c.String(nullable: false, maxLength: 50),
                        Usuario = c.String(nullable: false, maxLength: 10),
                        Pass = c.String(nullable: false, maxLength: 8),
                        Permiso = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.LoginId)
                .Index(t => t.Documento, unique: true, name: "IndexDocumento")
                .Index(t => t.Correo, unique: true, name: "IndexCorreo")
                .Index(t => t.Usuario, unique: true, name: "IndexUsuario");
            
        }
        
        public override void Down()
        {
            DropIndex("dbo.Logins", "IndexUsuario");
            DropIndex("dbo.Logins", "IndexCorreo");
            DropIndex("dbo.Logins", "IndexDocumento");
            DropTable("dbo.Logins");
        }
    }
}
