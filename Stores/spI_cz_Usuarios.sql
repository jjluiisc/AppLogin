USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <25/12/2026>
-- Description:	<Inserta usuario>
-- =============================================
-- EXEC [spI_cz_Usuarios] '01', 'lcasarez', '123456', 'Jose Luis Casraez Velazquez'
ALTER PROCEDURE [dbo].[spI_cz_Usuarios] 
	-- Add the parameters for the stored procedure here
	@Compania VARCHAR(10),
	@Usuario VARCHAR(15),
	@Password VARCHAR(32),
	@Nombre VARCHAR(50) = NULL
AS
BEGIN
	INSERT INTO dbo.Usuarios (Compania, Usuario, Password,Nombre,EsActivo) VALUES(@Compania, @Usuario, @Password,@Nombre,1)

	SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdUsuario;
END

