CREATE TABLE [dbo].[Medicines] (
    [medicine_id]   INT             IDENTITY (1, 1) NOT NULL,
    [category]      VARCHAR (30)    NOT NULL,
    [medicine_name] VARCHAR (100)   NOT NULL,
    [price]         DECIMAL (10, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([medicine_id] ASC)
);

