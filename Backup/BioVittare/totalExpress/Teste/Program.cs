
using beew4y.BPA.Task;
using Newtonsoft.Json;
using System;


namespace Teste
{
    class Program
    {
        static void Main(string[] args)
        {
            // Criando uma instância da classe TotalExpressVoid
            TotalExpressVoid api = new TotalExpressVoid();

            // Definindo as propriedades necessárias para a execução do processo
            // A URL de rastreamento da Total Express contém os seguintes parâmetros:
            // reid: ID de rastreamento da remessa (identificador único da operação no sistema)
            // pedido: número do pedido relacionado à remessa
            // nfiscal: número da nota fiscal associado à entrega
            api.Url = "http://tracking.totalexpress.com.br/poupup_track.php?reid=TXAS358295533tx&pedido=149679&nfiscal=59037";

            api.SenderEmail = "Gabriell.14.gs31@gmail.com"; // Substitua pelo seu e-mail de remetente
            api.SenderPassword = "Telefone123"; // Substitua pela sua senha de e-mail
            api.RecipientEmail = "gabriel@it4you.inf.br"; // Substitua pelo e-mail do destinatário
            api.Frequency = 30; // Frequência de execução em segundos, por exemplo, 30 segundos


            // Chamando o método Execute para iniciar o processo de monitoramento
            api.Execute(null);

            // Caso o método Execute modifique algum resultado, podemos capturar isso
            // Exibindo o log atualizado, por exemplo
            Console.WriteLine("Resultado da execução:");
            Console.WriteLine(api.UpdatedLog);

            // Se precisar acessar o status final ou mensagem de sucesso
            Console.WriteLine($"Status de sucesso: {api.Success}");

            // Exibindo o log completo ou o que mais for relevante
            if (api.Success)
            {
                string str = JsonConvert.SerializeObject(api.Result);  // Supondo que 'Result' seja uma propriedade relevante
                dynamic obj = JsonConvert.DeserializeObject(str);
                Console.WriteLine("Resultado processado:");
                Console.WriteLine(obj);
            }
            else
            {
                Console.WriteLine("Falha ao processar a execução.");
            }

            // Aguardar o usuário pressionar uma tecla antes de fechar
            Console.ReadLine();
        }
    }
}