USE [zorro]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Jose Luis  Casarez Velazquez>
-- Create date: <25/12/2026>
-- Description:	<Selecciona usuarios paginados>
-- =============================================
-- EXEC [spS_cz_Usuarios_Paginacion] 1, 10, 'jose'
ALTER PROCEDURE [dbo].[spS_cz_Usuarios_Paginacion] 
	-- Add the parameters for the stored procedure here
	@PageNumber INT,
    @PageSize   INT,
    @Nombre   VARCHAR (50) = null
AS
BEGIN
	
	SET NOCOUNT ON;

    --IF @PageNumber < 1 SET @PageNumber = 1;
    --IF @PageSize   < 1 SET @PageSize   = 10;

    DECLARE @Inicio INT = (@PageNumber - 1) * @PageSize + 1;
    DECLARE @Fin    INT = @PageNumber * @PageSize;

    WITH DatosOrdenados AS (
        SELECT
            IdUsuario,
            Nombre,
            ROW_NUMBER() OVER (ORDER BY IdUsuario ASC) AS RowNum,
            COUNT(*) OVER() AS TotalRegistros
        FROM dbo.Usuarios WHERE Nombre LIKE '%'+ISNULL(@Nombre,'')+'%'
    )

    SELECT
        IdUsuario,
        Nombre,
        TotalRegistros
    FROM DatosOrdenados
    WHERE RowNum BETWEEN @Inicio AND @Fin
    ORDER BY RowNum;

END

