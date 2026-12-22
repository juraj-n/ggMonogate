# ggMonogate
D&amp;D like Card Game tool for DMs and Players

# Monogate Game Rules

----

## CORE MECHANICS

- All dice rolls happen in real life. The application never rolls dice; it only tracks HP, mana, turn state and cards.
- The DM and the players resolve every roll and effect themselves (trust mechanic).
- The base roll is **1d20 + modifier**.

### Advantage and Disadvantage
- **Advantage:** roll 1d20 twice, the higher number counts.
- **Disadvantage:** roll 1d20 twice, the lower number counts.
- **Inspiration:** the DM can grant a player 1 Point of Inspiration, in a from of a Consumable Card. Playing it gives the player Advantage on their next roll.

### On-Hit Bonus
| Card says     | Meaning                                                          |
|---------------|------------------------------------------------------------------|
| `STR`         | Add the Strength modifier to the roll                            |
| `+2`          | Add 2 to the roll                                                |
| `STR/AGL`     | The player chooses which ability modifier to add                 |
| `STR/AGL; +2` | The player chooses the ability modifier and also adds 2          |

The exact On-Hit Bonuses are defined by the individual cards.

### Armor Class (AC)
- The base AC value is **0**.
- Played Armor cards add their AC modifier.
- AC is used as the modifier of the Defence roll.

----

## ABILITY SCORES

The modifier is calculated as `(Ability Score - 10) / 2`, rounded down.
To make an ability (skill) check, roll **1d20 + the ability modifier**.

| Ability         | Example uses                                                                            |
|-----------------|-----------------------------------------------------------------------------------------|
| Strength   (STR)| Athletics, Survival                                             						|
| Agility    (AGL)| Acrobatics, Sleight of Hand, Stealth                            						|
| Wisdom     (WIS)| Perception, Animal Handling, Arcana, History, Investigation, Medicine, Nature, Religion |
| Charisma  (CHAR)| Deception, Insight, Intimidation, Performance, Persuasion       						|

The listed skills are only examples of what an ability can be used for.
They are not separate stats. The DM decides when a check is needed and which ability applies.

----

## RESTS

- **Short Rest:** after successful short rest the character heals by their hit dice. Mana and other Abilities are refilled based on the role.
- **Long Rest:** the character heals to Max HP and restores all Mana and other Abilities.
- Cards limited to "once per fight / once per rest" become usable again after the matching rest.
- Rests are triggered by the DM.

----

## MISC RULES
1. Races:
	1. Human
	2. Dwarf
	3. Elf
	4. Orc
2. Weapon types:
	1. Simple
	2. Advanced
	3. Martial
3. Armor types:
	1. Light
	2. Medium
	3. Heavy
4. Languages:
	1. Common (spoken by Humans)
	2. Dwarvish (spoken by Dwarves)
	3. Elvish (spoken by Elves)
	4. Orcish (spoken by Orcs)
	5. Infernal (demonic language)
5. Monster types:
	1. Beast
	2. Celestial
	3. Construct
	4. Dragon
	5. Demonic
	6. Giant
	7. Humanoid
	8. Plant
	9. Undead
	10. Object
6. Money: Monogate uses Golden Credits as its currency
7. Time: one Round in encounter takes 6 seconds

----

## CHARACTER

### Basic info:
- Name
- Race
- Level

### Other info:
- Weapon proficiency (e.g Simple Melee Weapon or Martial Weapon)
- Armor proficiency (e.g Light Armor)
- Language

### Abilities:
- STR
- AGL
- WIS
- CHAR

### Stats
- Hit Points:
	- Max HP
	- Current HP
	- Temporary HP
	- Shield
	- Hit Dice (used to heal after the Short Rest)
- Armor Class
- Mana (only Characters whose deck contains Spell cards)
- Speed

### Money
- Number of Credits

### Damage order
Damage is subtracted in this order: **Shield HP -> Temporary HP -> HP**.

- **Temporary HP:** can come from one source at a time. Gaining new Temporary HP overrides the previous value.
- **Shield HP:** stacks. New Shield HP is added to the existing value.

### Death Saving Throws
- Success: 0-3
- Fail: 0-3

