-- Monogate database schema, PostgreSQL 17 v1

BEGIN;

---------------------------------------------------------------------
-- GLOBAL TABLES
---------------------------------------------------------------------

CREATE TABLE app_user (
    id             integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username       varchar(50)  NOT NULL UNIQUE,
    password_hash  text         NOT NULL,
    created_at     timestamptz  NOT NULL DEFAULT now()
);

CREATE TABLE image (
    id                 integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    relative_path      varchar(300) NOT NULL UNIQUE,
    original_file_name varchar(255) NOT NULL,
    content_type       varchar(100) NOT NULL
);

CREATE TABLE card (
    id           integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name         varchar(100) NOT NULL UNIQUE,
    card_type    varchar(20)  NOT NULL,
    description  text         NOT NULL DEFAULT '',
    action_cost  varchar(20)  NOT NULL DEFAULT 'None',
    usage_limit  varchar(20)  NOT NULL DEFAULT 'Unlimited',
    is_starter   boolean      NOT NULL DEFAULT false,
    image_id     integer REFERENCES image(id) ON DELETE SET NULL,
    
	CONSTRAINT ck_card_type CHECK (card_type IN ('Trait','Armor','Weapon','Spell','Trinket','Consumable','Loot')),
    CONSTRAINT ck_card_action_cost CHECK (action_cost IN ('Action','BonusAction','None')),
    CONSTRAINT ck_card_usage_limit CHECK (usage_limit IN ('Unlimited','OncePerFight','ShortRest','LongRest')),
    -- Trait, Trinket and Armor never consume an action
    CONSTRAINT ck_card_passive_no_action CHECK (card_type NOT IN ('Trait','Trinket','Armor') OR action_cost = 'None')
);

CREATE TABLE card_weapon (
    card_id          integer PRIMARY KEY REFERENCES card(id) ON DELETE CASCADE,
    weapon_category  varchar(10) NOT NULL,
    range_kind       varchar(10) NOT NULL,
    on_hit_bonus     varchar(50) NOT NULL, -- e.g. 'STR/AGL; +2'
    range_m          integer,
    max_range_m      integer,
	
    CONSTRAINT ck_card_weapon_category CHECK (weapon_category IN ('Simple','Advanced','Martial')),
    CONSTRAINT ck_card_weapon_range_kind CHECK (range_kind IN ('Melee','Ranged')),
    CONSTRAINT ck_card_weapon_range CHECK (
        (range_kind = 'Melee'  AND range_m IS NULL AND max_range_m IS NULL) OR
        (range_kind = 'Ranged' AND range_m IS NOT NULL AND range_m > 0
                               AND (max_range_m IS NULL OR max_range_m >= range_m))
    )
);

CREATE TABLE card_armor (
    card_id      integer PRIMARY KEY REFERENCES card(id) ON DELETE CASCADE,
    armor_type   varchar(10)  NOT NULL,
    material     varchar(50)  NOT NULL,
    ac_modifier  integer      NOT NULL,
	
    CONSTRAINT ck_card_armor_type CHECK (armor_type IN ('Light','Medium','Heavy'))
);

CREATE TABLE card_spell (
    card_id               integer PRIMARY KEY REFERENCES card(id) ON DELETE CASCADE,
    mana_cost             integer NOT NULL CHECK (mana_cost >= 0),
    casting_time_rounds   integer NOT NULL DEFAULT 1 CHECK (casting_time_rounds >= 1),
    duration_rounds       integer NOT NULL DEFAULT 0 CHECK (duration_rounds >= 0),  -- 0 = instant
    on_hit_bonus          varchar(50),
    range_text            varchar(100)
);

