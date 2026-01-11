# Introduction
This document provides an overview of the events, methods, and types that Tankard exposes for mod developers.

# Events
## General
These events aren't categorized.

| Event Name | Description | Parameters |
|------------|-------------|------------|
| OnLibraryLoaded | Triggered when the Tankard library is fully loaded. | None |
| BeforeGameBooted | Triggered before the game triggers post-boot behavior. | None |
| AfterGameBooted | Triggered after the game has completed post-boot behavior. | None |
| OnSettingsChanged | Triggered when the main game settings are changed. | settingName: string, newValue: dynamic |


## Main Menu
These events are only triggered while the player is in the main menu.

| Event Name | Description | Parameters |
|------------|-------------|------------|
| OnEnterMainMenu | Triggered when the player enters the main menu. | None |
| OnEnterSubMainMenu | Triggered when the player enters a submenu from the main menu. | subMenuName: string |
| OnExitSubMainMenu | Triggered when the player exits a submenu back to the main menu. | None |

## In Game
These events are only triggered while the player is loaded into a level.

### Level
These events are related to the level/tavern itself.

| Event Name | Description | Parameters |
|------------|-------------|------------|
| OnLevelLoaded | Triggered when a level is fully loaded. | levelName: string |
| OnLevelBegin | Triggered when the player clicks to continue to enter the level after loading. | None |
| OnLevelQuit | Triggered when the player chooses to quit the level. | None |
| OnLevelSettingsChanged | Triggered when the level settings are changed. | settingName: string, newValue: dynamic |
| OnTimeScaleChanged | Triggered when the game's time scale is changed. | newTimeScale: float |
| OnEnterPauseMenu | Triggered when the player opens the pause menu. | None |
| OnExitPauseMenu | Triggered when the player closes the pause menu. | None |
| OnCashChanged | Triggered when the player's cash amount changes. | oldCashAmount: int, newCashAmount: int |
| OnRatingChanged | Triggered when the tavern's rating changes. | oldRating: float, newRating: float |
| OnSubRatingChanged | Triggered when a sub-rating (such as Kitchen, Services, Drinks) changes. | subRatingType: string, oldSubRating: float, newSubRating: float |
| OnEventScheduled | Triggered when a new event is scheduled. | event: GameEvent |
| BeforeEventTriggered | Triggered before a scheduled event occurs. | event: GameEvent |
| OnEventTriggered | Triggered when a scheduled event occurs. | event: GameEvent |

### Actors
These events are related to actors (patrons and staff).

| Event Name | Description | Parameters |
|------------|-------------|------------|
| BeforePatronSpawn | Triggered before a patron is spawned in the level. | patron: Patron |
| OnPatronSpawn | Triggered when a patron is spawned in the level. | patron: Patron |
| BeforeStaffSpawn | Triggered before a staff member is spawned in the level. | staff: Staff |
| OnStaffSpawn | Triggered when a staff member is spawned in the level. | staff: Staff |
| BeforeJobAssigned | Triggered before an actor is assigned a job. | actor: Actor, job: Job |
| OnJobAssigned | Triggered when an actor is assigned a job. | actor: Actor, job: Job |
| BeforeJobCompleted | Triggered before an actor completes a job. | actor: Actor, job: Job |
| OnJobCompleted | Triggered when an actor completes a job. | actor: Actor, job: Job |
| BeforeJobFailed | Triggered before an actor fails a job. | actor: Actor, job: Job |
| OnJobFailed | Triggered when an actor fails a job. | actor: Actor, job: Job |

### Items
These events are related to items within the level.

| Event Name | Description | Parameters |
|------------|-------------|------------|
| BeforeItemSpawn | Triggered before an item is spawned in the level. | item: Item |
| OnItemSpawn | Triggered when an item is spawned in the level. | item: Item |
| BeforeItemPickedUp | Triggered before an item is picked up by an actor. | item: Item, actor: Actor |
| OnItemPickedUp | Triggered when an item is picked up by an actor. | item: Item, actor: Actor |
| BeforeItemDropped | Triggered before an item is dropped by an actor. | item: Item, actor: Actor |
| OnItemDropped | Triggered when an item is dropped by an actor. | item: Item, actor: Actor |
| BeforeItemUsed | Triggered before an item is used by an actor. | item: Item, actor: Actor |
| OnItemUsed | Triggered when an item is used by an actor. | item: Item, actor: Actor |
| BeforeItemEnterInventory | Triggered before an item enters an inventory. | item: Item, inventory: Inventory |
| OnItemEnterInventory | Triggered when an item enters an inventory. | item: Item, inventory: Inventory |
| BeforeItemExitInventory | Triggered before an item exits an inventory. | item: Item, inventory: Inventory |
| OnItemExitInventory | Triggered when an item exits an inventory. | item: Item, inventory: Inventory |

### Build Mode
These events are only triggered while the player is in build mode.

| Event Name | Description | Parameters |
|------------|-------------|------------|
| OnEnterBuildMode | Triggered when the player enters build mode. | None |
| OnExitBuildMode | Triggered when the player exits build mode. | None |
| OnPlaceObject | Triggered when the player places an object in build mode. | object: Buildable |
| OnRemoveObject | Triggered when the player removes an object in build mode. | object: Buildable |

# Methods
Methods are organized by the Tankard manager they belong to.

## UIManager
| Method Name | Description | Parameters | Returns |
|-------------|-------------|------------|---------|
