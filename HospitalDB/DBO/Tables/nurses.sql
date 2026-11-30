CREATE TABLE [dbo].[nurses] (
    [nurse_id]   INT           IDENTITY (1, 1) NOT NULL,
    [nurse_name] VARCHAR (100) NOT NULL,
    [ward_id]    INT           NOT NULL,
    [user_id]    INT           NULL,
    [is_active]  BIT           CONSTRAINT [DF_nurses_active] DEFAULT ((1)) NOT NULL,
    PRIMARY KEY CLUSTERED ([nurse_id] ASC),
    CONSTRAINT [FK_nurses_users] FOREIGN KEY ([user_id]) REFERENCES [dbo].[Users] ([UserID]),
    CONSTRAINT [FK_nurses_wards] FOREIGN KEY ([ward_id]) REFERENCES [dbo].[wards] ([ward_id])
);

