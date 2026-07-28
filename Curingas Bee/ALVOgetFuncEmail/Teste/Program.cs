using beew4y.BPA.Task;
using Newtonsoft.Json;
//using ReadAPiFake;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            ALVOgetPedVendaFilter api = new ALVOgetPedVendaFilter();

           api.Dominio = "https://jsilva.it4you.inf.br/api/";

           // Parte imutavel da URL        
            api.Url = "Usuario/";
            //Campo  De Busca 
            api.Filtro1 = "RetrieveDataSetPage?filter=Departamento%20%3D%20'";
//            api.NumPedido = DateTime.Now.Date.AddDays(-3).ToString("yyyy-MM-dd") + "'";
            api.NumPedido = "Suporte";
            api.Filtro2 = "'&order=Departamento&selectProperties=Departamento%2CCodigo%2CEmail&pageSize=100&pageIndex=1";
            api.Token = "9fMsFq8Ey1D0jx1xKtFt/Yikt/G6mracRAKom2Nf7Mk5bbx+p35DmQbHmVMpkVVHtQN1drOxKzFbCoxXOueHJFfkxFOL4DpLKReBPNh6CKI36Y6CRGwBgX+P5CLi2VlBDUvchE073Psm0MWrTqsXXizLa8mmN7oAFnf+3nm1WiPtxgpOGkFWnQDfZwgtQlcGYKReTx0esyH4M3gtRih2Lfjykl4te4YstjUY56LsHJvQSYwB/Fo29mIRJvR2MaltYGGVfoxRUXOA9he7nxjjctI9J0U+Eg3C8mON45kJj7SdHa7OfX4i1y8R0ftdCx5x/Ph2FeOXpbWbUsjfyY+WcLPTVN22OZBELoUyuLzj/RbS5RZD3Dg3BjYypbyxHy7DJtKnVutkMQD4KRGB+EPGN7wYvXck5CTiArCi5ZTtph/DCqOR8ZsHDDLqiamEDD5DSk337D3BfKz5zeBnckPFbQ==";
            //api.Base = "MARCATO_TESTE";
            api.Projeto = "";
            api.Execute(null);

            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);

            Console.WriteLine(obj);

            Console.WriteLine(api.Message);
        }




    }
}


