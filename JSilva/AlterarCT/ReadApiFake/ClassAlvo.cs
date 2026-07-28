using PatchProduto;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.Numero = null;
        } 
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoTipoContrato { get; set; }
        public List<Itens> Itens { get; set; }
    }

    public class Itens
    {
    
       
        public string Operacao { get; set; }
        public int Sequencia { get; set; }
        public string CodigoProduto { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public int PosicaoUnidadeMedida { get; set; }
        public int  Quantidade { get; set; }
        public double ValorUnitario { get; set; }
    }


    public class JsonItens
    {
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoTipoContrato { get; set; }
        public List<Item> Itens { get; set; }
    }

    public class Item
    {
        public int Sequencia { get; set; }
        public string CodigoProduto { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public int PosicaoUnidadeMedida { get; set; }
        public double Quantidade { get; set; }
        public double ValorUnitario { get; set; }
    }



    // Classe para desserializar o retorno do contrato
    public class ContratoResponse
    {
        public string CodigoEmpresaFilial { get; set; }
        public string Numero { get; set; }
        public string CodigoEntidade { get; set; }
        public string CodigoTipoContrato { get; set; }
        public List<ItemContrato> Itens { get; set; }
    }

    public class ItemContrato
    {
        public int Sequencia { get; set; }
        public string CodigoProduto { get; set; }
        public string CodigoUnidadeMedida { get; set; }
        public int PosicaoUnidadeMedida { get; set; }
        public decimal Quantidade { get; set; }
        public decimal ValorUnitario { get; set; }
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



