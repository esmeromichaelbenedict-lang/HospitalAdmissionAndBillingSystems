CREATE TABLE [dbo].[wards] (
    [ward_id]   INT          IDENTITY (1, 1) NOT NULL,
    [ward_name] VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([ward_id] ASC),
    UNIQUE NONCLUSTERED ([ward_name] ASC)
);

