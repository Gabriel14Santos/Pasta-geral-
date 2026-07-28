using System;
using System.Collections.Generic;
using System.Text;
using beew4y.BPA.Essential;
using Newtonsoft.Json;


namespace AlterOS
{
    public class Jsoninfo
    {
        public string EmpCod { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoLocArmaz { get; set; }
        public string CodigoTipoEtapa { get; set; }
        public string CodigoTipoEtapaProxima { get; set; }
        public string DataHoraInicial { get; set; }
        public string DataHoraFim { get; set; }
        public string Tempo { get; set; }
        public string CodigoUsuario { get; set; }
        public string CodigoFuncionario { get; set; }
    }


    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.EtapaOrdServChildList = new List<LiEtapaOrdServChildList>();
            this.CodigoEmpresaFilial = null;
            this.Numero = null;
            this.CodigoEntidade = null;
            this.CodigoFuncionario = null;  

        }
        public List<LiEtapaOrdServChildList> EtapaOrdServChildList { get; set; }
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }

        public string CodigoFuncionario { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DataRetirada { get; set; }

    }

    public class LiEtapaOrdServChildList
    {
        public string CodigoEmpresaFilial { get; set; }
        public string NumeroOrdServ { get; set; }
        public string CodigoUsuario { get; set; }
        public string CodigoTipoEtapa { get; set; }
        public string CodigoTipoEtapaProxima { get; set; }
        public string DataHoraInicial { get; set; }
        public string DataHoraFim { get; set; }
        public string Tempo { get; set; }
        public string CodigoLocArmaz { get; set; }
    }



    public class JsonEntrada
    {
        public string Contrato { get; set; }
        public string EmpresaCod { get; set; }
        public string Tipo { get; set; }
    }

    public class LogSaidaProcesso
    {
        public List<ItensLog> ItensLog { get; set; }
        private int contadorLog; // Variável para manter o contador sequencial

        public LogSaidaProcesso()
        {
            ItensLog = new List<ItensLog>();
            contadorLog = 1; // Inicia o contador com 1
        }

        public void AdicionarLog(string processo, string descricao)
        {
            ItensLog.Add(new ItensLog
            {
                Id = GerarIdUnico(), // Gera o ID automaticamente
                Processo = processo,
                Descrição = descricao
            });
        }

        private string GerarIdUnico()
        {
            // Gera o ID com a data, hora, milissegundos e o número sequencial
            var idSequencial = contadorLog.ToString("D5"); // Garante que o número tenha 5 dígitos com zero à esquerda
            contadorLog++; // Incrementa o contador

            return DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss_fff") + "_" + idSequencial;
        }
    }
    public class ItensLog
    {
        public string Id { get; set; }
        public string Processo { get; set; }
        public string Descrição { get; set; }
    }

    //Saida BEE
    //[Output(PropertyType.Object, "LogExec")]
    //   [Translate(Idiom.English, "LogExec")]
    //   [Translate(Idiom.Portuguese, "LogExec")]
    //   [Translate(Idiom.Spanish, "LogExec")]
    //   public object LogExec { get; set; }

    //Inicialização - Sempre informa logo apos  public void Execute(dynamic bo)
    //   LogSaidaProcesso LogProcesso = new LogSaidaProcesso();

    //Chamada 
    //   LogProcesso.AdicionarLog("Execução de insert",
    //                $@"Início do processo com inclusão de segurança de dados com INSERT.");
    //           LogExec = LogProcesso;

}