When a character drops to 0 HP or less, they roll 1d20 at the start of each of their turns:
- 10 or more: success
- Below 10: fail
- Natural 20: counts as 2 successes
- Natural 1: counts as 2 fails
- 3 successes: the character is stabilized.
- 3 fails: the character dies.

----

## MONSTERS

### Basic Info
- Name (Zombie)
- Type (Undead)

### Stats
- Hit Points:
	- Max HP
	- Current HP
- Armor Class
- Speed

### Abilities
- Same as Character

### Deck
- Every monster has its own deck of cards (weapons, spells, traits...).
- The monsters and their decks are predefined by the system.
- The DM adds monsters to the campaign and later places them as tokens in an encounter.
- The DM controls each monster on its own turn (determined by initiative) and sees the deck of the monster that is currently on turn.

----

## CARDS

- Each card represents something different.
- All cards are predefined by the system. Players choose from them when creating a character, and the DM can give additional cards to players from the card offer menu. A card given by the DM becomes part of the player's deck.
- The **deck** is the character's (or monster's) collection of cards. It works as an inventory.
- At the start of each turn, the player sees all the cards they can play from the deck.

### Overall Card Rules
- Playing a card can consume an **Action** or a **Bonus Action** (given by the card description).
- Consumable cards are deleted from the deck when played.
- Some cards can be limited to once per fight or once per Short/Long Rest.

----

### Trait Card
- Covers permanent effects (e.g. Poison Immunity, Darkvision)
- Contains a description of the effect

----

### Armor Card
- Name
- Armor Proficiency (needed to wear this armor)
- Material
- Armor Class modifier (+number to add to Defence rolls)

Rules:
- Can only be played in the Preparation Round, and does not consume an Action.
- Playing an Armor card switches the worn armor and recalculates the AC.
- A player may play any number of Armor cards in the Preparation Round. Only the last one stays worn.

----

### Weapon Card
- Name
- Weapon Proficiency (needed to wield this weapon)
- On-Hit Bonus (+number to add to Attack rolls e.g. STR/AGL; +2)
- Range (e.g. Melee or 10/20 - where 10 is the range and 20 is the maximum range)

- Action description:
	- For example: Use this weapon to deal 1d6 Slasing damage (Action)
	
Rules:
- In the Preparation Round, playing a weapon card makes it the wielded weapon without consuming an Action.
- During an encounter:
	- Playing the **wielded** weapon consumes an Action and the player makes an Attack roll.
	  The card becomes available again at the start of the player's next turn.
	- Playing a **non-wielded** weapon consumes a Bonus Action and swaps it with the wielded one.

### Spell Cards
- Name
- Mana cost
- Duration (Instant; 2/10 - where 2 means casting time in Rounds and 10 means spell duration in Rounds)
- On-Hit Bonus (+number to add to Attack rolls e.g. WIS)

- Action description:
	- For example: Touch a creature to heal them for 1d4 HP (Bonus Action)
	- For example: Creates a fire cone (3 meters - meaning range) delaing 3d6 damage to all creatures inside the cone

Rules:
- Playing a spell costs mana and an Action or Bonus Action (given by the description).
- A spell can be played again while enough mana and Actions or Bonus Actions remain.
- Spells with a casting time longer than 1 Round: the caster concentrates for the given number of Rounds and ends their turn immediately.
- Having Spell cards in the deck means the character has mana.

----

### Trinket Card
- Rings, amulets, cloaks, boots etc. that grant passive bonuses
- Contains a description of passive bonus

----

### Consumable Card
- Represents a consumable item (e.g. Small Health Potion, Vegetable Soup)
- Contains a description of what it does
- Consumes an Action or Bonus Action (given by the description)
- Is removed from the deck after it is played

### Loot Card
- Miscellaneous items that do not fit another category
- Reusable; consumes an Action or Bonus Action if the description says so
- <!-- Rules for Loot cards will be refined later -->

----

## Encounter

### Preparation Round
- **Turn Order:** each player rolls initiative. The DM rolls for every monster.
- Each player plays one Weapon card of their choice (if they have one). No Action is used.
- Each player plays one Armor card of their choice (if they have one). The AC is calculated.
- Each player places their token on the hex grid.
- The DM does the same for every monster in the encounter.

