CREATE TABLE [dbo].[payments] (
    [payment_id]       INT             IDENTITY (1, 1) NOT NULL,
    [admission_id]     INT             NOT NULL,
    [payment_type]     VARCHAR (20)    NOT NULL,
    [amount]           DECIMAL (10, 2) NOT NULL,
    [payment_datetime] DATETIME        DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([payment_id] ASC)
);


GO
CREATE NONCLUSTERED INDEX [IX_payments_admission_id]
    ON [dbo].[payments]([admission_id] ASC);

