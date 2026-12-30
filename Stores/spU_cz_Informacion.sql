USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <26/12/2026>
-- Description:	<Inserta informacion>
-- =============================================
/*
EXEC [spU_cz_Informacion] 1
EXEC [spU_cz_Informacion] 1, 'TERMINADO'
EXEC [spU_cz_Informacion] 1, 'ACTIVO'
*/
CREATE PROCEDURE [dbo].[spU_cz_Informacion] 
	-- Add the parameters for the stored procedure here
	@IdInformacion INT,
	@Estatus VARCHAR(32) = NULL,
	@Observaciones VARCHAR(512) = NULL
AS
BEGIN
	UPDATE dbo.Informacion SET Estatus = ISNULL(@Estatus,Estatus), Observaciones = ISNULL(@Observaciones,Observaciones) WHERE IdInformacion = @IdInformacion
END
