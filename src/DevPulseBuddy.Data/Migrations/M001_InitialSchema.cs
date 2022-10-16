using FluentMigrator;

namespace DevPulseBuddy.Data.Migrations;

[Migration(1)]
public class M001_InitialSchema : Migration
{
    public override void Up()
    {
        Create.Table("projects")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("color").AsString(7).NotNullable().WithDefaultValue("#4A90E2")
            .WithColumn("is_archived").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("created_at").AsString().NotNullable();

        Create.Table("tasks")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("project_id").AsInt32().NotNullable()
            .WithColumn("title").AsString(200).NotNullable()
            .WithColumn("state").AsString(20).NotNullable().WithDefaultValue("active")
            .WithColumn("created_at").AsString().NotNullable()
            .WithColumn("completed_at").AsString().Nullable();

        Create.Table("time_sessions")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("project_id").AsInt32().NotNullable()
            .WithColumn("task_id").AsInt32().Nullable()
            .WithColumn("start_ts").AsString().NotNullable()
            .WithColumn("end_ts").AsString().Nullable()
            .WithColumn("duration_seconds").AsInt32().Nullable()
            .WithColumn("source").AsString(20).NotNullable().WithDefaultValue("manual");

        Create.Table("meeting_notes")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("project_id").AsInt32().NotNullable()
            .WithColumn("task_id").AsInt32().Nullable()
            .WithColumn("session_id").AsInt32().Nullable()
            .WithColumn("ts").AsString().NotNullable()
            .WithColumn("body").AsString(2000).NotNullable()
            .WithColumn("meeting_tag").AsString(100).Nullable();

        Create.Table("blockers")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("project_id").AsInt32().NotNullable()
            .WithColumn("task_id").AsInt32().Nullable()
            .WithColumn("opened_ts").AsString().NotNullable()
            .WithColumn("text").AsString(500).NotNullable()
            .WithColumn("severity").AsString(10).NotNullable().WithDefaultValue("medium")
            .WithColumn("status").AsString(20).NotNullable().WithDefaultValue("open")
            .WithColumn("resolved_ts").AsString().Nullable();

        Create.Table("daily_summaries")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("day").AsString(10).NotNullable().Unique()
            .WithColumn("yesterday_md").AsString(int.MaxValue).NotNullable().WithDefaultValue("")
            .WithColumn("today_md").AsString(int.MaxValue).NotNullable().WithDefaultValue("")
            .WithColumn("blockers_md").AsString(int.MaxValue).NotNullable().WithDefaultValue("")
            .WithColumn("generated_ts").AsString().NotNullable();
    }

    public override void Down()
    {
        Delete.Table("daily_summaries");
        Delete.Table("blockers");
        Delete.Table("meeting_notes");
        Delete.Table("time_sessions");
        Delete.Table("tasks");
        Delete.Table("projects");
    }
}
