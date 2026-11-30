CREATE TABLE [dbo].[diagnoses] (
    [diagnosis_id]   INT             IDENTITY (1, 1) NOT NULL,
    [admission_id]   INT             NOT NULL,
    [diagnosis]      NVARCHAR (500)  NOT NULL,
    [diagnosis_type] NVARCHAR (30)   NOT NULL,
    [doctor_id]      INT             NOT NULL,
    [severity]       NVARCHAR (20)   NOT NULL,
    [notes]          NVARCHAR (1000) NULL,
    [created_at]     DATETIME        CONSTRAINT [DF_diagnoses_created_at] DEFAULT (getdate()) NOT NULL,
    CONSTRAINT [PK_diagnoses] PRIMARY KEY CLUSTERED ([diagnosis_id] ASC),
    CONSTRAINT [FK_diagnoses_admissions] FOREIGN KEY ([admission_id]) REFERENCES [dbo].[admissions] ([admission_id]),
    CONSTRAINT [FK_diagnoses_doctors] FOREIGN KEY ([doctor_id]) REFERENCES [dbo].[doctors] ([doctor_id])
);

