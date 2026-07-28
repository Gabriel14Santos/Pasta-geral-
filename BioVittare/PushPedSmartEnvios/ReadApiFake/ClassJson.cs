
using beew4y.BPA.Essential;
using PostAtualizaStatus;
using System;
using System.Collections.Generic;
using System.Text;

namespace PostAtualizaStatus
{


    public class ClasseEntrada
    {
        public string EMPRESA { get; set; }
        public string CODIGO_PEDIDO { get; set; }
        public string MODELO { get; set; }

    }

    public class PedidoVenda
    {
        public string EmpCod { get; set; }
        public string PedVendaNum { get; set; }
        public string PedMagento { get; set; }
        public string CotacaoSmart { get; set; }

        public string? ChaveNota { get; set; }


        public string TotalPed { get; set; }

        // Remetente (Sender)
        public string SenderName { get; set; }
        public string SenderDocument { get; set; }
        public string SenderZipcode { get; set; }
        public string SenderStreet { get; set; }
        public string SenderNumber { get; set; }
        public string SenderNeighborhood { get; set; }
        public string SenderComplement { get; set; }
        public string SenderPhone { get; set; }
        public string SenderEmail { get; set; }

        // Destinatário (Destiny)
        public string DestinyDocument { get; set; }
        public string DestinyName { get; set; }
        public string DestinyZipcode { get; set; }
        public string DestinyStreet { get; set; }
        public string DestinyNumber { get; set; }
        public string DestinyNeighborhood { get; set; }
        public string DestinyComplement { get; set; }
        public string DestinyPhone { get; set; }
        public string DestinyEmail { get; set; }

        public string Observation { get; set; }
        public string? freight_order_id { get; set; }
        public string? freight_order_number { get; set; }
        public string? freight_order_tracking_code { get; set; }






        public List<ItemPedidoVenda> Itens { get; set; } = new List<ItemPedidoVenda>();
    }
    public class ItemPedidoVenda
    {
        public int ItPedVendaSeq { get; set; }
        public string SKU { get; set; }
        public string NomeProd { get; set; }


        public int Quantidade { get; set; }
        public decimal PesoUnitario { get; set; }
        public decimal PesoTotal { get; set; }

        public int Altura { get; set; }
        public int Largura { get; set; }
        public int Comprimento { get; set; }

        public decimal ValorUnitario { get; set; }
        public decimal ValorTotalItem { get; set; }
    }


    public class EnvioPedido
    {

        public string external_order_id { get; set; }
        public string external_id { get; set; }
        public string external_commerce_id { get; set; }
        public string external_origin { get; set; }
        public string integration_id { get; set; }
   
        public FreightContentStatement freightContentStatement { get; set; }
    }
    public class FreightContentStatement
    {
        public string? nfe_key { get; set; }

        public string sender_name { get; set; }
        public string sender_document { get; set; }
        public string sender_zipcode { get; set; }
        public string sender_street { get; set; }
        public string sender_number { get; set; }
        public string sender_neighborhood { get; set; }
        public string sender_complement { get; set; }
        public string sender_phone { get; set; }
        public string sender_email { get; set; }

        public string observation { get; set; }

        public string destiny_document { get; set; }
        public string destiny_name { get; set; }
        public string destiny_zipcode { get; set; }
        public string destiny_street { get; set; }
        public string destiny_phone { get; set; }
        public string destiny_number { get; set; }
        public string destiny_neighborhood { get; set; }
        public string destiny_complement { get; set; }
        public string destiny_email { get; set; }

        public int adjusted_volume_quantity { get; set; }

        public List<FreightItem> items { get; set; } = new List<FreightItem>();
    }


    public class FreightItem
    {
        public string description { get; set; }
        public int amount { get; set; }
        public decimal unit_price { get; set; }
        public decimal total_price { get; set; }
        public decimal weight { get; set; }
        public decimal height { get; set; }
        public decimal width { get; set; }
        public decimal length { get; set; }

        public List<string> sku { get; set; } = new List<string>();
    }


    public class Etiqueta
    {
        public List<string> order_ids { get; set; } = new List<string>();
    }



    public class ListSaida
    {
        public string Empresa { get; set; }
        public string Pedido { get; set; }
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
