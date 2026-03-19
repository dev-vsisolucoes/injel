                        //string uri = $"{endpoint}";

                        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls13;

                        ////SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13 | System.Security.Authentication.SslProtocols.Tls11,
                        ////UseDefaultCredentials = true

                        ////ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        ////ServicePointManager.DefaultConnectionLimit = 9999;
                        ////ServicePointManager.Expect100Continue = true;
                        ////ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                        ////ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

                        //providerResult = GetHttpClient(
                        //    endpoint,
                        //    new StringContent(parans, Encoding.UTF8, "application/json"),
                        //    HttpMethod.Post
                        //);

                        //if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        //{
                        //    throw new Exception(providerResult.Message);
                        //}

                        ////ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, errors) =>
                        ////{
                        ////    // local dev, just approve all certs
                        ////    //if (development) return true;
                        ////    return true;

                        ////    //return errors == SslPolicyErrors.None;
                        ////};
                        ///

                        //var parans = ToJson(new { name = name, phone = phone });

                        //var client = new HttpClient();
                        //var request = new HttpRequestMessage(HttpMethod.Post, "https://webhook.letalk.com.br/8a8dd2a6-5659-485f-ac92-ecdac882f90b");
                        //var content = new StringContent("{\r\n    \"name\": \"VSI Soluções Teste6\",\r\n    \"phone\": \"5515997409919\"\r\n}", null, "application/json");
                        //request.Content = content;

                        //var response = client.SendAsync(request).ConfigureAwait(false);

                        //var responseInfo = response.GetAwaiter().GetResult();

                        //responseInfo.EnsureSuccessStatusCode();

                        //Console.WriteLine(responseInfo.Content.ReadAsStringAsync().Result);


                        //var httpClientHandler = new HttpClientHandler
                        //{
                        //    SslProtocols = System.Security.Authentication.SslProtocols.Tls12 | System.Security.Authentication.SslProtocols.Tls13 | System.Security.Authentication.SslProtocols.Tls11,
                        //    UseDefaultCredentials = true
                        //};

                        //var client = new HttpClient(httpClientHandler);


                        //var request = new HttpRequestMessage(HttpMethod.Post, endpoint);

                        //var content = new StringContent(
                        //    ToJson(new { name = name, phone = phone }),
                        //    Encoding.UTF8,
                        //    "application/json"
                        //);

                        //request.Content = content;

                        //var response = client.SendAsync(request).ConfigureAwait(false);

                        //var responseInfo = response.GetAwaiter().GetResult();

                        ////responseInfo.EnsureSuccessStatusCode();

                        //string result = responseInfo.Content.ReadAsStringAsync().Result;

                        //if (!responseInfo.IsSuccessStatusCode)
                        //{
                        //    if (responseInfo.StatusCode == System.Net.HttpStatusCode.BadRequest)
                        //    {
                        //        throw new HttpRequestException($"{result}", null, responseInfo.StatusCode);
                        //    }
                        //    else if (responseInfo.StatusCode == System.Net.HttpStatusCode.NotFound)
                        //    {
                        //        result = null;
                        //    }
                        //    else
                        //    {
                        //        throw new HttpRequestException(result, null, responseInfo.StatusCode);
                        //    }
                        //}

                        //                        var options = new RestClientOptions("https://webhook.letalk.com.br/8a8dd2a6-5659-485f-ac92-ecdac882f90b")
                        //                        {
                        //                            MaxTimeout = -1,
                        //                        };
                        //                        var client = new RestClient(options);
                        //                        var request = new RestRequest("https://webhook.letalk.com.br/8a8dd2a6-5659-485f-ac92-ecdac882f90b", Method.Post);
                        //                        request.AddHeader("Content-Type", "application/json");
                        //                        var body = @"{
                        //" + "\n" +
                        //                        @"    ""name"": ""VSI Soluções Teste6"",
                        //" + "\n" +
                        //                        @"    ""phone"": ""5515997409919""
                        //" + "\n" +
                        //                        @"}";
                        //                        request.AddStringBody(body, DataFormat.Json);

                        //                        var response = client.ExecuteAsync(request).ConfigureAwait(false);

                        //                        var responseInfo = response.GetAwaiter().GetResult();

                        //                        Console.WriteLine(responseInfo.Content);










            ////uno
            //string id = Encrypt("companyId=599sd9875296&type=1"); //O98GEugwu30lfHT7jeBcomGw3PdfgfLR3r/bY/PG/sE=
            //id = HttpUtility.UrlEncode(id); //O98GEugwu30lfHT7jeBcomGw3PdfgfLR3r%2fbY%2fPG%2fsE%3d   
            ////string c3 = Convert.ToHexString(Encoding.UTF8.GetBytes(c1)).ToLower();

            //////diginet
            ////id = Encrypt("companyId=599sd9875298&type=1"); //O98GEugwu30lfHT7jeBcotZMaf5qFq4gRnfBxY9Hq+M=

            //////helloweb
            ////id = Encrypt("companyId=599sd9875299&type=1"); //O98GEugwu30lfHT7jeBcohBIFgY22ddAfbp8IkXJcNY=

            ////string d1 = HttpUtility.UrlDecode(id);
            ////d1 = Decrypt(d1);

            //string decrypted = Decrypt(UrlDecode(id));

            //NameValueCollection values = HttpUtility.ParseQueryString(decrypted);

            //id = Encrypt("companyId=599sd9875295&type=2"); //https://www.vsisolucoes.com.br/vsintegra6/api/v1/system/events/webhook/O98GEugwu30lfHT7jeBcoj5jknUEL2v9cGK+t+3QZ1I=
            //                                               //id = HttpUtility.UrlEncode(id); //O98GEugwu30lfHT7jeBcoj5jknUEL2v9cGK%2bt%2b3QZ1I%3d




            //id = Encrypt(id);

            //string hexString = ToHex(id).ToLower();

            ////id = new Guid(id).ToString();

            ////Guid guidId = Guid.Parse("xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx");
            ////string guidValue = guidId.ToString("D"); //return with hyphens

            //neomat
            string id = "companyId=599sd9875295&type=0"; // empresa
            id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //YwBvAG0AcABhAG4AeQBJAGQAPQA1ADkAOQBzAGQAOQA4ADcANQAyADkANQAmAHQAeQBwAGUAPQAwAA==

            id = "companyId=599sd9875295&type=1"; // contato
            id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //YwBvAG0AcABhAG4AeQBJAGQAPQA1ADkAOQBzAGQAOQA4ADcANQAyADkANQAmAHQAeQBwAGUAPQAxAA==

            id = "companyId=599sd9875295&type=2"; // negocio
            id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //YwBvAG0AcABhAG4AeQBJAGQAPQA1ADkAOQBzAGQAOQA4ADcANQAyADkANQAmAHQAeQBwAGUAPQAyAA==


            id = Encoding.Unicode.GetString(Convert.FromBase64String(id));

            //uno
            id = "companyId=599sd9875296&type=1";
            id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //YwBvAG0AcABhAG4AeQBJAGQAPQA1ADkAOQBzAGQAOQA4ADcANQAyADkANgAmAHQAeQBwAGUAPQAxAA==

            //diginet
            id = "companyId=599sd9875298&type=1";
            id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //YwBvAG0AcABhAG4AeQBJAGQAPQA1ADkAOQBzAGQAOQA4ADcANQAyADkAOAAmAHQAeQBwAGUAPQAxAA==

            //helloweb
            id = "companyId=599sd9875299&type=1";
            id = Convert.ToBase64String(Encoding.Unicode.GetBytes(id)); //YwBvAG0AcABhAG4AeQBJAGQAPQA1ADkAOQBzAGQAOQA4ADcANQAyADkAOQAmAHQAeQBwAGUAPQAxAA==




              private void Roleta()
        {

            Roulette roulette = Find<Roulette>(FormatString("Name like '%{0}%'", "Araraquara MCMV"));

            if (roulette != null)
            {
                IEnumerable<RoulettePerUser> roulettePerUsers = BusinessObjectManager.ListByFilter<RoulettePerUser>("CRMAN_ROULETTE_ID='" + roulette.Id + "' AND CRMAN_LOGGED = 1 ");

                string usuariosRoleta = "";

                foreach (RoulettePerUser roulettePerUser in roulettePerUsers)
                {
                    User user2 = Find<User>(FormatString("Id='{0}'", roulettePerUser.UserId));

                    bool found = user2 != null;

                    if (found)
                    {
                        usuariosRoleta += user2.Number + ";";
                    }
                }

                //if (!usuariosRoleta.Contains(ToString(contact.Responsible.Id)))
                //{
                //    user = ProcessRoulette(cityRoleta);

                //    if (user == null)
                //    {
                //        break;
                //    }

                //    responsibleId = ToLong(user.Number);

                //}

            }
        }



        //
        //Backup 12/10/2023
        //

        using Khronus.Framework.DataAccess.Components;
