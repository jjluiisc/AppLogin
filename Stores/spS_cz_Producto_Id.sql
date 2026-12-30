USE [zorro]
GO


SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <23/12/2026>
-- Description:	<Selecciona prducto por Id>
-- =============================================
-- EXEC [spS_cz_Producto_Id] 1
CREATE PROCEDURE [dbo].[spS_cz_Producto_Id] 
	-- Add the parameters for the stored procedure here
	@Id INT
AS
BEGIN
	SELECT Id, Nombre FROM dbo.Productos WHERE Id = @Id 
END
GO