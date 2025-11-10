namespace LiBook.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CreateRooms : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Rooms",
                c => new
                    {
                        RoomId = c.Int(nullable: false, identity: true),
                        RoomName = c.String(nullable: false, maxLength: 100),
                        RoomFor = c.Int(nullable: false),
                        RoomStatus = c.Int(nullable: false),
                        IsArchived = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.RoomId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Rooms");
        }
    }
}
