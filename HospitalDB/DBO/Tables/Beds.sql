CREATE TABLE [dbo].[Beds] (
    [bed_id]     INT             IDENTITY (1, 1) NOT NULL,
    [room_id]    INT             NOT NULL,
    [bed_number] INT             NOT NULL,
    [daily_rate] DECIMAL (10, 2) NOT NULL,
    [status]     VARCHAR (20)    DEFAULT ('Available') NULL,
    PRIMARY KEY CLUSTERED ([bed_id] ASC),
    FOREIGN KEY ([room_id]) REFERENCES [dbo].[rooms] ([room_id])
);

