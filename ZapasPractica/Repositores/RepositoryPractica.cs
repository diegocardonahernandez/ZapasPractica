using Microsoft.CodeAnalysis.Elfie.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using ZapasPractica.Data;
using ZapasPractica.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.Mime.MediaTypeNames;

namespace ZapasPractica.Repositores
{

    #region STORED PROCEDURES
//    CREATE PROCEDURE SP_IMAGENES_ZAPATILLAS
//(@IDPRODUCTO INT, @POSICION INT)
//AS
//    SELECT IDIMAGEN, IDPRODUCTO, IMAGEN FROM
//        (SELECT CAST(
//            ROW_NUMBER() OVER(ORDER BY IDIMAGEN) AS INT) 
//			AS POSICION,
//            IDIMAGEN, IDPRODUCTO, IMAGEN

//        FROM IMAGENESZAPASPRACTICA

//        WHERE IDPRODUCTO = @IDPRODUCTO) AS QUERY

//    WHERE QUERY.POSICION = @POSICION
//GO
    #endregion
    public class RepositoryPractica
    {
        private ZapatilasPracticaContext context;

        public RepositoryPractica(ZapatilasPracticaContext context)
        {
            this.context = context;
        }

        public async Task<List<Zapatilla>> GetZapatillasAsync()
        {
            var consulta = from datos in this.context.Zapatillas
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task<Zapatilla> GetZapatillaDetailsAsync(int idproducto)
        {
            var consulta = from datos in this.context.Zapatillas
                           where datos.IdProducto == idproducto select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task<int> GetregistrosImagenesZapatillaAsync(int idproducto)
        {
            var consulta = from datos in this.context.ImagenZapatillas
                           where datos.IdProducto == idproducto select datos;

            int numRegistros = await consulta.CountAsync();
            return numRegistros;
                            
        }

        public async Task<ImagenZapatilla> GetImagenZapatillaPosicionAsync(int idProducto, int posicion)
        {
            string sql = "SP_IMAGENES_ZAPATILLAS @IDPRODUCTO, @POSICION";
            SqlParameter pamIdProducto = new SqlParameter("@IDPRODUCTO", idProducto);
            SqlParameter pamPosicion = new SqlParameter("@POSICION", posicion);
            var consulta = this.context.ImagenZapatillas.FromSqlRaw(sql, pamIdProducto,  pamPosicion);
            var aux = await consulta.ToListAsync();
            ImagenZapatilla imagen = aux.FirstOrDefault();
            return imagen;
        }

    }
}
