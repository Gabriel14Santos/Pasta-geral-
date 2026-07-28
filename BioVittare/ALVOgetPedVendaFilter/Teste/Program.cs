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
            //0001.0001.0004'%2C'0001.0001.0004')&order=Nome&selectProperties=Nome%2CCodigoCentroCtrl%2CCodigoUsuario&pageSize=100&pageIndex=1
            api.Dominio = "https://alvoerp.biovittare.com.br:2083/api/";

            //            api.Url = "PedVenda/RetrieveDataSetPage?pageSize=1000&pageIndex=1&order=Numero&selectProperties=CodigoEmpresaFilial,Numero,NumeroPedidoEntidade,CodigoStatPedVenda,CodigoTipoVenda";
            api.Url = "PedVenda/";
            //api.Filtro1 = "&filter=DataPedido%3E%3D'";
            api.Filtro1 = "RetrieveDataSetPage?filter=NumeroPedidoEntidade%20in%20(";
            //            api.NumPedido = DateTime.Now.Date.AddDays(-3).ToString("yyyy-MM-dd") + "'";
            //api.NumPedido = "100308243'%2C'100308268'%2C'100308305'%2C'100308382'%2C'100308357'%2C'100308398'%2C'100308412'%2C'100308522'%2C'100308616'%2C'100308646";
            api.NumPedido = "'100308243'";
            api.Filtro2 = ")&order=NumeroPedidoEntidade&selectProperties=Numero%2CNumeroPedidoEntidade&pageSize=1000&pageIndex=1";
            api.Token = "eyJraWQiOiIzIiwiYWxnIjoiSFMyNTYifQ.eyJ1aWQiOjE2LCJ1dHlwaWQiOjIsImlhdCI6MTc1OTk1OTAwNCwiZXhwIjoxNzU5OTYyNjA0fQ.Hov55TZ_oaaIsQj_i3MlfKyAsMAe9J8bTs2JP253bhQ";
            api.Projeto = "";
            api.Execute(null);

            string str = JsonConvert.SerializeObject(api.Result);
            dynamic obj = JsonConvert.DeserializeObject(str);

            //Console.WriteLine(obj);

            //Console.WriteLine(api.Message);
        }




    }
}


