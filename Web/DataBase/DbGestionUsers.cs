using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using Web.Models;

namespace Web.DataBase
{
    public class DbGestionUsers
    {
        public async Task<Respuesta> Ins_Usuarios(Usuarios usuarios)
        {
            Respuesta Resultado = new Respuesta();

            string cadena = ConfigurationManager
                            .ConnectionStrings["strConexionAdmin"]
                            .ConnectionString;

            try
            {
                using (OracleConnection conexion = new OracleConnection(cadena))
                {
                    await conexion.OpenAsync();

                    using (OracleCommand objCommand = new OracleCommand())
                    {
                        objCommand.Connection = conexion;
                        objCommand.CommandType = CommandType.StoredProcedure;
                        objCommand.CommandText = "PKS_USUARIOS.INS_USUARIO";

                        objCommand.Parameters.Add("P_NUMERO_DOCUMENTO", OracleDbType.Int64)
                      .Value = usuarios.NumeroDocumento;


                        objCommand.Parameters.Add("P_NOMBRE", OracleDbType.Varchar2)
                                              .Value = usuarios.Nombre;

                        objCommand.Parameters.Add("P_RESULTADO", OracleDbType.Varchar2, 200)
                                              .Direction = ParameterDirection.Output;

                        await objCommand.ExecuteNonQueryAsync();

                        Resultado.Mensage =
                            objCommand.Parameters["P_RESULTADO"].Value.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Resultado.Mensage = ex.Message;
            }

            return Resultado;
        }

        public async Task<Usuarios> Con_Usuario(long numeroDocumento)
        {
            Usuarios usuario = null;

            string cadena = ConfigurationManager
                            .ConnectionStrings["strConexionAdmin"]
                            .ConnectionString;

            try
            {
                using (OracleConnection conexion = new OracleConnection(cadena))
                {
                    await conexion.OpenAsync();

                    using (OracleCommand objCommand = new OracleCommand())
                    {
                        objCommand.Connection = conexion;
                        objCommand.CommandType = CommandType.StoredProcedure;
                        objCommand.CommandText = "PKS_USUARIOS.CON_USUARIO";

                        objCommand.Parameters.Add("P_NUMERO_DOCUMENTO", OracleDbType.Int64)
                      .Value = numeroDocumento;


                        objCommand.Parameters.Add("P_CURSOR", OracleDbType.RefCursor)
                                              .Direction = ParameterDirection.Output;

                        using (OracleDataReader reader =
                               await objCommand.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                usuario = new Usuarios
                                {
                                    NumeroDocumento = long.Parse(reader["NUMERO_DOCUMENTO"].ToString()),
                                    Nombre = reader["NOMBRE"].ToString()
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return usuario;
        }

        public async Task<Respuesta> Del_Usuario(long numeroDocumento)
        {
            Respuesta Resultado = new Respuesta();

            string cadena = ConfigurationManager
                            .ConnectionStrings["strConexionAdmin"]
                            .ConnectionString;

            try
            {
                using (OracleConnection conexion = new OracleConnection(cadena))
                {
                    await conexion.OpenAsync();

                    using (OracleCommand objCommand = new OracleCommand())
                    {
                        objCommand.Connection = conexion;
                        objCommand.CommandType = CommandType.StoredProcedure;
                        objCommand.CommandText = "PKS_USUARIOS.DEL_USUARIO";

                        objCommand.Parameters.Add("P_NUMERO_DOCUMENTO", OracleDbType.Int64)
                      .Value = numeroDocumento;


                        objCommand.Parameters.Add("P_RESULTADO", OracleDbType.Varchar2, 200)
                                              .Direction = ParameterDirection.Output;

                        await objCommand.ExecuteNonQueryAsync();

                        Resultado.Mensage =
                            objCommand.Parameters["P_RESULTADO"].Value.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                Resultado.Mensage = ex.Message;
            }

            return Resultado;
        }

    }
}