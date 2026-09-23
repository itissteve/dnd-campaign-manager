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

**Data:** a SQL database with tables for Campaigns, Sessions, Characters, NPCs, Locations, and Items, plus a join table for which character is carrying which item. Data access will use EF Core.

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

## Status

Planning. No code yet.
