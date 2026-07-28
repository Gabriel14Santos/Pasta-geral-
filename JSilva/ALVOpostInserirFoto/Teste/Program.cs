using beew4y.BPA.Task;



namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            PostInserirFoto api = new PostInserirFoto();
            api.Token = "r6r41ycaHHANFA2aciHRcyrvcWDdFJgz/JaRq5dP9+ucGqX2jpY5OcbPhQw25/Q5tKwwPgzEkPbrr0KB//2JIJd8NZrBQ8AR7znhWPuwmOiag5qhweNsLa16F+WYiw6qugOGnYoHfp0X6Abk09qLAEEDp+0MYlEruXXzanwTYcUAXjEJadYHk8urc17ligHgHaV3NRn9W1uJWkLQRKTIDugu7Sa4w/y0driX5lhw9c3XXO/aXhPn8TcGEjR+/FhiVF/BSiUTwgN8hTejiFTHTJywkdS/5k40KShC603MEZaZgJX32bpwMofDBxbF20AZp3nRa2ru5jFSANb10gK+V6mOimBQ9nPN+8Pxpm0eWAwzB8KKF9TyFNFHfe7auCPkNMv/1+xmCHQpwS+XIiXgCuE/pCL2Y1m8gggi/Xictlm/Mm73SoDxwBO5QZOHS3e3r4aG1XbfavSgR5NfPP79Uw==";
            api.Url = "https://teste-jsilva.it4you.inf.br/api/OrdServ/InserirFoto";
            api.JsonDados = @"{
""PathArquivo"": ""C:\\Sim\\125kbtamanho.jpg"",
""NumeroOS"": ""0000251"",
""Descricao"": ""FotoAPItesteFinal"",
""sequencia"": ""19"",
""codigoEmpresa"": ""1.01""
}";

            api.Execute(null);
        }
    }
}
