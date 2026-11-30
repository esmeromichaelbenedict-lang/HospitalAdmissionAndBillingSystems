CREATE TABLE [dbo].[admission_services] (
    [admission_service_id] INT             IDENTITY (1, 1) NOT NULL,
    [admission_id]         INT             NOT NULL,
    [ServiceID]            INT             NOT NULL,
    [price]                DECIMAL (10, 2) NOT NULL,
    PRIMARY KEY CLUSTERED ([admission_service_id] ASC),
    FOREIGN KEY ([admission_id]) REFERENCES [dbo].[admissions] ([admission_id]),
    FOREIGN KEY ([ServiceID]) REFERENCES [dbo].[Services] ([ServiceID])
);

