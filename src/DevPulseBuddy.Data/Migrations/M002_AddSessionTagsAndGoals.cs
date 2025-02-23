using FluentMigrator;

namespace DevPulseBuddy.Data.Migrations;

[Migration(2)]
public class M002_AddSessionTagsAndGoals : Migration
{
    public override void Up()
    {
        Alter.Table("time_sessions")
            .AddColumn("tags").AsString(200).Nullable();

        Create.Table("daily_goals")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("day").AsString(10).NotNullable().Unique()
            .WithColumn("goal_hours").AsDouble().NotNullable().WithDefaultValue(8.0)
            .WithColumn("notes").AsString(500).Nullable()
            .WithColumn("created_at").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("daily_goals");
        Delete.Column("tags").FromTable("time_sessions");
    }
}
