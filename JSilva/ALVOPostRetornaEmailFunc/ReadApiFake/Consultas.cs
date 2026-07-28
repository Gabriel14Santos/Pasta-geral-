using Newtonsoft.Json;
using PostAtualizaStatus;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;


namespace Consultas1
{
    public class Consultas
    {
        public string Resultados { get; private set; }

        public Consultas(string Base,ClassJson lista)
        {
            Resultados = "";
            Conexao conexao = new Conexao(Base);
            SqlCommand cmd = new SqlCommand();

            if (lista.AgruDepartamento == false)
            {
                cmd.Connection = conexao.conectar();
                cmd.CommandText = "EXEC USER_RETORNA_EMAIL_FUNCIONARIO "
                    + "@EmpCod, "
                    + "@ListaDepartamento, "
                    + "@result OUTPUT";

                cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar).Value = lista.Empresa;
                cmd.Parameters.Add("@ListaDepartamento", SqlDbType.VarChar).Value = lista.Departamentos;

                SqlParameter resultParam = new SqlParameter("@result", SqlDbType.VarChar, 255);
                resultParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(resultParam);

                try
                {
                    int registrosafetados = 0;
                    registrosafetados = cmd.ExecuteNonQuery();
                    string resultadoOutput = cmd.Parameters["@result"].Value.ToString();
                    Resultados = resultadoOutput;
                
                }
                catch (Exception ex)
                {
                    // Lidar com exceções, se necessário
                    Console.WriteLine("Ocorreu um erro: " + ex.Message);
                }
                finally
                {
                    conexao.desconectar();
                }
            }
            else
            {
                // Divide a string em uma lista de departamentos
                var departamentos = lista.Departamentos.Split(',');

                // Dicionário para armazenar os resultados
                Dictionary<string, string> resultadosJson = new Dictionary<string, string>();

                foreach (var departamento in departamentos)
                {
                    cmd.Connection = conexao.conectar();
                    cmd.CommandText = "EXEC USER_RETORNA_EMAIL_FUNCIONARIO "
                        + "@EmpCod, "
                        + "@ListaDepartamento, "
                        + "@result OUTPUT";

                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("@EmpCod", SqlDbType.VarChar).Value = lista.Empresa;
                    cmd.Parameters.Add("@ListaDepartamento", SqlDbType.VarChar).Value = departamento.Trim();

                    SqlParameter resultParam = new SqlParameter("@result", SqlDbType.VarChar, 255);
                    resultParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(resultParam);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        string resultadoOutput = cmd.Parameters["@result"].Value?.ToString();

                        // Se não houver retorno, define email padrão
                        if (string.IsNullOrEmpty(resultadoOutput))
                        {
                            resultadoOutput = "gabriel@it4you.inf.br";
                        }

                        resultadosJson[departamento.Trim()] = resultadoOutput;
                    }

                    catch (Exception ex)
                    {
                        Console.WriteLine("Ocorreu um erro: " + ex.Message);
                    }
                    finally
                    {
                        conexao.desconectar();
                    }
                }

                Resultados = JsonConvert.SerializeObject(resultadosJson);



            }
            }
    }
}

