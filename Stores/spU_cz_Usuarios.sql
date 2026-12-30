USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <25/12/2026>
-- Description:	<Actualiza usuario>
-- =============================================
-- EXEC [spU_cz_Usuarios] 2
-- EXEC [spU_cz_Usuarios] 2, '54321'
-- EXEC [spU_cz_Usuarios] 2, '123456'
CREATE PROCEDURE [dbo].[spU_cz_Usuarios] 
	-- Add the parameters for the stored procedure here
	@IdUsuario INT,
	@Password VARCHAR(32) = NULL,
	@Nombre VARCHAR(50) = NULL
AS
BEGIN
	UPDATE dbo.Usuarios SET Password = ISNULL(@Password,Password), Nombre = ISNULL(@Nombre, Nombre) WHERE IdUsuario = @IdUsuario 
END