using System.Collections;
using System.Data;
using VSIntegra.Framework.v6007.Core;
using VSIntegra.Framework.v6007.Core.Exceptions;
using VSIntegra.Framework.v6007.Model.Crm;
using VSIntegra.Framework.v6007.Model.System;
using VSIntegra.Framework.v6007.Provider;
using VSIntegra.Framework.v6007.Provider.GoogleSheet;
using VSIntegra.Framework.v6007.Provider.Letalk;
using VSIntegra.Framework.v6007.Provider.Letalk.Model;
using VSIntegra.Framework.v6007.Provider.Moskit;
using VSIntegra.Framework.v6007.Provider.Moskit.Model;

namespace Tasks
{
    class Program : TaskBase
    {
        //
        // Para debug
        // 
        private static void Main()
        {
            if (IsAppRunning())
            {
                Environment.Exit(0);
            }

            string INTEGRATION_ID = "a35771b3-a190-488b-bfa4-afe700db9c0c";

            Program worker = new Program();
            worker.IntegrationId = INTEGRATION_ID;
            worker.IsRunning = true;
            worker.DebugMode = true;

            WorkerService workerService = new WorkerService(worker);
            workerService.Execute();

            Console.WriteLine($"{GetAssemblyName()} inicializado");
            Console.WriteLine($"{GetAssemblyName()} pressione qualquer tecla para fechar");

            Console.ReadLine();
        }

