CREATE TABLE [dbo].[RoomTransfer] (
    [transfer_id]       INT             IDENTITY (1, 1) NOT NULL,
    [PatientID]         INT             NOT NULL,
    [from_room_id]      INT             NOT NULL,
    [to_room_id]        INT             NOT NULL,
    [transfer_datetime] DATETIME        DEFAULT (getdate()) NULL,
    [transfer_reason]   VARCHAR (255)   NULL,
    [from_bed_id]       INT             NULL,
    [to_bed_id]         INT             NULL,
    [admission_id]      INT             NULL,
    [from_daily_rate]   DECIMAL (10, 2) NULL,
    [to_daily_rate]     DECIMAL (10, 2) NULL,
    PRIMARY KEY CLUSTERED ([transfer_id] ASC),
    FOREIGN KEY ([from_room_id]) REFERENCES [dbo].[rooms] ([room_id]),
    FOREIGN KEY ([PatientID]) REFERENCES [dbo].[Patient] ([PatientID]),
    FOREIGN KEY ([to_room_id]) REFERENCES [dbo].[rooms] ([room_id]),
    CONSTRAINT [FK_RT_fromBed] FOREIGN KEY ([from_bed_id]) REFERENCES [dbo].[Beds] ([bed_id]),
    CONSTRAINT [FK_RT_toBed] FOREIGN KEY ([to_bed_id]) REFERENCES [dbo].[Beds] ([bed_id])
);

