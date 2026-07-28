using System;
using System.Collections.Generic;
using System.Text;

namespace PatchProduto
{

    public class ClassAlvo
    {
        public ClassAlvo()
        {
            this.Codigo = null;
            this.Logradouro = null;
            this.CodigoCidade = null;
            this.Bairro = null;
        }
        // int?
        //var numero = this.NumeroEndereco.Value
        // Quando for qualquer outro tipo de dados String é necessário informar o ?
        public string Codigo { get; set; }
        public string Sequencia { get; set; }
        public string Logradouro { get; set; }       
        public string CodigoCidade { get; set; }
        public string CodigoCidadeCorreio { get; set; }
        public string Bairro { get; set; }
    }
}
