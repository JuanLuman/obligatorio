using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;


namespace Obligatorio.Datos
{
    public class ClienteBase
    {

        ConexionBD conexion = new ConexionBD();
        SqlCommand comando = new SqlCommand();
        SqlDataReader leer;
        DataTable tabla = new DataTable();

        public DataTable ListarClientes() 
        {


            try
            {
                comando.Connection = conexion.AbrirConexion();
                comando.CommandText = "ListarClientes";
                comando.CommandType = CommandType.StoredProcedure;
                leer = comando.ExecuteReader();
                tabla.Load(leer);
                conexion.CerrarConexion();

                return tabla;
            }
            
            catch (Exception ex)
            { }
            finally 
            { }




        }




    }
}