        //
        // Monitora os usuarios do moskit e envia para o vsintegra
        // PUBLICADO
        private void TaskMonitorarUsuariosMoskit()
        {
            Log("TaskMonitorarUsuariosMoskit iniciado...");

            try
            {
                ProviderBase moskitProvider = GetProvider<MoskitProvider>("864998e8-7ca5-44db-8270-10d0c5c3f896");

                IEnumerable moskitUsers = moskitProvider.List<MoskitUser>();

                foreach (MoskitUser moskitUser in moskitUsers)
                {
                    User user = Find<User>($"CompanyId='{Store}' AND Number={moskitUser.Id}");

                    bool found = user != null;

                    if (!found)
                    {
                        user = new User();

                        //user = GetNumerator(Store, "sysaj");
                        user.Number = ToString(moskitUser.Id);
                        user.RouletteJoin = true;
                        user.RouletteUsed = false;
                        user.Type = "US";
                        user.Password = "123";

                    }

                    user.CompanyId = Store;
                    user.IntegrationCode = "360IMOB";
                    user.Name = moskitUser.Name;
                    user.Email = moskitUser.Username;
                    user.Username = moskitUser.Username;
                    user.TeamId = "360IMOB";
                    //user.TeamId = ToString(moskitUser.Team?.Id);
                    user.Inactive = !moskitUser.Active;

                    object ret = (!found) ? Add(user) : Update(user);

                    if (ret != null)
                    {
                        throw new GeneralException(ToString(ret));
                    }
                }
            }
            catch (Exception e)
            {
                Log(e);
            }

            Log("TaskMonitorarUsuariosMoskit finalizado");

            Delay(60);
        }