CREATE TABLE race (
    id                 integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name               varchar(50)  NOT NULL UNIQUE,
    description        text         NOT NULL DEFAULT '',
    armor_proficiency  varchar(10)  NOT NULL,
    base_max_hp        integer      NOT NULL CHECK (base_max_hp > 0),
    hit_die_size       integer      NOT NULL CHECK (hit_die_size > 0),
    speed_m            integer      NOT NULL CHECK (speed_m > 0),
    trait_card_id      integer      NOT NULL REFERENCES card(id),
    image_id           integer      REFERENCES image(id) ON DELETE SET NULL,
	
    CONSTRAINT ck_race_armor_proficiency
        CHECK (armor_proficiency IN ('Light','Medium','Heavy'))
);

CREATE TABLE race_weapon_proficiency (
    id               integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    race_id          integer     NOT NULL REFERENCES race(id) ON DELETE CASCADE,
    weapon_category  varchar(10) NOT NULL,
    range_kind       varchar(10) NOT NULL,
	
    CONSTRAINT uq_race_weapon_proficiency UNIQUE (race_id, weapon_category, range_kind),
    CONSTRAINT ck_rwp_category CHECK (weapon_category IN ('Simple','Advanced','Martial')),
    CONSTRAINT ck_rwp_range_kind CHECK (range_kind IN ('Melee','Ranged'))
);

CREATE TABLE race_ability_bonus (
    id         integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    race_id    integer     NOT NULL REFERENCES race(id) ON DELETE CASCADE,
    ability    varchar(4)  NOT NULL,
    bonus      integer     NOT NULL,
    is_choice  boolean     NOT NULL DEFAULT false,  -- true: player picks one of the rows marked as choice
    CONSTRAINT uq_race_ability_bonus UNIQUE (race_id, ability),
    CONSTRAINT ck_rab_ability CHECK (ability IN ('STR','AGL','WIS','CHAR'))
);

CREATE TABLE language (
    id                  integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name                varchar(50) NOT NULL UNIQUE,
    description         text        NOT NULL DEFAULT '',
    spoken_by_race_id   integer     REFERENCES race(id) ON DELETE SET NULL  -- NULL for Infernal
);

CREATE TABLE race_language (
    race_id      integer NOT NULL REFERENCES race(id)     ON DELETE CASCADE,
    language_id  integer NOT NULL REFERENCES language(id) ON DELETE CASCADE,
    is_choice    boolean NOT NULL DEFAULT false,  -- true for Human's extra language
    PRIMARY KEY (race_id, language_id)
);

CREATE TABLE monster (
    id            integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name          varchar(100) NOT NULL UNIQUE,
    monster_type  varchar(20)  NOT NULL,
    description   text         NOT NULL DEFAULT '',
    max_hp        integer      NOT NULL CHECK (max_hp > 0),
    armor_class   integer      NOT NULL DEFAULT 0,
    speed_m       integer      NOT NULL CHECK (speed_m >= 0),
    str           integer      NOT NULL DEFAULT 10,
    agl           integer      NOT NULL DEFAULT 10,
    wis           integer      NOT NULL DEFAULT 10,
    char          integer      NOT NULL DEFAULT 10,
    image_id      integer      REFERENCES image(id) ON DELETE SET NULL,
	
    CONSTRAINT ck_monster_type CHECK (monster_type IN
        ('Beast','Celestial','Construct','Dragon','Demonic',
         'Giant','Humanoid','Plant','Undead','Object'))
);

CREATE TABLE monster_card (
    monster_id  integer NOT NULL REFERENCES monster(id) ON DELETE CASCADE,
    card_id     integer NOT NULL REFERENCES card(id),
    PRIMARY KEY (monster_id, card_id)
);

