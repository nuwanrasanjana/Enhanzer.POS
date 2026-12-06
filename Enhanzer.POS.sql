
/*
    Project      : Enhanzer POS
    Database     : EnhanzerPOS
    ORM          : Entity Framework Core
    Approach     : Code First with Migrations

    This script creates the database and the
    Location_Details table.
*/

-- Create Database
CREATE DATABASE EnhanzerPOS;
GO

-- Select Database
USE EnhanzerPOS;
GO

-- Create Location_Details Table
CREATE TABLE Location_Details
(
    Id UNIQUEIDENTIFIER NOT NULL,
    LocationCode NVARCHAR(50) NOT NULL,
    LocationName NVARCHAR(100) NOT NULL,

    CONSTRAINT PK_Location_Details PRIMARY KEY (Id)
);
GO
