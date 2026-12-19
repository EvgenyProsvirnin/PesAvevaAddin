-- DROP SCHEMA dbo;

CREATE SCHEMA dbo;
-- AvevaTaskManager.dbo.ErrorLogs определение

-- Drop table

-- DROP TABLE AvevaTaskManager.dbo.ErrorLogs;

CREATE TABLE AvevaTaskManager.dbo.ErrorLogs (
	ErrorID int IDENTITY(1,1) NOT NULL,
	Number int NULL,
	Message nvarchar(MAX) COLLATE Cyrillic_General_CI_AS NULL,
	Line int NULL,
	ProcedureName nvarchar(MAX) COLLATE Cyrillic_General_CI_AS NULL,
	Username nvarchar(MAX) COLLATE Cyrillic_General_CI_AS NULL,
	CONSTRAINT ErrorLogs_PK PRIMARY KEY (ErrorID)
);


-- AvevaTaskManager.dbo.TaskTable определение

-- Drop table

-- DROP TABLE AvevaTaskManager.dbo.TaskTable;

CREATE TABLE AvevaTaskManager.dbo.TaskTable (
	TaskID int IDENTITY(1,1) NOT NULL,
	DateCreate datetime2(0) NOT NULL,
	DateChange datetime2(0) NOT NULL,
	IsActive bit DEFAULT 1 NOT NULL,
	Description nvarchar(MAX) COLLATE Cyrillic_General_CI_AS NOT NULL,
	AvevaElementReferenceP1 int DEFAULT 0 NOT NULL,
	AvevaElementReferenceP2 int DEFAULT 0 NOT NULL,
	CONSTRAINT TaskTable_PK PRIMARY KEY (TaskID)
);

CREATE PROCEDURE dbo.CloseTask
@TaskID INT
AS 
BEGIN
	SET NOCOUNT ON;
	
	--стандартные параметры
	DECLARE
		@IsActive BIT = CAST(0 AS BIT),
		@DateChange DATETIME2 = CAST(SYSDATETIME() AS DATE);

	BEGIN TRY
		BEGIN TRANSACTION;
	
		UPDATE dbo.TaskTable
		SET DateChange = @DateChange, 
			IsActive = @IsActive
		WHERE dbo.TaskTable.TaskID = @TaskID;
	
		SELECT 
			CAST(1 AS BIT) AS Status, 
			CAST('Success' AS NVARCHAR(MAX)) AS Message,
			*
		FROM dbo.TaskTable
		WHERE dbo.TaskTable.TaskID = @TaskID;
		
		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
	
		INSERT INTO dbo.ErrorLogs(Number, Message, Line, ProcedureName, Username)
		VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), ERROR_LINE(), ERROR_PROCEDURE(), ORIGINAL_LOGIN());
		SELECT CAST(0 AS BIT) AS Status, CAST(ERROR_MESSAGE() AS NVARCHAR(MAX)) AS Message;
		
	END CATCH
	
END;

CREATE   PROCEDURE dbo.CreateTask
@Description NVARCHAR(MAX),
@AvevaReferencePart1 INT,
@AvevaReferencePart2 INT
AS 
BEGIN
	SET NOCOUNT ON;
	
	--стандартные параметры
	DECLARE 
		@DateCreate DATETIME2 = CAST(SYSDATETIME() AS DATE),
	    @DateChange DATETIME2 = CAST(SYSDATETIME() AS DATE),
		@IsActive BIT = CAST(1 AS BIT);

	BEGIN TRY
		BEGIN TRANSACTION;
		INSERT INTO dbo.TaskTable (DateCreate, DateChange, IsActive, Description, AvevaElementReferenceP1, AvevaElementReferenceP2)
		VALUES(@DateCreate, @DateChange, @IsActive, @Description, @AvevaReferencePart1, @AvevaReferencePart2)
		COMMIT TRANSACTION;
		SELECT CAST(1 AS BIT) AS Status, CAST('Success' AS NVARCHAR(MAX)) AS Message;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
	
		INSERT INTO dbo.ErrorLogs(Number, Message, Line, ProcedureName, Username)
		VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), ERROR_LINE(), ERROR_PROCEDURE(), ORIGINAL_LOGIN());
		SELECT CAST(0 AS BIT) AS Status, CAST(ERROR_MESSAGE() AS NVARCHAR(MAX)) AS Message;
	END CATCH
END;

CREATE PROCEDURE dbo.GetTasksProcedure
AS
BEGIN
SELECT *
FROM dbo.TaskTable;
END;

CREATE PROCEDURE dbo.OpenTask
@TaskID INT
AS 
BEGIN
	SET NOCOUNT ON;
	
	--стандартные параметры
	DECLARE
		@IsActive BIT = CAST(1 AS BIT),
		@DateChange DATETIME2 = CAST(SYSDATETIME() AS DATE);

	BEGIN TRY
		BEGIN TRANSACTION;
	
		UPDATE dbo.TaskTable
		SET DateChange = @DateChange, 
			IsActive = @IsActive
		WHERE dbo.TaskTable.TaskID = @TaskID;
	
		SELECT 
			CAST(1 AS BIT) AS Status, 
			CAST('Success' AS NVARCHAR(MAX)) AS Message,
			*
		FROM dbo.TaskTable
		WHERE dbo.TaskTable.TaskID = @TaskID;
		
		COMMIT TRANSACTION;
	END TRY
	BEGIN CATCH
		IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
	
		INSERT INTO dbo.ErrorLogs(Number, Message, Line, ProcedureName, Username)
		VALUES (ERROR_NUMBER(), ERROR_MESSAGE(), ERROR_LINE(), ERROR_PROCEDURE(), ORIGINAL_LOGIN());
		SELECT CAST(0 AS BIT) AS Status, CAST(ERROR_MESSAGE() AS NVARCHAR(MAX)) AS Message;
		
	END CATCH
	
END;