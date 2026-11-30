CREATE TABLE [dbo].[doctors] (
    [doctor_id]        INT             IDENTITY (1, 1) NOT NULL,
    [doctor_name]      VARCHAR (100)   NOT NULL,
    [specialization]   VARCHAR (100)   NULL,
    [consultation_fee] DECIMAL (10, 2) NOT NULL,
    [doctor_type]      VARCHAR (20)    CONSTRAINT [DF_doctors_type] DEFAULT ('Attending') NOT NULL,
    PRIMARY KEY CLUSTERED ([doctor_id] ASC),
    CONSTRAINT [CK_doctors_type] CHECK ([doctor_type]='Attending' OR [doctor_type]='Resident')
);

