using beew4y.BPA.Essential;
using Newtonsoft.Json;
using PatchProduto;
using System;
using PostEntidadeAbreviaTexto;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using ConexaoBC;
using System.Data.SqlClient;
using System.ComponentModel.Design;

namespace beew4y.BPA.Task //namespace ReadAPiFake
{
    [StepDefine(StepType.BusinessRule)] //Tipo do plugin
    [Description(Idiom.English, "Inserting api ALVO postEntidade")] //Objetivo do plugin em ingles
    [Description(Idiom.Portuguese, "Inserindo api ALVO postEntidade")] //Objetivo do plugin em portugues
    [Description(Idiom.Spanish, "Inserirndo api ALVO postEntidade")] //Objetivo do plugin em espanhol    
    [Translate(Idiom.English, "api ALVO postEntidade")] //Nome do plugin em ingles
    [Translate(Idiom.Portuguese, "api ALVO postEntidade")] //Nome do plugin em portugues
    [Translate(Idiom.Spanish, "api ALVO postEntidade")] //Nome do plugin em espanhol
    [beew4y.BPA.Essential.Version("1.0")] //Versao do plugin
    public class PostEntidade : IStepTask
    {
        [Input(PropertyType.String, "Base")]
        [Options("Alvo_ERP", "Alvo_ERP", "Alvo_ERP", "Alvo_ERP")]
        [Options("Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste", "Alvo_ERP_Teste")]
        [Translate(Idiom.English, "Base")]
        [Translate(Idiom.Portuguese, "Base")]
        [Translate(Idiom.Spanish, "Base")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(0)]
        public string Base { get; set; }
        [Input(PropertyType.String, "Dominio")]
        [Translate(Idiom.English, "Dominio")]
        [Translate(Idiom.Portuguese, "Dominio")]
        [Translate(Idiom.Spanish, "Dominio")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(1)]
        // Obrigatório em tela ou não...
        public string Dominio { get; set; }

        [Input(PropertyType.String, "Url")]
        [Translate(Idiom.English, "Url")]
        [Translate(Idiom.Portuguese, "Url")]
        [Translate(Idiom.Spanish, "Url")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(2)]
        // Obrigatório em tela ou não...
        public string Url { get; set; }

        [Input(PropertyType.String, "Token")]
        [Translate(Idiom.English, "Token")]
        [Translate(Idiom.Portuguese, "Token")]
        [Translate(Idiom.Spanish, "Token")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(3)]
        public string Token { get; set; }

        [Input(PropertyType.String, "Option")]
        [Options("Inclusão", "Insert", "Inclusão", "I")]
        [Options("Alteração", "Update", "Alteração", "A")]
        [Translate(Idiom.English, "Option")]
        [Translate(Idiom.Portuguese, "Opcao")]
        [Translate(Idiom.Spanish, "Opcao")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(4)]
        public string Option { get; set; }

        [Input(PropertyType.String, "JsonAdicionais")]
        [Translate(Idiom.English, "JsonAdicionais")]
        [Translate(Idiom.Portuguese, "JsonAdicionais")]
        [Translate(Idiom.Spanish, "JsonAdicionais")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(5)]
        public string JsonAdicionais { get; set; }

        [Input(PropertyType.String, "Json")]
        [Translate(Idiom.English, "Json")]
        [Translate(Idiom.Portuguese, "Json")]
        [Translate(Idiom.Spanish, "Json")]
        [beew4y.BPA.Essential.Required]
        [beew4y.BPA.Essential.Order(6)]
        public string Json { get; set; }

        #region Outputs

        [Output(PropertyType.Object, "Result")]
        [Translate(Idiom.English, "Result")]
        [Translate(Idiom.Portuguese, "Resultado")]
        [Translate(Idiom.Spanish, "Resultado")]
        public object Result { get; set; }

        [Output(PropertyType.Boolean, "Success")]
        [Translate(Idiom.English, "Success")]
        [Translate(Idiom.Portuguese, "Sucesso")]
        [Translate(Idiom.Spanish, "Sucesso")]
        public bool Success { get; set; } = true;

