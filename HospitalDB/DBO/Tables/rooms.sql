CREATE TABLE [dbo].[rooms] (
    [room_id]      INT             IDENTITY (1, 1) NOT NULL,
    [room_number]  VARCHAR (10)    NOT NULL,
    [room_type]    VARCHAR (50)    NOT NULL,
    [daily_rate]   DECIMAL (10, 2) NOT NULL,
    [max_capacity] INT             NULL,
    [ward_id]      INT             NULL,
    PRIMARY KEY CLUSTERED ([room_id] ASC),
    CONSTRAINT [FK_rooms_wards] FOREIGN KEY ([ward_id]) REFERENCES [dbo].[wards] ([ward_id])
);

