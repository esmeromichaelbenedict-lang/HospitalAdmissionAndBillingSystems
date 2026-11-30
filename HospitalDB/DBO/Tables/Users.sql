CREATE TABLE [dbo].[Users] (
    [UserID]   INT          NOT NULL,
    [Username] VARCHAR (99) NOT NULL,
    [Password] VARCHAR (99) NOT NULL,
    [Role]     VARCHAR (99) NOT NULL,
    PRIMARY KEY CLUSTERED ([UserID] ASC)
);