        [Output(PropertyType.String, "Message")]
        [Translate(Idiom.English, "Message")]
        [Translate(Idiom.Portuguese, "Mensagem")]
        [Translate(Idiom.Spanish, "Mensagem")]
        public string Message { get; set; } = string.Empty;


        [Output(PropertyType.Boolean, "TemRegistro")]
        [Translate(Idiom.English, "TemRegistro")]
        [Translate(Idiom.Portuguese, "TemRegistro")]
        [Translate(Idiom.Spanish, "TemRegistro")]
        public bool TemRegistro { get; set; } = false;
        #endregion

        public void Execute(dynamic bo)
        {
            var classClienteMlivre = new ClassCliente();
            var classinfAdicionais = new ClassInfAdicionais();

            var httpClientHandler = new HttpClientHandler();
            httpClientHandler.ServerCertificateCustomValidationCallback = (message, cert, chain, sslPolicyErrors) =>
            {
                return true;
            };
            string mensagemErroSlcFoneEmail = "";
            try
            {
                Conexao conexao = new Conexao(Base);

                using (var client = new HttpClient(httpClientHandler))
                {
                    if (!string.IsNullOrEmpty(Token))
                        client.DefaultRequestHeaders.Add("Riosoft-Token", Token);

                    // var json = JsonConvert.SerializeObject(request);
                    //var json = JsonConvert.DeserializeObject<ExpandoObject>(Json)

                    var json = "";

                    if (Option == "I")
                    {
                        //ClassPedSite classPedSite = new ClassPedSite();
                        classClienteMlivre = JsonConvert.DeserializeObject<ClassCliente>(Json);

                        classinfAdicionais = JsonConvert.DeserializeObject<ClassInfAdicionais>(JsonAdicionais);


                        ClassAlvo classAlvo = new ClassAlvo();
                        classAlvo.Codigo = "-1";
                        classAlvo.Nome = classClienteMlivre.NAME;
                        classAlvo.NomeFantasia = classClienteMlivre.NAME;
                        classAlvo.NomeFantasia = classAlvo.NomeFantasia.Substring(0, classAlvo.NomeFantasia.Length > 40 ? 40 : classAlvo.NomeFantasia.Length);
                        classAlvo.CodigoTipoLograd = "R";
                        classAlvo.Endereco = classClienteMlivre.STREET_NAME;
                        classAlvo.Endereco = classAlvo.Endereco;

                        classAlvo.NumeroEndereco = classClienteMlivre.STREET_NUMBER;
                        classAlvo.Bairro = classClienteMlivre.NEIGHBORHOOD;
                        classAlvo.ComplementoEndereco = classClienteMlivre.COMMENT;
                        classAlvo.Cep = classClienteMlivre.ZIP_CODE;
                        classAlvo.CodigoCidade = classClienteMlivre.CODIGOCIDADE;
                        classAlvo.TipoFisicaJuridica = classClienteMlivre.DOC_TYPE;
                        classAlvo.CPFCNPJ = classClienteMlivre.DOC_NUMBER
                                                                        .Replace("O", "0")
                                                                        .Replace("o", "0");
                        classAlvo.RGIE = (classClienteMlivre.STATE_REGISTRATION != "") ? classClienteMlivre.STATE_REGISTRATION : classClienteMlivre.STATE_NAME == "Minas Gerais" ? "" : "Isento";
                        classAlvo.Natureza = (classClienteMlivre.DOC_TYPE == "Física") ? "Consumidor" : "Consumidor Contribuinte";
                        classAlvo.CodigoCondPag = classinfAdicionais.CONDICAOPAG;
                        classAlvo.Categorias = new List<Categorias>();
                        List<Categorias> categorias = new List<Categorias>();

                        Categorias categoria = new Categorias();
                        categoria.Operacao = Option;
                        categoria.Codigo = classinfAdicionais.CATEGORIA;
                        categoria.AtivaTabelaPreco = "Sim";
                        categorias.Add(categoria);

                        classAlvo.Categorias = categorias;
                        classAlvo.Emails = new List<Emails>();
                        List<Emails> emails = new List<Emails>();

                        string PrincFone = null, Fone = null, PrincEmail = null, Email = null, SeqFone = null, SeqWeb = null;
                        SqlCommand busca = new SqlCommand();
                      

                        try
                        {
                            // Abrir a conexão com o banco
                            busca.Connection = conexao.conectar();

                            busca.CommandText = @"
                                           SELECT 
                                    F.EntFoneprinc AS PrincFone,
                                    F.EntFonenum AS Fone,
									F.EntFoneSeq AS SeqFone,
                                    W.EntWebEMailPrinc AS PrincEmail,
                                    W.EntWebEMail AS Email,
									W.EntWebSeq AS SeqWeb
                                FROM ENTIDADE E
                                INNER JOIN ENT_FONE F ON E.entCod = F.entcod
                                INNER JOIN ENT_WEB W ON E.entCod = W.entcod
                                WHERE EntCpfCgc = @DocEnt";

                            busca.Parameters.AddWithValue("@DocEnt", classAlvo.CPFCNPJ);
                         
                            // Executar a consulta
                            using (SqlDataReader reader = busca.ExecuteReader())
                            {
                                // Ler os dados do retorno
                                if (reader.HasRows)
                                {
                                    while (reader.Read())
                                    {
                                        SeqFone = reader["SeqFone"] != DBNull.Value ? reader["SeqFone"].ToString() : null;
                                        SeqWeb = reader["SeqWeb"] != DBNull.Value ? reader["SeqWeb"].ToString() : null;
                                        PrincFone = reader["PrincFone"] != DBNull.Value ? reader["PrincFone"].ToString() : null;
                                        Fone = reader["Fone"] != DBNull.Value ? reader["Fone"].ToString() : null;
                                        PrincEmail = reader["PrincEmail"] != DBNull.Value ? reader["PrincEmail"].ToString() : null;
                                        Email = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : null;
                                    }
                                }

                            }
                        }
                        catch (Exception ex)
                        {
                            // Captura a mensagem de erro e gera o log no formato especificado
                            mensagemErroSlcFoneEmail = $@"
                                Plugin.: PostEntidade  
                                Operação.: SelectSQL - Busca Fone Email Entidade  
                                Mensagem: Erro ao executar o SELECT para buscar telefone e e-mail da entidade.  
                                Detalhes do erro: {ex.Message}.  
                                Tipo: SQL";

                           
                        }
                        finally { conexao.desconectar(); }


                        if (PrincEmail == "Sim")
                        {
                           
                            Emails email = new Emails();
                            email.Operacao = "A";
                            email.Sequencia = SeqWeb;
                            email.Email = classinfAdicionais.EMAIL;
                            email.Principal = "Sim";
                            email.NFe = "Sim";
                            email.Tipo = "Financeiro";
                            emails.Add(email);
                        }
                        else
                        {
                            
                            Emails email = new Emails();
                            email.Operacao = "I";
                            email.Sequencia = "1";
                            email.Email = classinfAdicionais.EMAIL;
                            email.Principal = "Sim";
                            email.NFe = "Sim";
                            email.Tipo = "Financeiro";
                            emails.Add(email);
                        }
                        

                        classAlvo.Emails = emails;

                        //classAlvo.Vendedores = new List<Vendedores>();
                        //List<Vendedores> vendedores = new List<Vendedores>();

                        //Vendedores vendedor = new Vendedores();
                        //vendedor.Operacao = Option;
                        //vendedor.CodigoVendedor = classinfAdicionais.VENDEDOR;
                        //vendedor.Principal = "Sim";
                        //vendedor.PercentualRateio = "100";

                        //vendedores.Add(vendedor);

                        //classAlvo.Vendedores = vendedores;


                        classAlvo.Telefones = new List<Telefones>();
                        List<Telefones> telefones = new List<Telefones>();

                        Telefones telefone = new Telefones();
                        string telefoneCompleto = classinfAdicionais.TELEFONE;
                        if (PrincFone == "Sim")
                        {
                            telefone.Operacao = "A";
                            
                            telefone.Tipo = "Comercial";
                            telefone.Sequencia = SeqFone;
                            if (telefoneCompleto.Length > 9)
                            {// Para números com mais de 9 dígitos
                                telefone.DDD = telefoneCompleto.Substring(0, 2);
                                telefone.Numero = telefoneCompleto.Substring(2);
                            }
                            else
                            {// Para números com 9 dígitos ou menos
                                telefone.DDD = "00"; // DDD padrão
                                telefone.Numero = telefoneCompleto; // Mantém o número completo
                            }
                            telefone.Principal = "Sim";
                            telefone.NFe = "Sim";
                            telefones.Add(telefone);
                        }
                            else{ 
                        telefone.Operacao = Option;
                        telefone.Tipo = "Comercial";
                            telefone.Sequencia = "1";
                            if (telefoneCompleto.Length > 9)
                        {// Para números com mais de 9 dígitos
                            telefone.DDD = telefoneCompleto.Substring(0, 2);
                            telefone.Numero = telefoneCompleto.Substring(2);
                        }
                        else
                        {// Para números com 9 dígitos ou menos
                            telefone.DDD = "00"; // DDD padrão
                            telefone.Numero = telefoneCompleto; // Mantém o número completo
                        }
                        telefone.Principal = "Sim";
                        telefone.NFe = "Sim";
                            telefones.Add(telefone);
                        }
                        
                        classAlvo.Telefones = telefones;

                        if (classClienteMlivre.ENDFAT)
                        {
                            classAlvo.Enderecos = new List<Enderecos>();
                            List<Enderecos> EnderecoFat = new List<Enderecos>();

                            Enderecos EnderFat = new Enderecos();

                            EnderFat.Operacao = "I";
                            EnderFat.Sequencia = "0";
                            //EnderFat.CodigoEntidade = 
                            EnderFat.EnderecoFaturamento = "Sim";
                            EnderFat.Nome = "Endereço de Faturamento";
                            EnderFat.Logradouro = "Rua";
                            EnderFat.Endereco = classClienteMlivre.STREET_NAMEFAT;
                            EnderFat.Endereco = EnderFat.Endereco.Substring(0, EnderFat.Endereco.Length > 40 ? 40 : EnderFat.Endereco.Length);
                            EnderFat.NumeroEndereco = classClienteMlivre.STREET_NUMBERFAT.Substring(0, classClienteMlivre.STREET_NUMBERFAT.Length > 6 ? 6 : classClienteMlivre.STREET_NUMBERFAT.Length);
                            EnderFat.ComplementoEndereco = classClienteMlivre.COMMENTFAT;
                            EnderFat.Bairro = classClienteMlivre.NEIGHBORHOODFAT;
                            EnderFat.CodigoCidade = classClienteMlivre.CODIGOCIDADEFAT;
                            EnderFat.Cep = classClienteMlivre.ZIP_CODEFAT;
                            EnderFat.DataValidadeInicial = "2024-01-01";
                            EnderFat.DataValidadeFinal = "2099-01-01";
                            EnderecoFat.Add(EnderFat);

                            classAlvo.Enderecos = EnderecoFat;
                        }

                        json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });
                    }
                    else if (Option == "A")
                    {
                        ClassCliente classAlvoAlt = new ClassCliente();

                        classAlvoAlt = JsonConvert.DeserializeObject<ClassCliente>(Json);

                        ClassAlvo classAlvo = new ClassAlvo();
                        classAlvo.Codigo = classAlvoAlt.CODIGO;

                        if (!string.IsNullOrEmpty(classAlvoAlt.NAME))
                        {
                            classAlvo.Nome = classAlvoAlt.NAME;
                            classAlvo.NomeFantasia = classAlvoAlt.NAME;
                            classAlvo.NomeFantasia = classAlvo.NomeFantasia.Substring(0, classAlvo.NomeFantasia.Length > 40 ? 40 : classAlvo.NomeFantasia.Length);
                        }
                        if (!string.IsNullOrEmpty(classAlvoAlt.STREET_NAME))
                        {
                            classAlvo.Endereco = classAlvoAlt.STREET_NAME;
                            classAlvo.Endereco = classAlvo.Endereco.Substring(0, classAlvo.Endereco.Length > 40 ? 40 : classAlvo.Endereco.Length);

                        }
                        if (!string.IsNullOrEmpty(classAlvoAlt.STREET_NUMBER))
                        {
                            classAlvo.NumeroEndereco = classAlvoAlt.STREET_NUMBER;
                        }
                        if (!string.IsNullOrEmpty(classAlvoAlt.COMMENT))
                        {
                            classAlvo.ComplementoEndereco = classAlvoAlt.COMMENT.Substring(0, classAlvoAlt.COMMENT.Length > 40 ? 40 : classAlvoAlt.COMMENT.Length);
                        }
                        if (!string.IsNullOrEmpty(classAlvoAlt.NEIGHBORHOOD))
                        {
                            classAlvo.Bairro = classAlvoAlt.NEIGHBORHOOD.Substring(0, classAlvoAlt.NEIGHBORHOOD.Length > 30 ? 30 : classAlvoAlt.NEIGHBORHOOD.Length);
                        }
                        if (!string.IsNullOrEmpty(classAlvoAlt.CODIGOCIDADE))
                        {
                            classAlvo.CodigoCidade = classAlvoAlt.CODIGOCIDADE;
                        }
                        if (!string.IsNullOrEmpty(classAlvoAlt.ZIP_CODE))
                        {
                            classAlvo.Cep = classAlvoAlt.ZIP_CODE;
                        }

                        if (classAlvoAlt.ENDFAT)
                        {
                            classAlvo.Enderecos = new List<Enderecos>();

                            List<Enderecos> EnderecoFat = new List<Enderecos>();

                            Enderecos EnderFat = new Enderecos();

                            EnderFat.Operacao = "A";


                            if (!string.IsNullOrEmpty(classAlvoAlt.SEQUENCIA) || classAlvoAlt.SEQUENCIA == "")
                            {
                                EnderFat.Operacao = "I";
                            }

                            EnderFat.Sequencia = string.IsNullOrEmpty(classAlvoAlt.SEQUENCIA) ? "1" : classAlvoAlt.SEQUENCIA;
                            //EnderFat.CodigoEntidade = 
                            EnderFat.Nome = "Endereço de Faturamento";
                            EnderFat.Logradouro = "R";


                            if (!string.IsNullOrEmpty(classAlvoAlt.STREET_NAMEFAT))
                            {
                                EnderFat.Endereco = classAlvoAlt.STREET_NAMEFAT;
                            }

                            if (!string.IsNullOrEmpty(classAlvoAlt.STREET_NUMBERFAT))
                            {
                                EnderFat.NumeroEndereco = classAlvoAlt.STREET_NUMBERFAT;
                            }

                            if (!string.IsNullOrEmpty(classAlvoAlt.COMMENTFAT))
                            {
                                EnderFat.ComplementoEndereco = classAlvoAlt.COMMENTFAT;
                            }

                            if (!string.IsNullOrEmpty(classAlvoAlt.NEIGHBORHOODFAT))
                            {
                                EnderFat.Bairro = classAlvoAlt.NEIGHBORHOODFAT;
                            }

                            if (!string.IsNullOrEmpty(classAlvoAlt.CODIGOCIDADEFAT))
                            {
                                EnderFat.CodigoCidade = classAlvoAlt.CODIGOCIDADEFAT;
                            }

                            if (!string.IsNullOrEmpty(classAlvoAlt.ZIP_CODEFAT))
                            {
                                EnderFat.Cep = classAlvoAlt.ZIP_CODEFAT;
                            }

                            EnderecoFat.Add(EnderFat);


                            classAlvo.Enderecos = EnderecoFat;


                        }


                        json = JsonConvert.SerializeObject(classAlvo, new JsonSerializerSettings
                        {
                            NullValueHandling = NullValueHandling.Ignore
                        });
                    }

                    SqlCommand cmd = new SqlCommand();
                    // Abrir a conexão com o banco
                    cmd.Connection = conexao.conectar();


                    // Definir o comando como execução de uma procedure
                    cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    // Adicionando os parâmetros necessários
                    cmd.Parameters.AddWithValue("@PedidoMagento", classinfAdicionais.PEDMAGNTO);
                    cmd.Parameters.AddWithValue("@Origem", " ");  // Substitua "valor_da_origem" pelo valor desejado
                    cmd.Parameters.AddWithValue("@Mensagem", " ");  // Passando a mensagem de erro
                    cmd.Parameters.AddWithValue("@Tipo", "EXCLUI");  // Substitua "erro" ou ajuste conforme necessário

                    try
                    {
                        // Executar a stored procedure
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        // Tratar erro caso a execução falhe
                        Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                Dados :
                                 Pedido Magento : {classinfAdicionais.PEDMAGNTO}
                                 Origiem : 
                                 Mensagem : 
                                 Tipo : INSERE";
                    }
                    conexao.desconectar();

                    var stringContent = new StringContent(json, Encoding.UTF8, "application/json");
                    var result = client.PostAsync(Dominio + Url, stringContent).Result;
                    var content = result.Content.ReadAsStringAsync().Result;
                    Result = content;


                    if (result.IsSuccessStatusCode)
                    {
                        TemRegistro = true;

                    }
                    else
                    {
                        TemRegistro = false;

                        Result = JsonConvert.DeserializeObject(content);
                        string str = JsonConvert.SerializeObject(Result);
                        dynamic obj = JsonConvert.DeserializeObject(str);
                        Message = obj.Message;

                        int statusCode = (int)result.StatusCode;
                        string mensagemErro = $@"
                        Plugin.: PostEntidade
                        Operação.: Inclusão de Entidade
                        Mensagem: Erro na inclusão da entidade. Detalhes do erro: {obj.Message}.
                        Código do Status: {statusCode}
                        Tipo: API";



                        // Abrir a conexão com o banco
                        cmd.Connection = conexao.conectar();

                        // Definir o comando como execução de uma procedure
                        cmd.CommandText = "User_Manage_TabelaErros";  // Nome da stored procedure
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.Parameters.Clear(); 
                        // Adicionando os parâmetros necessários
                        cmd.Parameters.AddWithValue("@PedidoMagento", classinfAdicionais.PEDMAGNTO);  
                        cmd.Parameters.AddWithValue("@Origem", "ENTIDADE");  // Substitua "valor_da_origem" pelo valor desejado
                        cmd.Parameters.AddWithValue("@Mensagem", mensagemErro + mensagemErroSlcFoneEmail );  // Passando a mensagem de erro
                        cmd.Parameters.AddWithValue("@Tipo", "INSERE");  // Substitua "erro" ou ajuste conforme necessário

                        try
                        {
                            // Executar a stored procedure
                            cmd.ExecuteNonQuery();
                            conexao.desconectar();
                        }
                        catch (Exception ex)
                        {
                            // Tratar erro caso a execução falhe
                            Message = $@"Erro ao chamar a stored procedure User_Manage_TabelaErros: {ex.Message}
                                Dados :
                                 Pedido Magento : {classinfAdicionais.PEDMAGNTO}
                                 Origiem : Entidade
                                 Mensagem :  {mensagemErro}
                                 Tipo : INSERE";
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                Success = false;
                Message = ex.Message;
            }
        }
    }
}
