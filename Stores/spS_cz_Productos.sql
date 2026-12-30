USE [zorro]
GO
/****** Objeto: StoredProcedure [dbo].[spS_cz_Productos] Fecha de script: 25/12/2026 03:53:04 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <23/12/2026>
-- Description:	<Selecciona prducto por Id>
-- =============================================
-- EXEC [spS_cz_Productos] 
ALTER PROCEDURE [dbo].[spS_cz_Productos] 
	-- Add the parameters for the stored procedure here
AS
BEGIN
	SELECT Id, Nombre FROM dbo.Productos 
END