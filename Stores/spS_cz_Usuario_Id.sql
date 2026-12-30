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
-- EXEC [spS_cz_Usuario_Id] 1
CREATE PROCEDURE [dbo].[spS_cz_Usuario_Id] 
	-- Add the parameters for the stored procedure here
	@IdUsuario INT
AS
BEGIN
	SELECT IdUsuario, Compania, Usuario, Password, Nombre, EsActivo FROM dbo.Usuarios WHERE IdUsuario = @IdUsuario AND EsActivo = 1 
END
