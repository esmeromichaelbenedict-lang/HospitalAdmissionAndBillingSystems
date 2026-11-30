CREATE TABLE [dbo].[admission_types] (
    [admission_type_id]   INT          IDENTITY (1, 1) NOT NULL,
    [admission_type_name] VARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([admission_type_id] ASC)
);

