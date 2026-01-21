using FluentMigrator;
using Microsoft.AspNetCore.Http.HttpResults;

namespace online_school.Data.Migrations
{
    [Migration(21022026)]
    public class CreateSchema: Migration
    {
        public override void Up()
        {
            Create.Table("students")
                .WithColumn("id").AsString(100).PrimaryKey()
                .WithColumn("username").AsString(50).NotNullable().Unique()
                .WithColumn("firstName").AsString(50).Nullable()
                .WithColumn("lastName").AsString(50).Nullable()
                .WithColumn("email").AsString(100).Nullable()
                .WithColumn("role").AsString(50).Nullable()
                .WithColumn("passwordHash").AsString(255).Nullable()
                .WithColumn("passwordSalt").AsString(255).Nullable()
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("updatedAt").AsDateTime().Nullable()
                .WithColumn("lastLoginAt").AsDateTime().Nullable()
                .WithColumn("refreshToken").AsString(500).Nullable()
                .WithColumn("refreshTokenExpiryTime").AsDateTime().Nullable();

            Create.Table("studentIdCards")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("studentId").AsInt32().NotNullable().Unique()
                .WithColumn("cardNumber").AsInt16().NotNullable().Unique();

            Create.Table("books")
                .WithColumn("id").AsInt32().PrimaryKey()
                .WithColumn("studentId").AsInt32().NotNullable().Unique()
                .WithColumn("bookName").AsString().NotNullable().Unique()
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime);

            Create.Table("courses")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("name").AsInt32().NotNullable()
                .WithColumn("department").AsInt32().NotNullable();

            Create.Table("enrolments")
                .WithColumn("id").AsInt32().PrimaryKey().Identity()
                .WithColumn("courseId").AsInt32().NotNullable().Unique()
                .WithColumn("createdAt").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime);
        }

        public override void Down()
        {
            Delete.Table("students");
            Delete.Table("studentIdCards");
            Delete.Table("books");
            Delete.Table("courses");
            Delete.Table("enrolments");
        }
    }
}
