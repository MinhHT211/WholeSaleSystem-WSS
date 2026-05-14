# Migration command

$env:ASPNETCORE_ENVIRONMENT=["Local"|"Development"|"Production"] Set environment

- $env:ASPNETCORE_ENVIRONMENT="Local"
- $env:ASPNETCORE_ENVIRONMENT="Development"
- $env:ASPNETCORE_ENVIRONMENT="Production"
  add-migration [name] Create a new migration with the specific migration name.
  remove-migration Remove the latest migration.
  update-database Update the database to the latest migration.
  update-database [name] Update the database to a specific migration name point.
  get-migrations Lists all available migrations.
  script-migration Generates a SQL script for all migrations.
  drop-database Drop the database.

########################################################################################################################################################################

# System Management Context

########################################################################################################################################################################

# WSSSystemManagementContext

## Step 1: Init database

EntityFrameworkCore\Add-Migration 00001_initial_system_schema_db -Context WSSSystemManagementContext -OutputDir Migrations\WSS_SystemManagement
EntityFrameworkCore\Add-Migration 00002_add_seeder_system_setting -Context WSSSystemManagementContext -OutputDir Migrations\WSS_SystemManagement

EntityFrameworkCore\Update-database -Context WSSSystemManagementContext
script-migration --context WSSSystemManagementContext -o ..\..\Deployed\InitialDB\SystemManagement\00001_initial_system_schema_db.sql

########################################################################################################################################################################

# Account Management Context

########################################################################################################################################################################

# WSSAccountManagementContext

## Step 1: Init DB

EntityFrameworkCore\Add-Migration 00001_initial_account_schema_db -Context WSSAccountManagementContext -OutputDir Migrations\WSS_AccountManagement

EntityFrameworkCore\Update-database -Context WSSAccountManagementContext
script-migration --context WSSAccountManagementContext -o ..\..\Deployed\InitialDB\AccountManagement\00001_initial_account_schema_db.sql

# Organization Management Context

########################################################################################################################################################################

# WSSOrganizationManagementContext

## Step 1: Init DB

EntityFrameworkCore\Add-Migration 00001_initial_organization_schema_db -Context WSSOrganizationManagementContext -OutputDir Migrations\WSS_OrganizationManagement

EntityFrameworkCore\Update-database -Context WSSOrganizationManagementContext
script-migration --context WSSOrganizationManagementContext -o ..\..\Deployed\InitialDB\OrganizationManagement\00001_initial_account_schema_db.sql
