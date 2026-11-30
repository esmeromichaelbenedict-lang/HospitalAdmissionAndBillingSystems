CREATE TABLE [dbo].[Services] (
    [ServiceID]   INT             IDENTITY (1, 1) NOT NULL,
    [ServiceName] VARCHAR (100)   NOT NULL,
    [Price]       DECIMAL (10, 2) NOT NULL,
    [Category]    VARCHAR (30)    NULL,
    PRIMARY KEY CLUSTERED ([ServiceID] ASC)
);