CREATE TABLE character (
    id                    integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    owner_user_id         integer      NOT NULL REFERENCES app_user(id) ON DELETE CASCADE,
    name                  varchar(100) NOT NULL,
    race_id               integer      NOT NULL REFERENCES race(id),
    level                 integer      NOT NULL DEFAULT 1 CHECK (level >= 1),
    image_id              integer      REFERENCES image(id) ON DELETE SET NULL,
    base_str              integer      NOT NULL CHECK (base_str  BETWEEN 1 AND 100),
    base_agl              integer      NOT NULL CHECK (base_agl  BETWEEN 1 AND 100),
    base_wis              integer      NOT NULL CHECK (base_wis  BETWEEN 1 AND 100),
    base_char             integer      NOT NULL CHECK (base_char BETWEEN 1 AND 100),
    chosen_bonus_ability  varchar(4),   -- Human only
    chosen_language_id    integer      REFERENCES language(id),  -- Human only
    created_at            timestamptz  NOT NULL DEFAULT now(),
    CONSTRAINT ck_character_bonus_ability
        CHECK (chosen_bonus_ability IS NULL OR chosen_bonus_ability IN ('STR','AGL','WIS','CHAR'))
);

CREATE TABLE character_card (
    character_id  integer NOT NULL REFERENCES character(id) ON DELETE CASCADE,
    card_id       integer NOT NULL REFERENCES card(id),
    PRIMARY KEY (character_id, card_id)
);

---------------------------------------------------------------------
-- CAMPAIGN TABLES
---------------------------------------------------------------------

CREATE TABLE c_campaign (
    id             integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name           varchar(100) NOT NULL,
    description    text         NOT NULL DEFAULT '',
    owner_user_id  integer      NOT NULL REFERENCES app_user(id) ON DELETE CASCADE,
    join_code      varchar(12)  NOT NULL UNIQUE,
    created_at     timestamptz  NOT NULL DEFAULT now()
);

CREATE TABLE c_card (
    campaign_id  integer NOT NULL REFERENCES c_campaign(id) ON DELETE CASCADE,
    card_id      integer NOT NULL REFERENCES card(id),
    PRIMARY KEY (campaign_id, card_id)
);

CREATE TABLE c_monster (
    id           integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    campaign_id  integer NOT NULL REFERENCES c_campaign(id) ON DELETE CASCADE,
    monster_id   integer NOT NULL REFERENCES monster(id),
    CONSTRAINT uq_c_monster UNIQUE (campaign_id, monster_id)
);

CREATE TABLE c_character (
    id                    integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    campaign_id           integer     NOT NULL REFERENCES c_campaign(id) ON DELETE CASCADE,
    character_id          integer     NOT NULL REFERENCES character(id)  ON DELETE CASCADE,
    current_hp            integer     NOT NULL,
    temporary_hp          integer     NOT NULL DEFAULT 0 CHECK (temporary_hp >= 0),
    shield_hp             integer     NOT NULL DEFAULT 0 CHECK (shield_hp >= 0),
    remaining_hit_dice    integer     NOT NULL DEFAULT 0 CHECK (remaining_hit_dice >= 0),
    current_mana          integer     NOT NULL DEFAULT 0 CHECK (current_mana >= 0),
    credits               integer     NOT NULL DEFAULT 0 CHECK (credits >= 0),
    death_save_successes  integer     NOT NULL DEFAULT 0 CHECK (death_save_successes BETWEEN 0 AND 3),
    death_save_failures   integer     NOT NULL DEFAULT 0 CHECK (death_save_failures  BETWEEN 0 AND 3),
    status                varchar(15) NOT NULL DEFAULT 'Alive',
    CONSTRAINT uq_c_character UNIQUE (campaign_id, character_id),
    CONSTRAINT ck_c_character_status
        CHECK (status IN ('Alive','Unconscious','Stabilized','Dead'))
);

CREATE TABLE c_character_card (
    id              integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    c_character_id  integer     NOT NULL REFERENCES c_character(id) ON DELETE CASCADE,
    card_id         integer     NOT NULL REFERENCES card(id),
    source          varchar(10) NOT NULL DEFAULT 'Starter',
    is_wielded      boolean     NOT NULL DEFAULT false,
    is_worn         boolean     NOT NULL DEFAULT false,
    is_used         boolean     NOT NULL DEFAULT false,
    CONSTRAINT ck_c_character_card_source CHECK (source IN ('Starter','DM'))
);

