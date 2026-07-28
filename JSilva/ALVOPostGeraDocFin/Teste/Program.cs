using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;
using PostPedVenda2;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostGeraDocFin api = new PostGeraDocFin();
            api.Dominio = "https://jsilva.it4you.inf.br/api/";
            api.Url = "DocFin/InserirAlterarDocFin";
            api.Base = "J_Silva";
            api.Json = @"{ 
              ""CodigoEmpresaFilial"": ""1.03"",
              ""CodigoClasseRecDesp"": ""4.1.8.01.000001"",
              ""CodigoCentroCtrl"": ""002.001.002"",
              ""Token"": ""+dNt8ZHRr5yGLyGqdJ5EJqDg/P3wMGeoQcFWR1xx3tV9zX7IzPsos5QA2/EwZohBhF7jU5mrLFUAElB4ADsSAxwrEqmRkJeehtFhA1VTDb2L6DWd4RkJGOzV6O33pMyhBQUoMVxinC8UIOmWbS/li68sdPGMAXV9dT+3B22L3s66SjMeQfMgrSxLwoG2DjG9PaUJo4ZhPLzk3mhJ67PmFEWdtdYaM79D4474LX4sVNi5OH76TViSvymsR5T8uJG10Xv9tYsVVsOM7R8ZOE+TyNSWLuEGwVWGW5UUiONd/nVkxY3YysFxpcb+INHOLx8UFxuLfUTOUEBNioGuHzJ634geZ3la4x6syPTaO9qAtMc2+V/Iz0H7rMhfhj3f9cInFwztlvL6Z8djD7Y23mxkm5R856748DvDnABtWG/oVuwIOcnKEfQCQSVWnodEHZnPwmne9QnCoanYVM6gXyxSIzeAtEFgMU5pn11pD74gOsw=""
      }";
            api.Execute(null);
        }
    }
}
