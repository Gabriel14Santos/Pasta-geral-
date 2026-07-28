
using Newtonsoft.Json;
using PostAtualizaStatus;
using PostPedVenda2;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace PostAtualizaStatus
{

    public class JsonDado
    {
        public string EMPRESA { get; set; }
        public string NUMERO { get; set; }
        public string USUARIO { get; set; }
        public string TIPO { get; set; }
        public string PRODUTO { get; set; }
        public string SEQ { get; set; }
        
        public string ORIGEM { get; set; }
    }
    //    api.JsonContrato = @"
    //{
    //    ""Contrato"": ""000000433"",
    //    ""EmpresaCod"": ""1.01"",
    //    ""Tipo"":""PAG""
    // }";


    public class Item
    {
        public string CodAlt { get; set; }
        public string Midia { get; set; }
    }

    public class Campanha
    {
        public string Nome { get; set; } // Usa o campo DESCORC
        public List<Item> Itens { get; set; } = new List<Item>();
    }

    public class Documento
    {
        public string Numero { get; set; } // Usa o campo NUMERO
        public List<Campanha> Campanhas { get; set; } = new List<Campanha>();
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


}
