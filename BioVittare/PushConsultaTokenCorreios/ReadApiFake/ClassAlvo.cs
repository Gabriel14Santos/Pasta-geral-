using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{
    public class RetornoCorreios
    {
        public string Ambiente { get; set; }
        public string Id { get; set; }
        public string Ip { get; set; }
        public string Perfil { get; set; }
        public string Cnpj { get; set; }
        public string Categoria { get; set; }
        public DateTime Emissao { get; set; }
        public DateTime ExpiraEm { get; set; }
        public string ZoneOffset { get; set; }
        public CartaoPostagem CartaoPostagem { get; set; }
        public string Token { get; set; }
    }

    public class CartaoPostagem
    {
        public string Contrato { get; set; }
        public string Numero { get; set; }
        public int Dr { get; set; }
        public List<int> Api { get; set; }
        public List<ApiDetalhe> Apis { get; set; }
    }

    public class ApiDetalhe
    {
        public int Api { get; set; }
        public List<Grupo> Grupos { get; set; }
    }

    public class Grupo
    {
        public string Co { get; set; }
        public List<string> Urls { get; set; }
    }

}


















