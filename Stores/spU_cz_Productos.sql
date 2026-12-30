USE [zorro]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <23/12/2026>
-- Description:	<Actualiza prducto>
-- =============================================
-- EXEC [spU_cz_Productos] 1,'Chiles Jalapenios'
-- EXEC [spU_cz_Productos] 1,'Chiles Jalapeños'
CREATE PROCEDURE [dbo].[spU_cz_Productos] 
	-- Add the parameters for the stored procedure here
	@Id INT,
	@Nombre VARCHAR(50)
AS
BEGIN
	UPDATE dbo.Productos SET Nombre = @Nombre WHERE Id = @Id 
END
GO