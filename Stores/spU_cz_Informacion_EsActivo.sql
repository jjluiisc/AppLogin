USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <26/12/2026>
-- Description:	<Actualiza valor EsActivo>
-- =============================================
-- EXEC [spU_cz_Informacion_EsActivo] 1, true
-- EXEC [spU_cz_Informacion_EsActivo] 1, false
CREATE PROCEDURE [dbo].[spU_cz_Informacion_EsActivo] 
	-- Add the parameters for the stored procedure here
	@IdInformacion INT,
	@EsActivo BIT 
AS
BEGIN
	UPDATE dbo.Informacion SET EsActivo = @EsActivo WHERE IdInformacion = @IdInformacion 
END