        // Sempre que um novo contato entrar na planilha GoogleSheet deve-se enviar para o MOSKIT
        //  - Criar o contato e negócio no MOSKIT
        //  - Utilizar um roleta para distribuir os negócios entre os vendedores
        // PUBLICADO V6.0.0.6
        private void TaskMonitorarGoogleSheetParaMoskit()
        {
            Log("TaskMonitorarGoogleSheetParaMoskit iniciado...");

            try
            {
                ProviderBase moskitProvider = GetProvider<MoskitProvider>("864998e8-7ca5-44db-8270-10d0c5c3f896");
                ProviderBase googleSheetProvider = GetProvider<GoogleSheetProvider>("864998e8-7ca5-44db-8270-10d0c5c3f897");

                string SHEET_ID = ToString(GetCustomParameter("NegociosNovosPlanilhaId", "1mgTXsmvdI3Ao93D_RzoXTlR9OtxRGb9-4iyv9gIxuRY"));
                int rouletteCode = ToInt(GetCustomParameter("NegociosNovosRoletaCodigo", 1));
                int currentRow = ToInt(GetCustomParameter("NegociosNovosPlanilhaUltimaLinhaLida", 2));
                //long stageCode = ToLong(GetCustomParameter("NegociosNovosEtapaCodigo", 213079));

                //// Lista de todas as etapas 'Lead novo'
                //List<MoskitStage> stages = moskitProvider.List<MoskitStage>(
                //    new MoskitProviderParam("name", "like", new object[] { "Lead novo" })
                //).ToList();

                IEnumerable rows = googleSheetProvider.List<List<object>>(
                    new GoogleSheetProviderParam(SHEET_ID, $"A{currentRow}:J99999999")
                );

                foreach (object row in rows)
                {
                    try
                    {
                        if (!IsRunning)
                        {
                            return;
                        }

                        List<object> columns = (List<object>)row;

                        string datetime = ToString(columns[0]);
                        string pageName = ToString(columns[1]);
                        string formName = ToString(columns[2]);
                        string fullName = ToString(columns[3]);
                        string phoneNumber = ToString(columns[4]);
                        string email = ClearString(columns[5], clearSpaces: true).ToLower();
                        string campaignName = columns.Count > 6 ? ToString(columns[6]) : "[SEM CAMPANHA]";
                        string adName = columns.Count > 7 ? ToString(columns[7]) : null;
                        string source = columns.Count > 8 ? ToString(columns[8]) : null;
                        string media = columns.Count > 9 ? ToString(columns[9]) : null;

                        if (IsNullOrEmpty(fullName) || IsNullOrEmpty(phoneNumber) || IsNullOrEmpty(campaignName) || IsNullOrEmpty(adName))
                        //if (IsNullOrEmpty(fullName) || IsNullOrEmpty(phoneNumber) || IsNullOrEmpty(campaignName) || IsNullOrEmpty(adName) || IsNullOrEmpty(media))
                        {
                            throw new DiscardedException("Os campos Nome, Telefone, Campanha, Anuncio e Midia devem ser preenchidos");
                        }

                        //if (IsNullOrEmpty(fullName) || IsNullOrEmpty(phoneNumber) || IsNullOrEmpty(campaignName) || IsNullOrEmpty(adName) || IsNullOrEmpty(media))
                        //{
                        //    throw new Exception("Os campos Nome, Telefone, Campanha, Anuncio e Midia devem ser preenchidos");
                        //}

                        string cityName = Substring(campaignName, 1, campaignName.IndexOf("]") - 1);

                        string cityRoleta = cityName;


                        ////
                        ////Comentado hoje 26/07/2023
                        ////
                        //string cityRoleta = cityName.Contains("Araraquara") ? "Araraquara" : cityName;//cityName.Substring(0, cityName.IndexOf(" "));

                        //if (cityName.ToLower().Contains("cityName"))
                        //{
                        //    string aqui = null;
                        //}
                        ////
                        ////Fim comentado
                        ////

                        //// Obter um usuário da roleta, 
                        //// O campo campaignName tem o nome da cidade
                        //// e foi criado uma roleta para cada cidade
                        //User user = ProcessRoulette(cityRoleta);

                        //if (user == null)
                        //{
                        //    break;
                        //}

                        //long responsibleId = ToLong(user.Number);

                        //
                        // Vamos pegar o funil e etapa agora
                        //

                        //string pipelineName = $"Funil corretor - {cityName}";

                        //ProviderResult providerResult = moskitProvider.Get<MoskitPipeline>(
                        //    new MoskitProviderParam("name", "like", new object[] { pipelineName })
                        //);

                        //if(providerResult.Status == 500)
                        //{
                        //    throw new Exception(providerResult.Message);
                        //}

                        //MoskitPipeline pipeline = (MoskitPipeline)providerResult.Detail;

                        //bool found = pipeline != null;

                        //if(!found)
                        //{
                        //    throw new Exception($"Funil {pipelineName} não encontrado");
                        //}

                        //MoskitStage stage = stages.FirstOrDefault(e => e.Pipeline.Id == pipeline.Id);

                        //found = stage != null;

                        //if (!found)
                        //{
                        //    throw new Exception($"Etapa 'Lead novo' não encontrada para o Funil {pipelineName}");
                        //}

                        // Regra para se obter qual etapa e funil irá entrar o leads
                        // conforme o fabio
                        //{"id": 62916, "name": "SDR" }, //Lead novo = 285437
                        //{"id": 63258, "name": "Funil corretor - Leme"}, //Lead novo = 287183
                        //{"id": 63125, "name": "Funil corretor - Limeira"}, //Lead novo = 286801
                        //{"id": 63257, "name": "Funil corretor - São Carlos"}, //Lead novo = 287172
                        //{"id": 63254, "name": "Funil corretor - Mococa"}, //Lead novo = 287151
                        //{"id": 63255, "name": "Funil corretor - Matão"}, //Lead novo = 287158
                        //{"id": 63256, "name": "Funil corretor - Araraquara"}, //Lead novo = 287165
                        //{"id": 63307, "name": "Funil corretor - Boituva"}, //Lead novo = 287403
                        //{"id": 63308, "name": "Funil corretor - Penapolis"} //Lead novo = 287410

                        // leme, limeira e são carlos -> SDR

                        long stageId = 0;

                        //switch (cityName.ToLower())
                        //{
                        //    case "leme": stageId = 287183; break;
                        //    case "limeira": stageId = 286801; break;
                        //    case "são carlos":
                        //        stageId = 287172; break;
                        //    //stageId = 285437; break;

                        //    case "mococa": stageId = 287151; break;
                        //    case "matão": stageId = 287158; break;
                        //    case "araraquara": stageId = 287165; break;
                        //    case "araraquara mcmv": stageId = 287165; break;
                        //    case "araraquara damha": stageId = 287165; break;
                        //    case "araraquara loteamento": stageId = 287165; break;
                        //    case "araraquara map": stageId = 303342; break;
                        //    case "boituva": stageId = 287403; break;
                        //    case "penapolis": stageId = 287410; break;
                        //    case "americana": stageId = 294143; break;
                        //    case "ourinhos": stageId = 294136; break;
                        //    case "birigui": stageId = 298480; break;
                        //    case "assis": stageId = 301060; break;
                        //    case "araçatuba": stageId = 301076; break;
                        //    case "araras": stageId = 304121; break;

                        //    case "luiz antonio": stageId = 305031; break;
                        //    case "morro agudo": stageId = 305001; break;
                        //    case "tupã": stageId = 305178; break;
                        //    case "tabatinga": stageId = 314048; break;
                        //}

                        if (cityName.ToLower().Equals("araraquara mcmv") || cityName.ToLower().Equals("araraquara damha") || cityName.ToLower().Equals("araraquara loteamento"))
                        {
                            //    case "araraquara mcmv": stageId = 287165; break;
                            //    case "araraquara damha": stageId = 287165; break;
                            //    case "araraquara loteamento": stageId = 287165; break;

                            cityName = "araraquara";
                        }


                        ProviderResult providerResult = moskitProvider.Get<MoskitPipeline>(
                            new MoskitProviderParam("name", "like", new object[] { cityName })
                        );

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        {
                            throw new GeneralException(providerResult.Message);
                        }

                        MoskitPipeline moskitPipeline = (MoskitPipeline)providerResult.Detail;

                        if (moskitPipeline == null)
                        {
                            throw new DiscardedException($"Funil não encontrado {cityName}");
                        }


                        MoskitStage moskitStage = moskitProvider.List<MoskitStage>(
                            new MoskitProviderParam("pipeline", "one_of", new object[] { moskitPipeline.Id })
                        ).Where(e => e.Name.ToLower().Equals("lead novo")).FirstOrDefault();

                        if (moskitStage == null)
                        {
                            string aqui = "";
                        }

                        stageId = moskitStage.Id;


                        //if (cityName.Contains("Araraquara"))
                        //{
                        //    stageId = 287165;
                        //}

                        // Buscar o contato por email, telefone
                        providerResult = moskitProvider.Get<MoskitContact>(
                            new MoskitProviderParam("emails", "like", new object[] { email })
                        );

                        MoskitContact contact = (MoskitContact)providerResult.Detail;

                        bool found = contact != null;

                        if (!found)
                        {
                            providerResult = moskitProvider.Get<MoskitContact>(
                                new MoskitProviderParam("phones", "like", new object[] { phoneNumber })
                            );

                            contact = (MoskitContact)providerResult.Detail;
                        }

                        found = contact != null;

                        if (found && contact.Deals != null)
                        {
                            throw new DiscardedException("Já adicionado");
                            string aq = "";
                        }

                        long responsibleId = found ? ToLong(contact.Responsible.Id) : 0;

                        User user = null;

                        //
                        //Se já existir um cadastro com o usuario da roleta manter o mesmo responsável.
                        //
                        if (found)
                        {
                            Roulette roulette = Find<Roulette>(FormatString("Name='{0}'", cityRoleta));

                            if (roulette != null)
                            {
                                IEnumerable<RoulettePerUser> roulettePerUsers = BusinessObjectManager.ListByFilter<RoulettePerUser>("CRMAN_ROULETTE_ID='" + roulette.Id + "' AND CRMAN_LOGGED = 1 ");

                                string usuariosRoleta = "";

                                foreach (RoulettePerUser roulettePerUser in roulettePerUsers)
                                {
                                    User user2 = Find<User>(FormatString("Id='{0}'", roulettePerUser.UserId));

                                    found = user2 != null;

                                    if (found)
                                    {
                                        usuariosRoleta += user2.Number + ";";
                                    }
                                }

                                if (!usuariosRoleta.Contains(ToString(contact.Responsible.Id)))
                                {
                                    user = ProcessRoulette(cityRoleta);

                                    if (user == null)
                                    {
                                        break;
                                    }

                                    responsibleId = ToLong(user.Number);
                                }
                            }
                        }

                        if (!found)
                        {
                            user = ProcessRoulette(cityRoleta);

                            if (user == null)
                            {
                                DataTable dataTable = DataAccessManager.ExecuteDataTable(
                                    $"SELECT * FROM crman \r\n" +
                                    $"INNER JOIN sysaj ON sysaj.SYSAJ_ID=crman.CRMAN_USER_ID " +
                                    $"INNER JOIN crmam ON crmam.CRMAM_ID=crman.CRMAN_ROULETTE_ID " +
                                    $"WHERE CRMAM_NAME='{cityRoleta}' AND CRMAN_LOGGED = 1 AND SYSAJ_INACTIVE = 0 " +
                                    $"ORDER BY CRMAN_POSITION ASC", null);

                                if (dataTable.Rows.Count > 0)
                                {
                                    break;
                                }
                                //
                                //Selecionar os usuarios da roleta e verificar se realmente não tem o usuário
                                //Está retornando nulo mesmo tendo usuários para usar.
                                //

                                user = ProcessRoulette(cityRoleta);

                                if (user == null)
                                {
                                    //break;
                                    throw new DiscardedException($"Usuário para a cidade {cityRoleta} não encontrado  ");
                                }                                
                            }

                            responsibleId = ToLong(user.Number);

                            contact = new MoskitContact();
                            contact.DateCreated = DateTime.Now.AddMinutes(-3);
                            contact.CreatedBy = new MoskitIdentity(responsibleId);

                            contact.Name = fullName;
                            contact.Phones = !String.IsNullOrEmpty(phoneNumber) ? new MoskitPhone[] { new MoskitPhone(phoneNumber) } : null;
                            contact.Emails = !String.IsNullOrEmpty(email) ? new MoskitEmail[] { new MoskitEmail(email) } : null;
                        }

                        contact.Responsible = new MoskitIdentity(responsibleId);

                        providerResult = !found ? moskitProvider.Post(contact) : moskitProvider.Put(contact);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        {
                            throw new Exception(providerResult.Message);
                        }

                        contact = (MoskitContact)providerResult.Detail;

                        //}

                        // Criação do negocio
                        MoskitDeal deal = new MoskitDeal();
                        deal.DateCreated = DateTime.Now.AddMinutes(-3);// ToDate(datetime).AddMinutes(-1);// DateTime.Now;
                        deal.CreatedBy = new MoskitIdentity(responsibleId);
                        deal.Responsible = new MoskitIdentity(responsibleId);
                        //deal.Stage = new MoskitStage(stageCode);
                        deal.Stage = new MoskitStage(stageId);
                        deal.Status = MoskitDeal.OPEN;
                        deal.Name = fullName;
                        deal.Contacts = contact != null ? new MoskitContact[] { contact } : null;
                        deal.Origin = media;
                        deal.CustomFields = new MoskitCustomField[]
                        {
                            new MoskitCustomField("CF_lXODObiYCB3lGmaN",campaignName),
                            new MoskitCustomField("CF_g40MLBiPC1jVJD29", adName),
                            new MoskitCustomField("CF_42AmaJiZCLLO0Djl", cityName),
                        };

                        providerResult = moskitProvider.Post(deal);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        {
                            throw new Exception(providerResult.Message);
                        }

                        currentRow++;
                    }
                    catch (DiscardedException e)
                    {
                        currentRow++;
                    }
                    catch (Exception e)
                    {
                        Log(e);
                    }

                    object ret = SetCustomParameter("NegociosNovosPlanilhaUltimaLinhaLida", currentRow);

                    if (ret != null)
                    {
                        throw new Exception(ToString(ret));
                    }
                }
            }
            catch (Exception e)
            {
                Log(e);
            }

            Log("TaskMonitorarGoogleSheetParaMoskit finalizado");

            Delay(60);
        }

