CREATE TABLE [dbo].[admission_medicines] (
    [admission_medicine_id] INT             IDENTITY (1, 1) NOT NULL,
    [admission_id]          INT             NOT NULL,
    [medicine_id]           INT             NOT NULL,
    [quantity]              INT             DEFAULT ((1)) NOT NULL,
    [unit_price]            DECIMAL (10, 2) NOT NULL,
    [date_added]            DATETIME        DEFAULT (getdate()) NOT NULL,
    [dose]                  NVARCHAR (50)   NULL,
    [route]                 NVARCHAR (50)   NULL,
    [frequency]             NVARCHAR (50)   NULL,
    [start_date]            DATE            NULL,
    [end_date]              DATE            NULL,
    [administration_time]   TIME (0)        NULL,
    PRIMARY KEY CLUSTERED ([admission_medicine_id] ASC),
    FOREIGN KEY ([admission_id]) REFERENCES [dbo].[admissions] ([admission_id]),
    FOREIGN KEY ([medicine_id]) REFERENCES [dbo].[Medicines] ([medicine_id])
);

