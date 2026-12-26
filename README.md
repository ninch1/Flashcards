# Flashcard

A Flashcards console app where you can create stack of flashcards and practice them in study area.

## General structure:
The program is split into 3 sections: Stacks, Flashcards, and Study Area.
### 1. Stacks 
User can create Stacks which groups Flashcards together.
In this section user can manage their Stacks.
### 2. Flashcards 
User can create Flashcards with questions, answers and assign them to speicifc Stack.
In this section user can manage their Flashcards.

### 3. Study Area 
User can choose which Stack to study and mark if they guessed the answer correctly or not, which will give them score. Each study session is stored in database.

## Core architectural decisions
In databse I gave Flashcards and Study Sesssions Cascading delete for Stack, since if Stack gets deleted we don't want to have unassigned flashcards and sessions.

To create correctly indexed listings of Flashcards and Stacks initially I used ```ROW_NUMBER()``` function of PostgreSQL. But later on to make code simpler I switched to index of their lists.

## Run program
To run this program you need **.NET 11 SDK**. You have to create a **PostgreSQL database and provide connection string** to configuration via appsettings.json or user-secrets.

Connection string example: ```"ConnectionStrings:DefaultConnection" = "Host=localhost;Port=5432;Database=flashcards;Username=postgres;Password=YOUR_PASSWORD"```

To run the program use the following command: ```dotnet run```