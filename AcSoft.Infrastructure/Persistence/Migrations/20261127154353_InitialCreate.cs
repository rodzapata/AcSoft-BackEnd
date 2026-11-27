using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AcSoft.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Activities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Activities", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MaintenancePlans",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MaintenancePlans", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Questions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                Text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                AnswerType = table.Column<int>(type: "integer", nullable: false),
                MeasurementType = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Questions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WorkOrders",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                CustomerId = table.Column<Guid>(type: "uuid", nullable: false),
                EquipmentId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrders", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MaintenancePlanActivities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                MaintenancePlanId = table.Column<Guid>(type: "uuid", nullable: false),
                ActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                Moment = table.Column<int>(type: "integer", nullable: false),
                Sequence = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MaintenancePlanActivities", x => x.Id);
                table.ForeignKey(
                    name: "FK_MaintenancePlanActivities_Activities_ActivityId",
                    column: x => x.ActivityId,
                    principalTable: "Activities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_MaintenancePlanActivities_MaintenancePlans_MaintenancePlanId",
                    column: x => x.MaintenancePlanId,
                    principalTable: "MaintenancePlans",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ActivityQuestions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                ActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                Sequence = table.Column<int>(type: "integer", nullable: false),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActivityQuestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_ActivityQuestions_Activities_ActivityId",
                    column: x => x.ActivityId,
                    principalTable: "Activities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ActivityQuestions_Questions_QuestionId",
                    column: x => x.QuestionId,
                    principalTable: "Questions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WorkOrderActivities",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                IsUnplanned = table.Column<bool>(type: "boolean", nullable: false),
                WorkOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                ActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                Moment = table.Column<int>(type: "integer", nullable: false),
                Sequence = table.Column<int>(type: "integer", nullable: false),
                IsCompleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrderActivities", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkOrderActivities_Activities_ActivityId",
                    column: x => x.ActivityId,
                    principalTable: "Activities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WorkOrderActivities_WorkOrders_WorkOrderId",
                    column: x => x.WorkOrderId,
                    principalTable: "WorkOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkOrderAssignments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                WorkOrderId = table.Column<Guid>(type: "uuid", nullable: false),
                TechnicianId = table.Column<Guid>(type: "uuid", nullable: false),
                AssignedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UnassignedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                EndReason = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrderAssignments", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkOrderAssignments_WorkOrders_WorkOrderId",
                    column: x => x.WorkOrderId,
                    principalTable: "WorkOrders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ActivityAnswers",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                AnswerType = table.Column<int>(type: "integer", nullable: false),
                AnswerStatus = table.Column<int>(type: "integer", nullable: true),
                NumericValue = table.Column<decimal>(type: "numeric", nullable: true),
                TextValue = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                WorkOrderActivityId = table.Column<Guid>(type: "uuid", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActivityAnswers", x => x.Id);
                table.ForeignKey(
                    name: "FK_ActivityAnswers_WorkOrderActivities_WorkOrderActivityId",
                    column: x => x.WorkOrderActivityId,
                    principalTable: "WorkOrderActivities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkOrderActivityQuestions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                WorkOrderActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                QuestionCode = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                QuestionText = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Sequence = table.Column<int>(type: "integer", nullable: false),
                IsRequired = table.Column<bool>(type: "boolean", nullable: false),
                AnswerType = table.Column<int>(type: "integer", nullable: false),
                MeasurementType = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkOrderActivityQuestions", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkOrderActivityQuestions_WorkOrderActivities_WorkOrderAct~",
                    column: x => x.WorkOrderActivityId,
                    principalTable: "WorkOrderActivities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AnswerMeasurements",
            columns: table => new
            {
                ActivityAnswerId = table.Column<Guid>(type: "uuid", nullable: false),
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Point = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                MeasurementType = table.Column<int>(type: "integer", nullable: false),
                MeasuredValue = table.Column<decimal>(type: "numeric", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnswerMeasurements", x => new { x.ActivityAnswerId, x.Id });
                table.ForeignKey(
                    name: "FK_AnswerMeasurements_ActivityAnswers_ActivityAnswerId",
                    column: x => x.ActivityAnswerId,
                    principalTable: "ActivityAnswers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Activities_Code",
            table: "Activities",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ActivityAnswers_WorkOrderActivityId",
            table: "ActivityAnswers",
            column: "WorkOrderActivityId");

        migrationBuilder.CreateIndex(
            name: "IX_ActivityQuestions_ActivityId_Sequence",
            table: "ActivityQuestions",
            columns: new[] { "ActivityId", "Sequence" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ActivityQuestions_QuestionId",
            table: "ActivityQuestions",
            column: "QuestionId");

        migrationBuilder.CreateIndex(
            name: "IX_MaintenancePlanActivities_ActivityId",
            table: "MaintenancePlanActivities",
            column: "ActivityId");

        migrationBuilder.CreateIndex(
            name: "IX_MaintenancePlanActivities_MaintenancePlanId_Moment_Sequence",
            table: "MaintenancePlanActivities",
            columns: new[] { "MaintenancePlanId", "Moment", "Sequence" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_MaintenancePlans_Code",
            table: "MaintenancePlans",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Questions_Code",
            table: "Questions",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkOrderActivities_ActivityId",
            table: "WorkOrderActivities",
            column: "ActivityId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkOrderActivities_WorkOrderId_Moment_Sequence",
            table: "WorkOrderActivities",
            columns: new[] { "WorkOrderId", "Moment", "Sequence" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkOrderActivityQuestions_WorkOrderActivityId_Sequence",
            table: "WorkOrderActivityQuestions",
            columns: new[] { "WorkOrderActivityId", "Sequence" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkOrderAssignments_WorkOrderId",
            table: "WorkOrderAssignments",
            column: "WorkOrderId",
            unique: true,
            filter: "\"UnassignedAt\" IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_WorkOrders_Number",
            table: "WorkOrders",
            column: "Number",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ActivityQuestions");

        migrationBuilder.DropTable(
            name: "AnswerMeasurements");

        migrationBuilder.DropTable(
            name: "MaintenancePlanActivities");

        migrationBuilder.DropTable(
            name: "WorkOrderActivityQuestions");

        migrationBuilder.DropTable(
            name: "WorkOrderAssignments");

        migrationBuilder.DropTable(
            name: "Questions");

        migrationBuilder.DropTable(
            name: "ActivityAnswers");

        migrationBuilder.DropTable(
            name: "MaintenancePlans");

        migrationBuilder.DropTable(
            name: "WorkOrderActivities");

        migrationBuilder.DropTable(
            name: "Activities");

        migrationBuilder.DropTable(
            name: "WorkOrders");
    }
}
