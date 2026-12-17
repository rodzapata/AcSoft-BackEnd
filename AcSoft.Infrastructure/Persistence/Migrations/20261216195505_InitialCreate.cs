using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace AcSoft.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "activities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activities", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_plans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maintenance_plans", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    answer_type = table.Column<int>(type: "integer", nullable: false),
                    measurement_type = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "work_orders",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    customer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    equipment_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_orders", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "maintenance_plan_activities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    maintenance_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    moment = table.Column<int>(type: "integer", nullable: false),
                    sequence = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_maintenance_plan_activities", x => x.id);
                    table.ForeignKey(
                        name: "fk_maintenance_plan_activities_activities_activity_id",
                        column: x => x.activity_id,
                        principalTable: "activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_maintenance_plan_activities_maintenance_plans_maintenance_p",
                        column: x => x.maintenance_plan_id,
                        principalTable: "maintenance_plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "activity_questions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sequence = table.Column<int>(type: "integer", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_questions_activities_activity_id",
                        column: x => x.activity_id,
                        principalTable: "activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_activity_questions_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_order_activities",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_unplanned = table.Column<bool>(type: "boolean", nullable: false),
                    work_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    moment = table.Column<int>(type: "integer", nullable: false),
                    sequence = table.Column<int>(type: "integer", nullable: false),
                    is_completed = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_order_activities", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_order_activities_activities_activity_id",
                        column: x => x.activity_id,
                        principalTable: "activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_work_order_activities_work_orders_work_order_id",
                        column: x => x.work_order_id,
                        principalTable: "work_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_order_assignments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    work_order_id = table.Column<Guid>(type: "uuid", nullable: false),
                    technician_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    unassigned_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    end_reason = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_order_assignments", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_order_assignments_work_orders_work_order_id",
                        column: x => x.work_order_id,
                        principalTable: "work_orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "activity_answers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    answer_type = table.Column<int>(type: "integer", nullable: false),
                    answer_status = table.Column<int>(type: "integer", nullable: true),
                    numeric_value = table.Column<decimal>(type: "numeric", nullable: true),
                    text_value = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    work_order_activity_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_activity_answers", x => x.id);
                    table.ForeignKey(
                        name: "fk_activity_answers_work_order_activities_work_order_activity_",
                        column: x => x.work_order_activity_id,
                        principalTable: "work_order_activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "work_order_activity_questions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    work_order_activity_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    question_text = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    sequence = table.Column<int>(type: "integer", nullable: false),
                    is_required = table.Column<bool>(type: "boolean", nullable: false),
                    answer_type = table.Column<int>(type: "integer", nullable: false),
                    measurement_type = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_work_order_activity_questions", x => x.id);
                    table.ForeignKey(
                        name: "fk_work_order_activity_questions_work_order_activities_work_or",
                        column: x => x.work_order_activity_id,
                        principalTable: "work_order_activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "answer_measurements",
                columns: table => new
                {
                    activity_answer_id = table.Column<Guid>(type: "uuid", nullable: false),
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    point = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    measurement_type = table.Column<int>(type: "integer", nullable: false),
                    measured_value = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_answer_measurements", x => new { x.activity_answer_id, x.id });
                    table.ForeignKey(
                        name: "fk_answer_measurements_activity_answers_activity_answer_id",
                        column: x => x.activity_answer_id,
                        principalTable: "activity_answers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_activities_code",
                table: "activities",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_answers_work_order_activity_id",
                table: "activity_answers",
                column: "work_order_activity_id");

            migrationBuilder.CreateIndex(
                name: "ix_activity_questions_activity_id_sequence",
                table: "activity_questions",
                columns: new[] { "activity_id", "sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_activity_questions_question_id",
                table: "activity_questions",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_plan_activities_activity_id",
                table: "maintenance_plan_activities",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_plan_activities_maintenance_plan_id_moment_sequ",
                table: "maintenance_plan_activities",
                columns: new[] { "maintenance_plan_id", "moment", "sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_maintenance_plans_code",
                table: "maintenance_plans",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_questions_code",
                table: "questions",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_order_activities_activity_id",
                table: "work_order_activities",
                column: "activity_id");

            migrationBuilder.CreateIndex(
                name: "ix_work_order_activities_work_order_id_moment_sequence",
                table: "work_order_activities",
                columns: new[] { "work_order_id", "moment", "sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_order_activity_questions_work_order_activity_id_sequen",
                table: "work_order_activity_questions",
                columns: new[] { "work_order_activity_id", "sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_work_order_assignments_work_order_id",
                table: "work_order_assignments",
                column: "work_order_id",
                unique: true,
                filter: "\"unassigned_at\" IS NULL");

            migrationBuilder.CreateIndex(
                name: "ix_work_orders_number",
                table: "work_orders",
                column: "number",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activity_questions");

            migrationBuilder.DropTable(
                name: "answer_measurements");

            migrationBuilder.DropTable(
                name: "maintenance_plan_activities");

            migrationBuilder.DropTable(
                name: "work_order_activity_questions");

            migrationBuilder.DropTable(
                name: "work_order_assignments");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "activity_answers");

            migrationBuilder.DropTable(
                name: "maintenance_plans");

            migrationBuilder.DropTable(
                name: "work_order_activities");

            migrationBuilder.DropTable(
                name: "activities");

            migrationBuilder.DropTable(
                name: "work_orders");
        }
    }
}
