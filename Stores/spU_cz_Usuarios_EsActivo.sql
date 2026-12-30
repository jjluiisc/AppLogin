USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <25/12/2026>
-- Description:	<Actualiza valor EsActivo>
-- =============================================
-- EXEC [spU_cz_Usuarios_EsActivo] 1, true
-- EXEC [spU_cz_Usuarios_EsActivo] 1, false
CREATE PROCEDURE [dbo].[spU_cz_Usuarios_EsActivo] 
	-- Add the parameters for the stored procedure here
	@IdUsuario INT,
	@EsActivo BIT 
AS
BEGIN
	UPDATE dbo.Usuarios SET EsActivo = @EsActivo WHERE IdUsuario = @IdUsuario 
END