CREATE TABLE c_encounter (
    id                     integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    campaign_id            integer      NOT NULL REFERENCES c_campaign(id) ON DELETE CASCADE,
    name                   varchar(100) NOT NULL,
    status                 varchar(15)  NOT NULL DEFAULT 'Planned',
    round_number           integer      NOT NULL DEFAULT 0 CHECK (round_number >= 0),
    current_turn_token_id  integer,     -- FK added below (circular reference with c_token)
    grid_width             integer      NOT NULL DEFAULT 20 CHECK (grid_width  > 0),
    grid_height            integer      NOT NULL DEFAULT 20 CHECK (grid_height > 0),
    CONSTRAINT ck_c_encounter_status
        CHECK (status IN ('Planned','Preparation','Active','Finished'))
);

CREATE TABLE c_token (
    id                  integer GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    encounter_id        integer      NOT NULL REFERENCES c_encounter(id) ON DELETE CASCADE,
    c_character_id      integer      REFERENCES c_character(id) ON DELETE CASCADE,
    c_monster_id        integer      REFERENCES c_monster(id)   ON DELETE CASCADE,
    display_name        varchar(100) NOT NULL,
    q                   integer      NOT NULL,   -- axial coordinate
    r                   integer      NOT NULL,   -- axial coordinate
    image_id            integer      REFERENCES image(id) ON DELETE SET NULL,
    current_hp          integer,                 -- monsters only, NULL for players
    initiative          integer,
    action_used         boolean      NOT NULL DEFAULT false,
    bonus_action_used   boolean      NOT NULL DEFAULT false,
    movement_used_m     integer      NOT NULL DEFAULT 0 CHECK (movement_used_m >= 0),
    -- exactly one of character / monster
    CONSTRAINT ck_c_token_owner
        CHECK (num_nonnulls(c_character_id, c_monster_id) = 1),
    -- only monsters carry their HP on the token
    CONSTRAINT ck_c_token_hp
        CHECK (c_character_id IS NULL OR current_hp IS NULL),
    CONSTRAINT uq_c_token_position UNIQUE (encounter_id, q, r)
);

ALTER TABLE c_encounter
    ADD CONSTRAINT fk_c_encounter_current_turn_token
    FOREIGN KEY (current_turn_token_id) REFERENCES c_token(id) ON DELETE SET NULL;

-- one token per player character in an encounter
CREATE UNIQUE INDEX uq_c_token_encounter_character
    ON c_token (encounter_id, c_character_id)
    WHERE c_character_id IS NOT NULL;

---------------------------------------------------------------------
-- INDEXES ON FOREIGN KEYS (PostgreSQL does not create them automatically)
---------------------------------------------------------------------

CREATE INDEX ix_card_image              ON card (image_id);
CREATE INDEX ix_race_trait_card         ON race (trait_card_id);
CREATE INDEX ix_monster_card_card       ON monster_card (card_id);
CREATE INDEX ix_character_owner         ON character (owner_user_id);
CREATE INDEX ix_character_race          ON character (race_id);
CREATE INDEX ix_character_card_card     ON character_card (card_id);
CREATE INDEX ix_c_campaign_owner        ON c_campaign (owner_user_id);
CREATE INDEX ix_c_card_card             ON c_card (card_id);
CREATE INDEX ix_c_character_character   ON c_character (character_id);
CREATE INDEX ix_c_character_card_char   ON c_character_card (c_character_id);
CREATE INDEX ix_c_encounter_campaign    ON c_encounter (campaign_id);
CREATE INDEX ix_c_token_encounter       ON c_token (encounter_id);
CREATE INDEX ix_c_token_c_monster       ON c_token (c_monster_id);
CREATE INDEX ix_c_encounter_log_enc     ON c_encounter_log (encounter_id, created_at);

COMMIT;