using System;
using System.Collections.Generic;
using System.Text;

namespace GetPedVendaAnyMarket2
{

    public class ResultadoPedido
    {
        public string Dado { get; set; }
        public string Empresa { get; set; }
        public string Pedido { get; set; }
        public string Cliente { get; set; }
        public string Status { get; set; }
        public bool EntrouAtulizacao{ get; set; }
        public string Motivo { get; set; }

    }


    // ATRIBUIÇÂO DE LOG ___ INICIO ___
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

    // UTEIS 

    //Debag ver log em cw 
    //if (LogProcesso != null && LogProcesso.ItensLog != null && LogProcesso.ItensLog.Count > 0)
    //{
    //    foreach (var item in LogProcesso.ItensLog)
    //    {
    //        Console.WriteLine("--------------------------------------------------");
    //        Console.WriteLine("ID: " + item.Id);
    //        Console.WriteLine("Processo: " + item.Processo);
    //        Console.WriteLine("Descrição: " + item.Descrição);
    //    }
    //    Console.WriteLine("");
    //    Console.WriteLine("---------------- Saida Final de Variaveis ----------------");
    //    Console.WriteLine("Secess: " + Success);
    //    Console.WriteLine("Message: " + Message);


    //}
    //else
    //{
    //    Console.WriteLine("Nenhum log registrado no processo.");
    //}


    ////Saida Bee 



    //    [Output(PropertyType.Object, "LogExec")]
    //    [Translate(Idiom.English, "LogExec")]
    //    [Translate(Idiom.Portuguese, "LogExec")]
    //    [Translate(Idiom.Spanish, "LogExec")]
    //    public object LogExec { get; set; }



    // INICALIZAÇÂO 
    //LogSaidaProcesso LogProcesso = new LogSaidaProcesso();

    //ATRIBUIÇÂO DE LOG 

    //LogProcesso.AdicionarLog("Inicio de execução.",
    //                   $@"Select de Dados com pedido e empresa ");
    //            LogExec = LogProcesso;


    //ATRIBUIÇÂO DE LOG FIM 
}