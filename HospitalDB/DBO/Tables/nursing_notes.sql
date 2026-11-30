CREATE TABLE [dbo].[nursing_notes] (
    [note_id]       INT            IDENTITY (1, 1) NOT NULL,
    [admission_id]  INT            NOT NULL,
    [nurse_id]      INT            NOT NULL,
    [note_datetime] DATETIME       NOT NULL,
    [focus_problem] NVARCHAR (255) NULL,
    [data_text]     NVARCHAR (MAX) NULL,
    [action_text]   NVARCHAR (MAX) NULL,
    [response_text] NVARCHAR (MAX) NULL,
    [status]        NVARCHAR (50)  NULL,
    [date_recorded] DATETIME       DEFAULT (getdate()) NOT NULL,
    PRIMARY KEY CLUSTERED ([note_id] ASC),
    CONSTRAINT [FK_nursing_notes_admissions] FOREIGN KEY ([admission_id]) REFERENCES [dbo].[admissions] ([admission_id]),
    CONSTRAINT [FK_nursing_notes_nurses] FOREIGN KEY ([nurse_id]) REFERENCES [dbo].[nurses] ([nurse_id])
);

