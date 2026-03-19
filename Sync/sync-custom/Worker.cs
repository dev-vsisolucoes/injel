using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using com.sotisolutions.khronus.dal;
using System.Net;
using System.IO;
using Newtonsoft.Json.Linq;
using Khronus.Framework.Util;
using System.Windows.Forms;
using System.Data;
using MySql.Data.MySqlClient;
using System.Xml;
using Google.Apis.Sheets.v4;
using Google.Apis.Auth.OAuth2;
using System.Threading;
using Google.Apis.Util.Store;
using Google.Apis.Services;
using Google.Apis.Sheets.v4.Data;
using System.Text.RegularExpressions;

namespace Vsi.Sync.Custom
{
    public sealed class Worker
    {
        private static DataAccessLayerManager dataAccessLayerManager;
        //private static OmieManager omieManager;
        private static Worker worker;

        private bool threadIsRunning1 = false;
        private bool threadIsRunning2 = false;
        private bool threadIsRunning3 = false;
        private bool threadIsRunning4 = false;

        //private String fileName;
        //private object openFileDialog1;
        private static String apiKey = "";
        private static String googleSpreadSheetId = "";
        private static String googleSpreadSheetAddress = "";

        private static Stack<int> userCruzeiro = new Stack<int>();
        private static Stack<int> userAnhanguera = new Stack<int>();
        private static DataTable usersDataTable;
        //private static int funil1 = 0;

        public String AppName { get; } = "VSI Sync INJEL";
        public String LogFileName { get; } = "vsi-sync.log";
        public String About { get; } = String.Format("{0}\n\n{1}\n{2}\n{3}", "Desenvolvido por VSI Soluções, 2020", "Suporte", "Fone: 15 98129-2551", "Email: suporte@vsisolucoes.com.br");

        private Worker()
        {

        }
        public static Worker GetInstance()
        {
            if (worker == null)
            {
                try
                {
                    HttpWebRequest request = (HttpWebRequest)WebRequest.Create("http://www.vsisolucoes.com.br/app/cmanager/core/rest/v1.0/index.php?endpoint=aplicacao&filter=GERAN_CODIGO='injel'");

                    using (var twitpicResponse = (HttpWebResponse)request.GetResponse())
                    using (var reader = new StreamReader(twitpicResponse.GetResponseStream()))
                    {
                        var objText = reader.ReadToEnd();

                        JObject joResponse = JObject.Parse(objText);

                        JArray array = (JArray)joResponse["status_message"];

                        String server = StringUtilities.toString(array[0]["GERAN_BD_SERVIDOR"]);
                        String port = StringUtilities.toString(array[0]["GERAN_BD_PORTA"]);
                        String database = StringUtilities.toString(array[0]["GERAN_BD_NOME"]);
                        String user = StringUtilities.toString(array[0]["GERAN_BD_USUARIO"]);
                        String password = StringUtilities.toString(array[0]["GERAN_BD_SENHA"]);
                        String options = StringUtilities.toString(array[0]["GERAN_BD_OPCOES"]);

                        String connection = "server=" + server + ";port=" + port + ";database=" + database + ";Uid=" + user + ";Pwd=" + password;

                        dataAccessLayerManager = DataAccessLayerManager.getInstance();
                        dataAccessLayerManager.ConnectionProvider = DataAccessLayerManager.ConnectionProviders.MYSQL;
                        dataAccessLayerManager.ConnectionString = connection;
                    }

                    //
                    //
                    //
                    //String key = String.Empty;

                    //DataTable dataTable = dataAccessLayerManager.ExecuteReader("SELECT * FROM sysah WHERE SYSAH_NOME=@SYSAH_NOME", new MySqlParameter[]{
                    //    new MySqlParameter("SYSAH_NOME", "PARAM_0001"),
                    //});

                    //if (dataTable.Rows.Count > 0)
                    //{
                    //    apiKey = StringUtilities.toString(dataTable.Rows[0]["SYSAH_VALOR"]);
                    //}

                    //
                    //
                    //
                    //String secret = String.Empty;

                    //dataTable = dataAccessLayerManager.ExecuteReader("SELECT * FROM sysah WHERE SYSAH_NOME=@SYSAH_NOME", new MySqlParameter[]{
                    //    new MySqlParameter("SYSAH_NOME", "PARAM_0002"),
                    //});

                    //if (dataTable.Rows.Count > 0)
                    //{
                    //    googleSpreadSheetId = StringUtilities.toString(dataTable.Rows[0]["SYSAH_VALOR"]);
                    //}

                    //dataTable = dataAccessLayerManager.ExecuteReader("SELECT * FROM sysah WHERE SYSAH_NOME=@SYSAH_NOME", new MySqlParameter[]{
                    //    new MySqlParameter("SYSAH_NOME", "PARAM_0003"),
                    //});

                    //if (dataTable.Rows.Count > 0)
                    //{
                    //    googleSpreadSheetAddress = StringUtilities.toString(dataTable.Rows[0]["SYSAH_VALOR"]);
                    //}

                    worker = new Worker();
                }
                catch (Exception)
                {

                }
            }

            return worker;
        }
        public void Run()
        {
            if (!threadIsRunning1)
            {
                Thread thread = new Thread(new ThreadStart(thread1));
                thread.Start();
            }

            if (!threadIsRunning2)
            {
                Thread thread = new Thread(new ThreadStart(thread2));
                thread.Start();
            }

            if (!threadIsRunning3)
            {
                Thread thread = new Thread(new ThreadStart(thread3));
                thread.Start();
            }

            if (!threadIsRunning4)
            {
                Thread thread = new Thread(new ThreadStart(thread4));
                thread.Start();
            }
        }

