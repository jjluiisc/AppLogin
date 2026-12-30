USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <26/12/2026>
-- Description:	<Inserta informacion>
-- =============================================
/*
DECLARE @FechaActual DATETIME =  GETDATE()
EXEC [spI_cz_Informacion] '0.1.0', @FechaActual, 'ACTIVO', 'Pimera version liberada'
*/
ALTER PROCEDURE [dbo].[spI_cz_Informacion] 
	-- Add the parameters for the stored procedure here
	@Version VARCHAR(10),
	@FechaLiberacion DATETIME,
	@Estatus VARCHAR(32),
	@Observaciones VARCHAR(512) = NULL
AS
BEGIN
	INSERT INTO dbo.Informacion (Version, FechaLiberacion, Estatus,Observaciones,EsActivo) VALUES(@Version, @FechaLiberacion, @Estatus,@Observaciones,1)

	SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdInformacion;
END

