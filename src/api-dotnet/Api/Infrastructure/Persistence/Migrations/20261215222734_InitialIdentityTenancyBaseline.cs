using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Api.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialIdentityTenancyBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "artists",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    slug = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    bio = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    avatar_url = table.Column<string>(type: "character varying(2048)", maxLength: 2048, nullable: true),
                    theme_json = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    dsp_ids_json = table.Column<string>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_artists", x => x.id);
                    table.CheckConstraint("CK_artists_slug_normalized", "slug = lower(slug)");
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    password_hash = table.Column<string>(type: "character varying(1024)", maxLength: 1024, nullable: true),
                    display_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.CheckConstraint("CK_users_email_normalized", "email = lower(email)");
                });

            migrationBuilder.CreateTable(
                name: "artist_members",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    artist_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    invited_by = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_artist_members", x => x.id);
                    table.CheckConstraint("CK_artist_members_role", "role IN ('Owner', 'Admin', 'Editor', 'Viewer')");
                    table.CheckConstraint("CK_artist_members_status", "status IN ('Pending', 'Active', 'Revoked')");
                    table.ForeignKey(
                        name: "fk_artist_members_artists_artist_id",
                        column: x => x.artist_id,
                        principalTable: "artists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_artist_members_users_invited_by",
                        column: x => x.invited_by,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_artist_members_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "artist_membership_audit_log",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    artist_id = table.Column<Guid>(type: "uuid", nullable: false),
                    membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    old_role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    new_role = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    old_status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    new_status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: true),
                    occurred_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_artist_membership_audit_log", x => x.id);
                    table.CheckConstraint("CK_artist_membership_audit_log_new_role", "new_role IS NULL OR new_role IN ('Owner', 'Admin', 'Editor', 'Viewer')");
                    table.CheckConstraint("CK_artist_membership_audit_log_new_status", "new_status IS NULL OR new_status IN ('Pending', 'Active', 'Revoked')");
                    table.CheckConstraint("CK_artist_membership_audit_log_old_role", "old_role IS NULL OR old_role IN ('Owner', 'Admin', 'Editor', 'Viewer')");
                    table.CheckConstraint("CK_artist_membership_audit_log_old_status", "old_status IS NULL OR old_status IN ('Pending', 'Active', 'Revoked')");
                    table.ForeignKey(
                        name: "fk_artist_membership_audit_log_artist_memberships_membership_id",
                        column: x => x.membership_id,
                        principalTable: "artist_members",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_artist_membership_audit_log_artists_artist_id",
                        column: x => x.artist_id,
                        principalTable: "artists",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_artist_membership_audit_log_users_actor_user_id",
                        column: x => x.actor_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_artist_members_artist_id",
                table: "artist_members",
                column: "artist_id");

            migrationBuilder.CreateIndex(
                name: "ix_artist_members_artist_id_user_id",
                table: "artist_members",
                columns: new[] { "artist_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_artist_members_invited_by",
                table: "artist_members",
                column: "invited_by");

            migrationBuilder.CreateIndex(
                name: "ix_artist_members_user_id",
                table: "artist_members",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_artist_membership_audit_log_actor_user_id",
                table: "artist_membership_audit_log",
                column: "actor_user_id");

            migrationBuilder.CreateIndex(
                name: "ix_artist_membership_audit_log_artist_id",
                table: "artist_membership_audit_log",
                column: "artist_id");

            migrationBuilder.CreateIndex(
                name: "ix_artist_membership_audit_log_membership_id",
                table: "artist_membership_audit_log",
                column: "membership_id");

            migrationBuilder.CreateIndex(
                name: "ix_artists_slug",
                table: "artists",
                column: "slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.Sql(
                """
                CREATE FUNCTION reject_artist_membership_audit_log_changes()
                RETURNS trigger
                LANGUAGE plpgsql
                AS $$
                BEGIN
                    RAISE EXCEPTION 'artist_membership_audit_log is append-only'
                        USING ERRCODE = '55000';
                END;
                $$;

                CREATE TRIGGER artist_membership_audit_log_immutable
                BEFORE UPDATE OR DELETE ON artist_membership_audit_log
                FOR EACH ROW
                EXECUTE FUNCTION reject_artist_membership_audit_log_changes();
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP TRIGGER IF EXISTS artist_membership_audit_log_immutable
                    ON artist_membership_audit_log;
                DROP FUNCTION IF EXISTS reject_artist_membership_audit_log_changes();
                """);

            migrationBuilder.DropTable(
                name: "artist_membership_audit_log");

            migrationBuilder.DropTable(
                name: "artist_members");

            migrationBuilder.DropTable(
                name: "artists");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
