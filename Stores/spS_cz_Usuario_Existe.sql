USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <25/12/2026>
-- Description:	<Selecciona usuario por Id>
-- =============================================
-- SELECT * FROM Usuarios
-- EXEC [spS_cz_Usuario_Existe] 'lcasarez', '123456'
ALTER PROCEDURE [dbo].[spS_cz_Usuario_Existe] 
	-- Add the parameters for the stored procedure here
	@Usuario VARCHAR(15),
	@Password VARCHAR(32)
AS
BEGIN

	DECLARE @IdUsuario INT = 0

	SELECT @IdUsuario = IdUsuario FROM dbo.Usuarios WHERE Usuario = @Usuario AND Password = @Password AND EsActivo = 1 

	IF @IdUsuario > 0 

		SELECT 'Si existe' AS Respuesta, Usuario, Nombre, @IdUsuario AS IdUsuario FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario

	ELSE 
	    SELECT 'No existe' AS Respuesta, '' AS Usuario, '' AS Nombre, 0 AS IdUsuario

END
