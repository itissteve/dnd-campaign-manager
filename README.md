# DnD Campaign Manager

A campaign manager for tabletop games, aimed mostly at DnD. Built with ASP.NET Core MVC for COP4813 Web Application Programming at Santa Fe College.

## Introduction

I have played in a weekly game for a few years and the notes always end up... lacking. Some of it is on scrap paper, some of it is in the group chat or discord, and the rest is whoever happens to remember it. The idea is a web application where a group keeps all of that information in one place and can actually look at it between/during sessions.

## What the application will do

The center of everything in the application is a campaign. A campaign owns its sessions, characters, NPCs, locations, and items. From there the features I plan to implement are:

- A log with the date and a summary of what happened that session
- An NPC directory with names, locations, notes, and who in the party has met them
- A party roster with each player's character and a basic bio section
- Loot and inventory tracking
- A search function across notes, so you can find the name of the guy from four sessions ago

### Two levels of access

The DM sees and edits everything, and players only see what has been revealed to them. That way the DM can write notes ahead of time and flip them visible when players get there. Player editable fields for their own characters are also planned, depending on how that looks to implement.

## Architecture

**Data:** a SQL database with tables for Campaigns, Sessions, Characters, NPCs, Locations, and Items, plus join tables for which character is carrying which item, which NPCs showed up in each session, and which characters were there. Data access will use EF Core.

**Interface:** Razor views with Bootstrap. A campaign dashboard as the landing page, detail pages for sessions or NPCs, and forms for adding and editing records. The user will be manipulating the data on the page, not just reading it.

## Similar sites

- **D&D Beyond** is mostly character sheets and rules content.
- **Kanka** and **World Anvil** are closer to this idea. They are built for heavy worldbuilding though, and there is a lot to learn before you get any value out of them.
- **Obsidian Portal** is the old standby and it shows its age.

This one is smaller and pointed at one thing: the session to session records for a single table.

## Open questions

- Where the data will live (database hosting)
- Image storage. Maps and character art will add another layer to the data model.

## Plan

Start with campaigns, sessions, and NPCs, then add the rest if time allows. Once it comes together I'll use it for my own game to test the features.

## Wireframes

These are the first page designs for the app, built as HTML mockups with Bootstrap. They follow one path through the first slice (campaigns, sessions, and NPCs): open the campaign dashboard, log a session after a game, then look at an NPC who showed up in that session.

### User flow

![User flow diagram](wireframes/0-user-flow.png)

### 1. Campaign Dashboard

The landing page after picking a campaign. It shows the latest session, the party, and recently met NPCs. Hidden NPCs only show up for the DM.

![Campaign dashboard](wireframes/1-campaign-dashboard.png)

### 2. Log a Session

The form filled in after each game, and where most of the data comes in. The example shows the error for a date in the future.

![Log a session form](wireframes/2-log-a-session.png)

- Session #, date, title, and summary are required. Title is 100 characters max.
- Date played uses a custom validation check that rejects future dates.
- NPCs met and Characters present are saved to join tables so the NPC page can use them.
- DM notes stay hidden from players until "Reveal to players" is checked.

### 3. NPC Details (DM view)

Appearances and Met By are built from the session logs, so nothing on this page gets typed in twice.

![NPC details, DM view](wireframes/3-npc-details-dm.png)

### 4. NPC Details (player view)

The same page signed in as a player. The DM Notes box and the Edit button aren't rendered at all.

![NPC details, player view](wireframes/4-npc-details-player.png)

## Prototype

The first working version is in `DndCampaignManager/`. It is built from the ASP.NET Core MVC template (.NET 6) and turns the wireframes above into real pages.

What works so far:

- Campaign dashboard with the last session, the party, and recently met NPCs
- Log a Session form with the required fields, the 100 character title limit, and the custom check that rejects a future date
- Session list and session details, with NPCs met and characters present
- NPC list, NPC details, and an add/edit form. Appearances and Met By are built from the session logs
- DM and player views. The Switch button in the top bar flips between the DM and Pip (a player). Hidden NPCs and DM notes are not rendered for the player until the DM reveals them
- Search across session logs and NPC notes

To run it, open `DndCampaignManager.sln` in Visual Studio, or run `dotnet run --project DndCampaignManager` from the repo folder.

Data is kept in memory for now, so anything added is gone when the app restarts. The sign in is also a stand-in.

## Status

Prototype. Next steps:

- Move the data to a SQL database with EF Core
- Real accounts for the DM and players
- Party bios, loot, and locations
