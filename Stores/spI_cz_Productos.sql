USE [zorro]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <23/12/2026>
-- Description:	<Inserta prducto>
-- =============================================
-- EXEC [spI_cz_Productos] 'Chiles Jalapeños'
CREATE PROCEDURE [dbo].[spI_cz_Productos] 
	-- Add the parameters for the stored procedure here
	@Nombre VARCHAR(50)
AS
BEGIN
	INSERT INTO dbo.Productos VALUES(@Nombre)
END
GO