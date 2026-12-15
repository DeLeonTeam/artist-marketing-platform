CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    migration_id character varying(150) NOT NULL,
    product_version character varying(32) NOT NULL,
    CONSTRAINT pk___ef_migrations_history PRIMARY KEY (migration_id)
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE TABLE artists (
        id uuid NOT NULL,
        name character varying(200) NOT NULL,
        slug character varying(200) NOT NULL,
        bio character varying(2000),
        avatar_url character varying(2048),
        theme_json jsonb NOT NULL DEFAULT ('{}'::jsonb),
        dsp_ids_json jsonb NOT NULL DEFAULT ('{}'::jsonb),
        created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        CONSTRAINT pk_artists PRIMARY KEY (id),
        CONSTRAINT "CK_artists_slug_normalized" CHECK (slug = lower(slug))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE TABLE users (
        id uuid NOT NULL,
        email character varying(320) NOT NULL,
        password_hash character varying(1024),
        display_name character varying(200) NOT NULL,
        created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        CONSTRAINT pk_users PRIMARY KEY (id),
        CONSTRAINT "CK_users_email_normalized" CHECK (email = lower(email))
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE TABLE artist_members (
        id uuid NOT NULL,
        artist_id uuid NOT NULL,
        user_id uuid NOT NULL,
        role character varying(16) NOT NULL,
        status character varying(16) NOT NULL,
        invited_by uuid,
        created_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        CONSTRAINT pk_artist_members PRIMARY KEY (id),
        CONSTRAINT "CK_artist_members_role" CHECK (role IN ('Owner', 'Admin', 'Editor', 'Viewer')),
        CONSTRAINT "CK_artist_members_status" CHECK (status IN ('Pending', 'Active', 'Revoked')),
        CONSTRAINT fk_artist_members_artists_artist_id FOREIGN KEY (artist_id) REFERENCES artists (id) ON DELETE RESTRICT,
        CONSTRAINT fk_artist_members_users_invited_by FOREIGN KEY (invited_by) REFERENCES users (id) ON DELETE RESTRICT,
        CONSTRAINT fk_artist_members_users_user_id FOREIGN KEY (user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE TABLE artist_membership_audit_log (
        id uuid NOT NULL,
        artist_id uuid NOT NULL,
        membership_id uuid NOT NULL,
        actor_user_id uuid,
        action character varying(100) NOT NULL,
        old_role character varying(16),
        new_role character varying(16),
        old_status character varying(16),
        new_status character varying(16),
        occurred_at timestamp with time zone NOT NULL DEFAULT (CURRENT_TIMESTAMP),
        CONSTRAINT pk_artist_membership_audit_log PRIMARY KEY (id),
        CONSTRAINT "CK_artist_membership_audit_log_new_role" CHECK (new_role IS NULL OR new_role IN ('Owner', 'Admin', 'Editor', 'Viewer')),
        CONSTRAINT "CK_artist_membership_audit_log_new_status" CHECK (new_status IS NULL OR new_status IN ('Pending', 'Active', 'Revoked')),
        CONSTRAINT "CK_artist_membership_audit_log_old_role" CHECK (old_role IS NULL OR old_role IN ('Owner', 'Admin', 'Editor', 'Viewer')),
        CONSTRAINT "CK_artist_membership_audit_log_old_status" CHECK (old_status IS NULL OR old_status IN ('Pending', 'Active', 'Revoked')),
        CONSTRAINT fk_artist_membership_audit_log_artist_memberships_membership_id FOREIGN KEY (membership_id) REFERENCES artist_members (id) ON DELETE RESTRICT,
        CONSTRAINT fk_artist_membership_audit_log_artists_artist_id FOREIGN KEY (artist_id) REFERENCES artists (id) ON DELETE RESTRICT,
        CONSTRAINT fk_artist_membership_audit_log_users_actor_user_id FOREIGN KEY (actor_user_id) REFERENCES users (id) ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE INDEX ix_artist_members_artist_id ON artist_members (artist_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE UNIQUE INDEX ix_artist_members_artist_id_user_id ON artist_members (artist_id, user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE INDEX ix_artist_members_invited_by ON artist_members (invited_by);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE INDEX ix_artist_members_user_id ON artist_members (user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE INDEX ix_artist_membership_audit_log_actor_user_id ON artist_membership_audit_log (actor_user_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE INDEX ix_artist_membership_audit_log_artist_id ON artist_membership_audit_log (artist_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE INDEX ix_artist_membership_audit_log_membership_id ON artist_membership_audit_log (membership_id);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE UNIQUE INDEX ix_artists_slug ON artists (slug);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    CREATE UNIQUE INDEX ix_users_email ON users (email);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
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
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "migration_id" = '20261215222734_InitialIdentityTenancyBaseline') THEN
    INSERT INTO "__EFMigrationsHistory" (migration_id, product_version)
    VALUES ('20261215222734_InitialIdentityTenancyBaseline', '10.0.7');
    END IF;
END $EF$;
COMMIT;
