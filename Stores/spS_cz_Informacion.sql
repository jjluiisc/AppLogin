USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <27/12/2026>
-- Description:	<Selecciona informacion por estato>
-- =============================================
-- EXEC [spS_cz_Informacion] 'ACTIVO'
ALTER PROCEDURE [dbo].[spS_cz_Informacion] 
	-- Add the parameters for the stored procedure here
	@Estatus VARCHAR(32)
AS
BEGIN
	SELECT TOP 1 IdInformacion, Version, FechaLiberacion, Estatus, Observaciones, EsActivo FROM dbo.Informacion WHERE Estatus = @Estatus  AND EsActivo = 1 ORDER BY IdInformacion
END