        private void thread1()
        {
            //Object ret = Vsi.Sync.Custom.Worker.GetInstance().SyncGoogleSheet(null);

            //if (ret != null)
            //{
            //    Utilities.LogApp(ret);
            //}
        }
        private void thread2()
        {
           //Object 
           // ret = Vsi.Sync.Custom.Worker.GetInstance().SyncUsuario(null);

           // //if (ret != null)
           // //{
           // //    Utilities.LogApp(ret);
           // //}

           // ret = Vsi.Sync.Custom.Worker.GetInstance().SyncNegocios(null);

           // //if (ret != null)
           // //{
           // //    Utilities.LogApp(ret);
           // //}
        }

        private void thread3()
        {

        }

        private void thread4()
        {

        }

        public Object SyncGoogleSheet(Label outPut)
        {
            Object ret = null;

            if (threadIsRunning1)
            {
                return ret;
            }

            threadIsRunning1 = true;

            int lastRow = 2;

            try
            {
                DataTable dataTable = dataAccessLayerManager.ExecuteReader("SELECT * FROM sysah WHERE SYSAH_NOME=@SYSAH_NOME", new MySqlParameter[]{
                    new MySqlParameter("SYSAH_NOME", "PARAM_0004"),
                });

                if (dataTable.Rows.Count > 0)
                {
                    lastRow = NumberUtilities.parseInt(dataTable.Rows[0]["SYSAH_VALOR"]) + 1;
                }

                //String spreadsheetId = "1Rkk03okvh5GpqaKvqTrC3FWyHSIq8qToDTjZK6ncU1k";

                //String googleSheetAddress = Microsoft.VisualBasic.Interaction.InputBox(
                //    "Informe o endereço da planilha Google Sheet",
                //    this.Text,
                //    "https://docs.google.com/spreadsheets/d/1Rkk03okvh5GpqaKvqTrC3FWyHSIq8qToDTjZK6ncU1k"
                //);

                //if (String.IsNullOrEmpty(googleSheetAddress))
                //{
                //    return;
                //}
                //String googleSheetAddress = "https://docs.google.com/spreadsheets/d/1Rkk03okvh5GpqaKvqTrC3FWyHSIq8qToDTjZK6ncU1k";

                

                String[] Scopes = { SheetsService.Scope.SpreadsheetsReadonly };

                UserCredential credential;

                using (var stream =
                    new FileStream("credentials.json", FileMode.Open, FileAccess.Read))
                {
                    // The file token.json stores the user's access and refresh tokens, and is created
                    // automatically when the authorization flow completes for the first time.
                    string credPath = "token.json";
                    credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                        GoogleClientSecrets.Load(stream).Secrets,
                        Scopes,
                        "user",
                        CancellationToken.None,
                        new FileDataStore(credPath, true)).Result;

                    //Console.WriteLine("Credential file saved to: " + credPath);
                }

                // Create Google Sheets API service.
                var service = new SheetsService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = AppName,
                });

                // Define request parameters.
                //String spreadsheetId = "1Rkk03okvh5GpqaKvqTrC3FWyHSIq8qToDTjZK6ncU1k";
                //String range = "Página1!A2:S99999999";
                String range = "Página1!A" + lastRow + ":U99999999";
                SpreadsheetsResource.ValuesResource.GetRequest request = service.Spreadsheets.Values.Get(googleSpreadSheetId, range);