        //
        // Sempre que um novo contato for criado no MOSKIT deve-se enviá-lo ao LETALK
        // PUBLICADO
        public void TaskMonitorarContatosMoskitParaLeTalk()
        {
            Log("TaskMonitorarContatosMoskitParaLeTalk iniciado...");

            try
            {
                ProviderBase moskitProvider = GetProvider<MoskitProvider>("864998e8-7ca5-44db-8270-10d0c5c3f896");

                IEnumerable events = List<Event>("Type=0 AND Status='00'", "CreateDateTime ASC");

                foreach (Event eventt in events)
                {
                    if (!IsRunning)
                    {
                        return;
                    }

                    ProviderResult providerResult;

                    try
                    {
                        JObject oEvent = JObject.Parse(eventt.EventText);

                        JObject data = JObject.Parse(ToString(oEvent["data"]));

                        string dealId = ToString(data["id"]);

                        // Buscar o contato por email, telefone
                        providerResult = moskitProvider.Get<MoskitDeal>(dealId);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        {
                            throw new Exception(providerResult.Message);
                        }

                        MoskitDeal deal = (MoskitDeal)providerResult.Detail;

                        bool found = deal != null;

                        if (!found)
                        {
                            throw new Exception("O negocio não foi encontrado");
                        }

                        string name = deal.Name;
                        string cityName = FormatStringToUpper(deal.GetCustomField("CF_42AmaJiZCLLO0Djl")?.TextValue);

                        long responsavelId = ToLong(deal.Responsible.Id);

                        if (deal.Contacts == null || deal.Contacts.Length == 0)
                        {
                            throw new DiscardedException($"Contato não encontrado para o negócio {name}");
                        }

                        long contactId = deal.Contacts.Length > 0 ? deal.Contacts[deal.Contacts.Length - 1].Id : 0;

                        providerResult = moskitProvider.Get<MoskitContact>(contactId);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        {
                            throw new Exception(providerResult.Message);
                        }

                        MoskitContact contact = (MoskitContact)providerResult.Detail;

                        if (contact == null)
                        {
                            throw new DiscardedException($"Contato não encontrado para o negócio {name}");
                        }

                        if (contact.Phones == null || contact.Phones.Length == 0)
                        {
                            throw new FailedException("Contato sem telefone");
                        }

                        string phone = contact.Phones[0].Number;

                        // 
                        // Obtem os endpoint do letalk de acordo com a cidade, definida no ultimo negocio aberto
                        //
                        //string endpoint = null;

                        if (IsNullOrEmpty(cityName))
                        {
                            throw new FailedException($"Cidade {cityName} não registrada para o negócio {name}");
                        }

                        ////
                        //// Metodo antigo
                        ////
                        //switch (cityName.ToLower())
                        //{
                        //    case "leme": endpoint = "https://webhook.letalk.com.br/38f258b6-b758-4b4a-b14b-779a1d9b1954"; break;
                        //    case "limeira": endpoint = "https://webhook.letalk.com.br/8a8dd2a6-5659-485f-ac92-ecdac882f90b"; break;
                        //    case "mococa": endpoint = "https://webhook.letalk.com.br/8679f139-d272-4733-b4aa-91c89442bf53"; break;
                        //    case "matão": endpoint = "https://webhook.letalk.com.br/196d4b5d-6d04-4e89-baf5-09692254e8e7"; break;
                        //    case "boituva": endpoint = "https://webhook.letalk.com.br/10822ab3-eb0a-434b-a0a2-26c342a523a1"; break;
                        //    case "penapolis": endpoint = "https://webhook.letalk.com.br/9b4fb86e-2576-4ac4-b40f-c6a56c43fc56"; break;
                        //    case "americana": endpoint = "https://webhook.letalk.com.br/ce1f0c46-c619-42bb-86a1-cda6d60f9059"; break;
                        //    case "ourinhos": endpoint = "https://webhook.letalk.com.br/7c949a2c-48d5-4292-b375-eadd1079e3ed"; break;
                        //    case "birigui": endpoint = "https://webhook.letalk.com.br/90b08413-07c9-46c3-9766-061d01656fec"; break;

                        //    case "araraquara mcmv":
                        //        switch (responsavelId)
                        //        {
                        //            // Guilherme Alves de Mira Nunes
                        //            case 95509: endpoint = "https://webhook.letalk.com.br/d496d004-767d-4424-a291-82a5bc34cd55"; break;

                        //            // Julia Christina Zanon
                        //            case 95511: endpoint = "https://webhook.letalk.com.br/802012b0-d396-46bb-b017-11e412affe9a"; break;

                        //            // Ivandir Henrique Toso
                        //            case 95508: endpoint = "https://webhook.letalk.com.br/5979fbe7-a5b2-491d-9455-9a9caf23632a"; break;

                        //            // Ana Nunes
                        //            case 98082: endpoint = "https://webhook.letalk.com.br/c98a66c4-dbb8-4590-96d3-6a1cafff1d29"; break;
                        //        }

                        //        break;

                        //    case "araraquara damha":
                        //        switch (responsavelId)
                        //        {
                        //            // Guilherme Alves de Mira Nunes
                        //            case 95509: endpoint = "https://webhook.letalk.com.br/87db27ce-93f8-4172-8739-25da4eff003f"; break;

                        //            // Julia Christina Zanon
                        //            case 95511: endpoint = "https://webhook.letalk.com.br/52d6629e-ec09-4ef8-9f39-acaa5afb9e11"; break;

                        //            // Ivandir Henrique Toso
                        //            case 95508: endpoint = "https://webhook.letalk.com.br/ccec4348-dafc-4468-9baf-62bf411dac95"; break;

                        //            // Ana Nunes
                        //            case 98082: endpoint = "https://webhook.letalk.com.br/a8e7734f-7847-4bf1-8e86-a08ffda602eb"; break;
                        //        }
                        //        break;

                        //    case "araraquara loteamento":
                        //        switch (responsavelId)
                        //        {
                        //            // Guilherme Alves de Mira Nunes
                        //            case 95509: endpoint = "https://webhook.letalk.com.br/22422e60-18aa-41f4-8f0e-a7c7ebf70c36"; break;

                        //            // Julia Christina Zanon
                        //            case 95511: endpoint = "https://webhook.letalk.com.br/9f5ceca6-2c80-470d-abc5-f6833bfe0268"; break;

                        //            // Ivandir Henrique Toso
                        //            case 95508: endpoint = "https://webhook.letalk.com.br/96b807de-9f60-4273-a331-7c34907fee89"; break;

                        //            // Ana Nunes
                        //            case 98082: endpoint = "https://webhook.letalk.com.br/d87af999-df06-4b2b-9077-dd4e20a92fd7"; break;
                        //        }
                        //        break;

                        //    case "araraquara":
                        //        switch (responsavelId)
                        //        {
                        //            // Guilherme Alves de Mira Nunes
                        //            case 95509: endpoint = "https://webhook.letalk.com.br/d496d004-767d-4424-a291-82a5bc34cd55"; break;

                        //            // Julia Christina Zanon
                        //            case 95511: endpoint = "https://webhook.letalk.com.br/802012b0-d396-46bb-b017-11e412affe9a"; break;

                        //            // Ivandir Henrique Toso
                        //            case 95508: endpoint = "https://webhook.letalk.com.br/5979fbe7-a5b2-491d-9455-9a9caf23632a"; break;

                        //            // Ana Nunes
                        //            case 98082: endpoint = "https://webhook.letalk.com.br/5979fbe7-a5b2-491d-9455-9a9caf23632a"; break;

                        //        }
                        //        break;

                        //    case "são carlos": //endpoint = "https://webhook.letalk.com.br/5ac9b45e-8626-4c7c-a199-a13e9dd27d73"; break;
                        //        switch (responsavelId)
                        //        {
                        //            // Kamau Vieira da Silva
                        //            case 95506: endpoint = "https://webhook.letalk.com.br/5372831c-3db1-4fc8-a62e-5e9d6eacc729"; break;

                        //            // Adalberto Matroni
                        //            case 95507: endpoint = "https://webhook.letalk.com.br/2f28aba4-a63b-4b80-876e-5263043a100a"; break;

                        //            // Lívia Kusunók
                        //            case 95512: endpoint = "https://webhook.letalk.com.br/aa11cc06-b117-4c33-8bee-4eb94da0fb55"; break;

                        //            // Mariana Moura Bego
                        //            case 95510: endpoint = "https://webhook.letalk.com.br/5ac9b45e-8626-4c7c-a199-a13e9dd27d73"; break;
                        //        }
                        //        break;
                        //}

                        //
                        // Metodo novo
                        //

                        // Passo 1, buscar o usuario
                        User user = Find<User>(FormatString("Number={0}", responsavelId));

                        if (user == null)
                        {
                            throw new FailedException($"Usuário para o responsável {responsavelId} não encontrado  para o negócio {name} cidade {cityName}");
                        }

                        // Passo 2, busca pela cidade+responsavel, caso não encontre, vou buscar somente pela cidade
                        LetalkSetting letalkSetting = Find<LetalkSetting>($"CityId='{cityName}' AND ResponsibleId='{user.Id}'");

                        if (letalkSetting == null)
                        {
                            letalkSetting = Find<LetalkSetting>($"CityId='{cityName}' AND ResponsibleId IS NULL");

                            if (letalkSetting == null)
                            {
                                throw new FailedException($"Usuário para o responsável {responsavelId} não encontrado negócio {name} cidade {cityName}");
                            }
                        }

                        string endpoint = letalkSetting.Url;

                        if (IsNullOrEmpty(endpoint))
                        {
                            throw new DiscardedException($"Nenhum endpoint LETALK encontrado para a cidade = {cityName} e responsável = {responsavelId}{user.Name}  para o negócio {name}");
                        }

                        //string parans = ToJson(new { name = name, phone = phone });

                        //var url = "https://webhook.letalk.com.br/8a8dd2a6-5659-485f-ac92-ecdac882f90b";
                        //var client = new RestClient(url);

                        //var request = new RestRequest(url, Method.Post);

                        //request.AddHeader("Content-Type", "application/json");
                        ////var body = new
                        ////{
                        ////    name = "Ajay Kumar",
                        ////    job = "Developer"
                        ////};
                        //var bodyy = JsonConvert.SerializeObject(parans);
                        //request.AddBody(bodyy, "application/json");
                        //var response = client.ExecuteAsync(request).ConfigureAwait(false);

                        //var responseInfo = response.GetAwaiter().GetResult();

                        //
                        //
                        //
                        LetalkWebhook letalkWebhook = new LetalkWebhook();
                        letalkWebhook.Endpoint = endpoint;
                        letalkWebhook.Raw = new { name = name, phone = phone };

                        LetalkProvider letalkProvider = new LetalkProvider();

                        providerResult = letalkProvider.Post(letalkWebhook);

                        if (providerResult.Status == ProviderResultEnum.INTERNAL_SERVER_ERROR)
                        {
                            throw new Exception(providerResult.Message);
                        }

                        eventt.Status = "10";
                        eventt.StatusReason = "Processado com sucesso";
                        eventt.StatusDetail = null;
                    }
                    catch (Exception e)
                    {
                        HandleEventException(e, eventt);
                    }

                    object ret = Update(eventt);

                    if (ret != null)
                    {
                        throw new GeneralException(ret);
                    }
                }
            }
            catch (Exception e)
            {
                Log(e);
            }

            Log("TaskMonitorarContatosMoskitParaLeTalk finalizado");

            Delay(60);
        }
    }
}