### Taking a Turn
Each turn a creature has: **1 Action, 1 Bonus Action and Movement** (Speed, 1 cell = 1 meter).
- Play cards from your deck when you have the Action or Bonus Action for them.
- Move your token.
- Press **End Turn** when finished. Players end their own turns, the DM ends the monsters' turns.
- The DM controls monsters on their turn and sees the deck of the current monster.

### Between Turns
- Players manage only their own HP, the DM manages the HP of monsters.
- Check the cards in your deck to plan your next move.

### Attack action
1. The attacker rolls 1d20 and adds the **On-Hit Bonus** of the played card.
2. The defender rolls 1d20 and adds their **Armor Class** modifier (Defence roll).
3. If the attacker's score beats the defender's score, the attack hits.

### Saving throws
- Some abilities say, e.g.: "The target must make a Strength saving throw (DC 15)".
- The target rolls 1d20 and adds the ability modifier.
- If the result beats the DC, the saving throw succeeds and the effect does not happen.

----

## Character Creation

A character is created in four steps. Everything is validated again by the API
when the character is saved. The class is never chosen by the player; it is
calculated from the finished deck.

All characters start at **Level 1**. Level-up is not part of the first version.

----

### Step 1: Name
- The player enters the character's name.

----

### Step 2: Race
The player picks one of the races (Dwarf, Elf, Human).
The race provides the following:

| 						| Dwarf 						| Elf 								| Human 												|
|-----------------------|-------------------------------|-----------------------------------|-------------------------------------------------------|
| Weapon proficiencies 	| Martial Melee, Simple Ranged 	| Martial Ranged, Advanced Melee 	| Advanced Melee, Simple Ranged 						|
| Armor proficiency 	| Heavy 						| Light 							| Medium 												|
| Languages 			| Common, Dwarvish 				| Common, Elvish 					| Common + one chosen from Dwarvish, Elvish, Infernal 	|
| Max HP 				| 8 + STR modifier 				| 6 + STR modifier 					| 6 + STR modifier 										|
| Hit Dice 				| 1d8 + Level 					| 1d6 + Level 						| 1d6 + Level 											|
| Speed 				| 6 m 							| 6 m 								| 6 m 													|
| Ability Score bonus 	| +1 STR 						| +1 WIS, +1 AGL 					| +1 to one chosen from STR, AGL, CHAR 					|
| Trait Card 			| Darkvision 					| Clear Mind 						| Second Wind 											|

----

### Step 3: Ability Scores
- The player enters the character's Ability Scores (to STR, AGL, WIS and CHAR).
1. Roll 4d6
2. Add up the highest 3 rolls
3. Repeate this process 5 times
4. Discard the smallest sum
5. Assign 4 remaining values to Ability Scores

- The racial bonuses from Step 2 are added afterwards.
- The modifier is calculated as `(Ability Score - 10) / 2`, rounded down.

----

### Step 4: Starting Deck
The deck is built from these slots:

1. **Racial Trait Card**: added automatically, not chosen.
2. **1 Armor Card**: chosen by the player, must match the race's Armor proficiency.
3. **1 Weapon Card**: chosen by the player, must match one of the race's Weapon proficiencies.
4. **4 free picks**: any combination of Weapon, Trait, Spell and Consumable cards.

Only cards marked as starter cards are offered during character creation.
The character's Armor Class is calculated from the chosen Armor card.

#### Class
The class is not stored. It is calculated from the cards in the deck and is
only a label, with no effect on the game rules:

| Deck contents 												| Class 		|
|---------------------------------------------------------------|---------------|
| No Spell cards, Melee weapons ≥ Ranged weapons 				| Fighter 		|
| No Spell cards, more Ranged than Melee weapons 				| Ranger 		|
| Spell cards, fewer than the number of Weapon cards 			| Spellcaster	|
| Spell cards, at least as many as the number of Weapon cards 	| Mage 			|

Because the class is calculated, it can change when the DM gives the player new cards.

#### Mana
- A character has mana only if the deck contains at least one Spell card.
- Max Mana = `MANA_BASE + MANA_PER_SPELL × number of Spell cards`.
  <!-- TODO: choose the constants, e.g. 2 and 2 -->
- Max Mana must be at least the Mana cost of the most expensive Spell card in the deck.

----

## Creating new Content

### Cards

1. Add new card constant to Shared.Constants.CardIds
2. Add new seed data about the Card that is being created to Api.Data.Seeds.CardSeed