                // Prints the names and majors of students in a sample spreadsheet:

                // https://docs.google.com/spreadsheets/d/1BxiMVs0XRA5nFMdKvBdBZjgmUUqptlbs74OgvE2upms/edit
                ValueRange response = request.Execute();

                IList<IList<Object>> values = response.Values;
                if (values != null && values.Count > 0)
                {
                    //progressBar1.Maximum = values.Count;

                    foreach (var row in values)
                    {
                        int codigo = NumberUtilities.parseInt(row[0]);
                        String nomeProprio = StringUtilities.toString(row[1]);
                        String email = StringUtilities.toString(row[2]);
                        String telefonePrincipal = StringUtilities.toString(row[3]);
                        String telefone = StringUtilities.toString(row[4]);
                        String tipoEntrada = StringUtilities.toString(row[5]);
                        String curso = StringUtilities.toString(row[6]);
                        String tipoSIAA = StringUtilities.toString(row[7]);
                        String origemLead = StringUtilities.toString(row[8]);
                        DateTime dtProva = Utilities.parseDate(row[9]);
                        DateTime dtInscricao = Utilities.parseDate(row[10]);
                        String situacao = StringUtilities.toString(row[11]);
                        String unidade = StringUtilities.toString(row[12]);
                        String CPF = StringUtilities.toString(row[13]);
                        DateTime dtMatricula = Utilities.parseDate(row[14]);
                        String IES = StringUtilities.toString(row[15]);
                        String RGM = StringUtilities.toString(row[16]);
                        String responsavel = StringUtilities.toString(row[17]);
                        String tag = StringUtilities.toString(row[18]);
                        String whatsAppApi = StringUtilities.toString(row[19]);

                        if (String.IsNullOrEmpty(nomeProprio))
                        {
                            continue;
                        }

                        String hash = CryptoUtilities.GetMD5Hash(nomeProprio + email + telefonePrincipal + telefone + tipoEntrada + curso + tipoSIAA + origemLead + dtProva + dtInscricao + situacao + unidade + CPF + dtMatricula + IES + RGM + responsavel + tag + whatsAppApi);

                        //NegocioBO negocioBO = new NegocioBO().Find(0, email, null);

                        //if (negocioBO == null)
                        //{
                        //    negocioBO = new NegocioBO();
                        //    //negocioBO.GERAU_ID = hash;
                        //    negocioBO.GERAU_FILIAL = 0;
                        //    negocioBO.GERAU_CODIGO = codigo;
                        //    negocioBO.GERAU_NOME_PROPRIO = nomeProprio;
                        //    negocioBO.GERAU_EMAIL = email;
                        //    negocioBO.GERAU_FONE_PRINCIPAL = telefonePrincipal;
                        //    negocioBO.GERAU_FONE = telefone;
                        //    negocioBO.GERAU_TP_ENTRADA = tipoEntrada;
                        //    negocioBO.GERAU_CURSO = curso;
                        //    negocioBO.GERAU_TP_SIAA = tipoSIAA;
                        //    negocioBO.GERAU_ORIGEM_LEAD = origemLead;
                        //    negocioBO.GERAU_DT_PROVA = dtProva;
                        //    negocioBO.GERAU_DT_INSCRICAO = dtInscricao;
                        //    negocioBO.GERAU_SITUACAO = situacao;
                        //    negocioBO.GERAU_UNIDADE = unidade;
                        //    negocioBO.GERAU_CPF = CPF;
                        //    negocioBO.GERAU_DT_MATRICULA = dtMatricula;
                        //    negocioBO.GERAU_IES = IES;
                        //    negocioBO.GERAU_RGM = RGM;
                        //    negocioBO.GERAU_RESPONSAVEL = responsavel;
                        //    negocioBO.GERAU_TAG = tag;
                        //    negocioBO.GERAU_WHATSAPP_API = whatsAppApi;
                        //    negocioBO.GERAU_HASH = hash;
                        //    negocioBO.GERAU_STATUS = "00";

                        //    ret = negocioBO.Insert();

                        //    if (ret != null)
                        //    {
                        //        break;
                        //    }
                        //}
                        //else
                        //{
                        //    if (!StringUtilities.toString(negocioBO.GERAU_HASH).Equals(hash))
                        //    {
                        //        ret = negocioBO.Delete();

                        //        if (ret != null)
                        //        {
                        //            break;
                        //        }

                        //        //negocioBO.GERAU_ID = hash;
                        //        negocioBO.GERAU_FILIAL = 0;
                        //        negocioBO.GERAU_CODIGO = codigo;
                        //        negocioBO.GERAU_NOME_PROPRIO = nomeProprio;
                        //        negocioBO.GERAU_FONE_PRINCIPAL = telefonePrincipal;
                        //        negocioBO.GERAU_FONE = telefone;
                        //        negocioBO.GERAU_TP_ENTRADA = tipoEntrada;
                        //        negocioBO.GERAU_CURSO = curso;
                        //        negocioBO.GERAU_TP_SIAA = tipoSIAA;
                        //        negocioBO.GERAU_ORIGEM_LEAD = origemLead;
                        //        negocioBO.GERAU_DT_PROVA = dtProva;
                        //        negocioBO.GERAU_DT_INSCRICAO = dtInscricao;
                        //        negocioBO.GERAU_SITUACAO = situacao;
                        //        negocioBO.GERAU_UNIDADE = unidade;
                        //        negocioBO.GERAU_CPF = CPF;
                        //        negocioBO.GERAU_DT_MATRICULA = dtMatricula;
                        //        negocioBO.GERAU_IES = IES;
                        //        negocioBO.GERAU_RGM = RGM;                                
                        //        negocioBO.GERAU_RESPONSAVEL = responsavel;
                        //        negocioBO.GERAU_TAG = tag;
                        //        negocioBO.GERAU_WHATSAPP_API = whatsAppApi;

                        //        negocioBO.GERAU_HASH = hash;
                        //        negocioBO.GERAU_STATUS = "00";

                        //        ret = negocioBO.Insert();

                        //        if (ret != null)
                        //        {
                        //            break;
                        //        }
                        //    }
                        //    else
                        //    {
                        //        if (!negocioBO.GERAU_CODIGO.Equals(codigo))
                        //        {
                        //            //negocioBO.GERAU_ID = hash;
                        //            //negocioBO.GERAU_FILIAL = 0;
                        //            negocioBO.GERAU_CODIGO = codigo;
                        //            negocioBO.GERAU_NOME_PROPRIO = nomeProprio;
                        //            negocioBO.GERAU_FONE_PRINCIPAL = telefonePrincipal;
                        //            negocioBO.GERAU_FONE = telefone;
                        //            negocioBO.GERAU_TP_ENTRADA = tipoEntrada;
                        //            negocioBO.GERAU_CURSO = curso;
                        //            negocioBO.GERAU_TP_SIAA = tipoSIAA;
                        //            negocioBO.GERAU_ORIGEM_LEAD = origemLead;
                        //            negocioBO.GERAU_DT_PROVA = dtProva;
                        //            negocioBO.GERAU_DT_INSCRICAO = dtInscricao;
                        //            negocioBO.GERAU_SITUACAO = situacao;
                        //            negocioBO.GERAU_UNIDADE = unidade;
                        //            negocioBO.GERAU_CPF = CPF;
                        //            negocioBO.GERAU_DT_MATRICULA = dtMatricula;
                        //            negocioBO.GERAU_IES = IES;
                        //            negocioBO.GERAU_RGM = RGM;
                        //            negocioBO.GERAU_RESPONSAVEL = responsavel;
                        //            negocioBO.GERAU_TAG = tag;
                        //            negocioBO.GERAU_WHATSAPP_API = whatsAppApi;
                        //            negocioBO.GERAU_HASH = hash;
                        //            negocioBO.GERAU_STATUS = "00";

                        //            ret = negocioBO.Update();

                        //            if (ret != null)
                        //            {
                        //                break;
                        //            }
                        //        }
                        //    }
                        //}

                        lastRow++;

                        //progressBar1.Value++;

                        //Application.DoEvents();
                    }
                }

                //dataGridView1.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                Utilities.LogApp(ex);

                lastRow = lastRow - 1;
            }

            //this.Enabled = true;
            //progressBar1.Visible = false;
            //progressBar1.Value = 0;

            dataAccessLayerManager.ExecuteScalar("UPDATE sysah SET SYSAH_VALOR=@SYSAH_VALOR WHERE SYSAH_NOME=@SYSAH_NOME",
                new MySqlParameter[]{
                        new MySqlParameter("SYSAH_NOME", "PARAM_0004"),
                        new MySqlParameter("SYSAH_VALOR", lastRow-1),
            });

            threadIsRunning1 = false;

            return ret;
        }
       
    }
}
