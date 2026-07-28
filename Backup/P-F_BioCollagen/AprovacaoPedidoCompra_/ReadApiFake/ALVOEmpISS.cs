using ALVOEmpISS2;
using beew4y.BPA.Essential;
using Microsoft.VisualBasic.FileIO;
using Newtonsoft.Json;
using PatchProduto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO ALVOEmpISS")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO ALVOEmpISS")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO ALVOEmpISS")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO ALVOEmpISS")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO ALVOEmpISS")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO ALVOEmpISS")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class ALVOEmpISS : IStepTask
    {
        [Input(PropertyType.String, "Tipo")]
        [Options("Recebe", "Recebe", "Recebe", "Recebe")]
        [Options("Envia", "Envia", "Envia", "Envia")]
        [Translate(Idiom.English, "Tipo")]
        [Translate(Idiom.Portuguese, "Tipo")]
        [Translate(Idiom.Spanish, "Tipo")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Tipo { get; set; }

        [Input(PropertyType.String, "Base")]
        [Options("ALVO_ERP", "ALVO_ERP", "ALVO_ERP", "ALVO_ERP")]
        [Options("ALVOTESTE_ERP", "ALVOTESTE_ERP", "ALVOTESTE_ERP", "ALVOTESTE_ERP")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        public string Base { get; set; }

        [Input(PropertyType.String, "JsonAdicionais")]
        [Translate(Idiom.English, "JsonAdicionais")]
        [Translate(Idiom.Portuguese, "JsonAdicionais")]
        [Translate(Idiom.Spanish, "JsonAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        public string JsonAdicionais { get; set; }

        #region Outputs

        [Output(PropertyType.Object, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Resultado")]
        [Translate(Idiom.Spanish, "Resultado")]
        public object Result { get; set; }

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;


        #endregion

        public void Execute(dynamic bo)
        {
            var classinfAdicionais = new ClassInfAdicionais();
            string nomeUnidade = "";
            var listaclassErros = new List<ClassListaErros>();
            var classErro = new ClassListaErros();

            try
            {
                if (Tipo == "Receber")
                {
                    var listaclassEmpresas = new List<ClassISSEmpresas>();

                    Conexao conexao = new Conexao(Base);
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conexao.conectar();

                    //Consulta a aliquota das empresas
                    cmd.CommandText = " select A.EMPCOD, A.EMPNOMEFANT, A.EmpCpfCgc, C.CidNomeComp, D.EmpFilAliqCredSimp from empresa_filial a "
                        + " LEFT JOIN CIDADE C ON A.CidCod = C.CidCod "
                        + " LEFT JOIN EMP_FIL_ALIQ_CRED_SIMPLES D ON A.EmpCod = D.EmpCod AND D.EmpFilAliqCredSimpImp = 'ISS' "
                        + " WHERE a.empgrupo = 'F' "
                        + " Order By a.EmpCod";
                    SqlDataReader retorno = cmd.ExecuteReader();

                    while (retorno.Read())
                    {
                        // Insere os dados na Lista
                        ClassISSEmpresas issEmpresa = new ClassISSEmpresas();
                        issEmpresa.EmpCod = retorno["EmpCod"].ToString();
                        issEmpresa.EmpNome = retorno["EmpNomeFant"].ToString();
                        issEmpresa.EmpCPFCGC = retorno["EmpCpfCgc"].ToString();
                        issEmpresa.Cidade = retorno["CidNomeComp"].ToString();
                        issEmpresa.AliqISS = Double.Parse(retorno["EmpFilAliqCredSimp"].ToString());
                        listaclassEmpresas.Add(issEmpresa);
                    }
                    Result = listaclassEmpresas;
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
                classErro.UNIDADE = nomeUnidade;
                classErro.PROCESSO = "EXCEÇÃO NO PROCESSO PRINCIPAL";
                classErro.MENSAGEM = Message;
                listaclassErros.Add(classErro);
            }

            if (listaclassErros.Count() > 0)
            {
                Success = false;
                Result = listaclassErros;
            }
            else
                Success = true;
        }
    }
}
