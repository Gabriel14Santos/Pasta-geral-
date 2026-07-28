using System;
using System.IO;
using System.Text;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Consultas1
{
    public class Consultas
    {
        //  Agora é público (recebe do Execute)
        public string BasePath { get; set; }

        private string pastaEnvio;
        private string pastaProcesso;
        private string pastaSucesso;
        private string pastaErro;

        public Consultas()
        {
        }

        // 🔧 Inicializa pastas com base no BasePath
        private void InicializarPastas()

        {
            if (string.IsNullOrWhiteSpace(BasePath))
                throw new Exception("BasePath não foi informado.");

            pastaEnvio = Path.Combine(BasePath, "FCI_Envio");
            pastaProcesso = Path.Combine(BasePath, "FCI_EmProcesso");
            pastaSucesso = Path.Combine(BasePath, "FCI_Sucesso");
            pastaErro = Path.Combine(BasePath, "FCI_ComErro");

            // Garante que as pastas existem
            Directory.CreateDirectory(pastaEnvio);
            Directory.CreateDirectory(pastaProcesso);
            Directory.CreateDirectory(pastaSucesso);
            Directory.CreateDirectory(pastaErro);
        }

        public void Executar()
        {
            InicializarPastas();

            
            var arquivos = Directory.GetFiles(pastaEnvio, "*.txt")
                                    .OrderBy(f => f)
                                    .ToList();

            
            if (!arquivos.Any())
                return;

            var arquivo = arquivos.First();

            string nomeArquivo = Path.GetFileName(arquivo);
            string destinoProcesso = Path.Combine(pastaProcesso, nomeArquivo);

            try
            {
                // Move para EmProcesso
                MoverArquivoSeguro(arquivo, destinoProcesso);

                var log = new StringBuilder();
                log.AppendLine($"Início: {DateTime.Now}");
                log.AppendLine($"Arquivo: {nomeArquivo}");

                //  Aqui entra o RPA depois
                string numeroFci = ExecutarRpa(destinoProcesso, log);

                if (string.IsNullOrEmpty(numeroFci))
                    throw new Exception("Número da FCI não retornado.");

                string novoNome = Path.GetFileNameWithoutExtension(nomeArquivo) +
                                  $"-FCI_Num-{numeroFci}.txt";

                string destinoFinal = Path.Combine(pastaSucesso, novoNome);

                MoverArquivoSeguro(destinoProcesso, destinoFinal);

                log.AppendLine("Processo finalizado com sucesso.");

                File.WriteAllText(
                Path.Combine(pastaSucesso, Path.GetFileNameWithoutExtension(nomeArquivo) + "_log.txt"),
                log.ToString(),
                Encoding.UTF8
);
            }
            catch (Exception ex)
            {
                TratarErro(destinoProcesso, nomeArquivo, ex);
            }
        }

        private void TratarErro(string caminhoProcesso, string nomeArquivo, Exception ex)
        {
            try
            {
                var logPath = Path.Combine(pastaErro,
                    Path.GetFileNameWithoutExtension(nomeArquivo) + "_log.txt");

                var sb = new StringBuilder();
                sb.AppendLine($"Erro em: {DateTime.Now}");
                sb.AppendLine(ex.Message);
                sb.AppendLine(ex.StackTrace);

                File.WriteAllText(logPath, sb.ToString(), Encoding.UTF8);

                string destinoErro = Path.Combine(pastaErro, nomeArquivo);

                if (File.Exists(caminhoProcesso))
                    MoverArquivoSeguro(caminhoProcesso, destinoErro);    
            }
            catch
            {
                // evita quebra geral
            }
        }
    
    private void MoverArquivoSeguro(string origem, string destino)
        {
            if (!File.Exists(origem))
                throw new Exception($"Arquivo de origem não encontrado: {origem}");
            //Valida se não esta em usus
            if (!ArquivoEstaLivre(origem))
                throw new Exception($"Arquivo em uso: {origem}");

            if (File.Exists(destino))
                File.Delete(destino);

            File.Move(origem, destino);
        }
        private bool ArquivoEstaLivre(string caminho)
        {
            try
            {
                using (FileStream stream = File.Open(caminho, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // Executa o processo automatizado do validador
        private string ExecutarRpa(string arquivo, StringBuilder log)
        {
            string caminhoExe = @"C:\Validador FCI\Programa Validador - Uso sem instalação\Br.Gov.Sp.Fazenda.CCI.ValidadorFCI.Presenter.exe";

            log.AppendLine("Abrindo validador FCI...");

            var processo = Process.Start(caminhoExe);

            if (processo == null)
                throw new Exception("Não foi possível iniciar o validador.");

            // Aguarda abertura da aplicação
            Thread.Sleep(5000);
            // Vai para o campo de caminho do arquivo
            SendKeys.SendWait("{TAB}");
            Thread.Sleep(500);

            // Limpa o campo (garante que não tem lixo)
            SendKeys.SendWait("^a");
            Thread.Sleep(200);
            SendKeys.SendWait("{DEL}");
            Thread.Sleep(200);

            // Digita o caminho do arquivo
            SendKeys.SendWait(arquivo);
            Thread.Sleep(500);

            // Confirma (abre o arquivo)
            SendKeys.SendWait("{ENTER}");
            Thread.Sleep(3000);

            log.AppendLine("Arquivo carregado no validador.");

            // Captura número da FCI
            string numeroFci = CapturarNumeroFci();

            log.AppendLine($"FCI retornado: {numeroFci}");

            return numeroFci;
        }

        // Captura o número da FCI via clipboard
        private string CapturarNumeroFci()
        {
            SendKeys.SendWait("^c");
            Thread.Sleep(1000);

            return Clipboard.GetText();
        }

        // Funções Win32 para manipulação de janela
        [DllImport("user32.dll")]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

    }
}
// Como estava o .csproj
//< Project Sdk = "Microsoft.NET.Sdk" >

//  < PropertyGroup >
//    < TargetFramework > netcoreapp3.1 </ TargetFramework >
//    < CopyLocalLockFileAssemblies > true </ CopyLocalLockFileAssemblies >
//  </ PropertyGroup >

//  < ItemGroup >
//    < PackageReference Include = "Newtonsoft.Json" Version = "13.0.1" />
//    < PackageReference Include = "System.Data.SqlClient" Version = "4.8.3" />
//  </ ItemGroup >

//  < ItemGroup >
//    < Reference Include = "beew4y.BPA.Essential" >
//      < HintPath > ..\lib\beew4y.BPA.Essential.dll</HintPath>
//    </Reference>
//  </ItemGroup>

//  <ItemGroup>
//    <None Update="config.json">
//      <CopyToOutputDirectory>Always</CopyToOutputDirectory>
//    </None>
//  </ItemGroup>

//</Project>