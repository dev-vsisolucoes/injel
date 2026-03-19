using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.IO;
using Newtonsoft.Json.Linq;
using System.Net;
using Google.Apis.Sheets.v4;
using Google.Apis.Auth.OAuth2;
using System.Threading;
using Google.Apis.Util.Store;
using Google.Apis.Services;
using Google.Apis.Sheets.v4.Data;
using Vsi.Sync.Custom;
using Microsoft.VisualBasic.Logging;
using Khronus.Framework.Util;
using com.sotisolutions.khronus.dal;
using System.Text.RegularExpressions;

namespace Vsi.Sync.UI
{
    public partial class ImportUI : Form
    {

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        private DataTable dataTable;

        private static DataAccessLayerManager dataAccessLayerManager;

        private String fileName;
        private String apiKey = "";

        private bool isRunning = false;
        public ImportUI()
        {
            InitializeComponent();
        }

        private void frmMainUI_Load(object sender, EventArgs e)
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

            dataTable = new DataTable();

            dataTable.Columns.Add(new DataColumn("ST", typeof(String)));
            dataTable.Columns.Add(new DataColumn("ID", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Nome Próprio", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Email (Pessoal)", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Telefone (Principal)", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Telefone", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Tipo de Entrada", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Curso", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Tipo SIAA", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Origem do Lead", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Data da Prova", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Data da Inscricao", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Situacao", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Unidade", typeof(String)));
            dataTable.Columns.Add(new DataColumn("CPF", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Data da Matricula", typeof(String)));
            dataTable.Columns.Add(new DataColumn("IES", typeof(String)));
            dataTable.Columns.Add(new DataColumn("RGM", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Responsavel", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Tag", typeof(String)));
            dataTable.Columns.Add(new DataColumn("WhatsApi", typeof(String)));
            dataTable.Columns.Add(new DataColumn("Hash", typeof(String)));

            dataGridView1.DataSource = dataTable;
        }

        private void configuraçõesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //new frmParamUI().ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(String.Format("{0}\n\n{1}\n{2}\n{3}", "Desenvolvido por VSI Soluções, 2020", "Suporte", "Fone: 15 3019-1285/15 9 8129-2551", "Email: suporte@vsisolucoes.com.br"));
        }

        private void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            this.Enabled = false;

            progressBar1.Visible = true;

            try
            {
                openFileDialog1.InitialDirectory = String.IsNullOrEmpty(Vsi.Sync.Properties.Settings.Default.LOCAL) ? Application.StartupPath : new FileInfo(Vsi.Sync.Properties.Settings.Default.LOCAL).DirectoryName;
                openFileDialog1.FileName = String.Empty;
                openFileDialog1.Filter = "CSV files (*.csv)|*.csv";

                int size = -1;
                DialogResult result = openFileDialog1.ShowDialog();
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    Object ret = null;
                    String filename = openFileDialog1.FileName;

                    filename = filename.Replace("\\", "/");

                    String[] lines = File.ReadAllLines(filename, Encoding.Default);

                    int record = 1;
                    int records = lines.Length - 2;

                    dataTable.Rows.Clear();

                    progressBar1.Maximum = lines.Length;

                    foreach (String line in lines)
                    {
                        var array = line.Split(';');

                        var line2 = new List<string>(array);                     

                        //Gravar os dados
                        if (!line.StartsWith("Codigo"))
                        {
                            String codigo = line2[0];

                            String Contato = StringUtilities.toString((line2[1]));
                            String Endereco = line2[2];
                            String Numero = line2[3];
                            String Complemento = line2[4];
                            String EndEnt = line2[5];
                            String Loja = line2[6];
                            String NReduz = line2[7];
                            String Nome = line2[8];
                            String CodMunicipio = line2[9];
                            String Municipio = line2[10];
                            String Telefone = line2[11];
                            String Bairro = line2[12];
                            String CEP = line2[13];
                            String UF = line2[14];
                            String Telefone2 = line2[15];
                            String Fax = line2[16];
                            String Cel = line2[17];
                            String Tipo = line2[18];
                            String IE_RG = line2[19];
                            String CNPJ_CPF = line2[20];
                            String EMAIL = line2[21];
                            String Obs = line2[22];
                            String NomePais = line2[23];
                            String CodPais = line2[24];
                            String DtUCompra = line2[25];
                            DateTime DtCompra = new DateTime();
                            try
                            {
                                DtCompra = ((DateTime)DateUtilities.parse(DtUCompra, "dd/MM/yyyy"));
                            }
                            catch (Exception ex)
                            {

                            }

                            String VlUCompra = line2[26];
                            String VlMCompra = line2[27];
                            
                            String CodRepre = line2[28];
                            String ComissRepre = line2[29];
                            String Bloqueado = line2[30];

                            String DtInc1 = line2[31];

                            DateTime DtInc = new DateTime();
                            try
                            {
                                DtInc = ((DateTime)DateUtilities.parse(DtInc1, "dd/MM/yyyy"));
                            }
                            catch (Exception ex)
                            {

                            }

                            String Transportadora = line2[32];

                            String UtliEndEnt = line2[33];
                            String CNPJEnt = line2[34];
                            String NumEnt = line2[35];
                            String CompEnt = line2[36];
                            String CodMunEnt = line2[37];
                            String MunEnt = line2[38];

                            String BaiEnt = line2[39];
                            String CEPEnt = line2[40];
                            String UFEnt = line2[41];
                            String CNPJCob = line2[42];
                            String EndCob = line2[43];
                            String NumCob = line2[44];

                            String CompCob = line2[45];
                            String CodMunCob = line2[46];
                            String MunCob = line2[47];
                            String BaiCob = line2[48];
                            String CEPCob = line2[49];
                            String UFCob = line2[50];

                            String DiasMaxAtr = line2[51];
                            String CodVeic = line2[52];
                            String DtNasc = line2[53];
                            String NomeContato1 = line2[54];
                            String DeptoContato1 = line2[55];
                            String TelefoneContato1 = line2[56];
                            String tipoCad = line2[57];

                            //String hash = CryptoUtilities.GetMD5Hash(codigo + nomeProprio + email + telefonePrincipal + telefone + tipoEntrada + curso + tipoSIAA + origemLead + dataProva + dataInscricao + situacao + unidade + CPF + dataMatricula + IES + RGM + responsavel + tag + whatsAppApi);

                            NegocioBO negocioBO = new NegocioBO().Find(13, codigo, null);

                            if (negocioBO == null)
                            {
                                negocioBO = new NegocioBO();
                                negocioBO.AN_ID = Guid.NewGuid().ToString();
                                negocioBO.AN_FILIAL = 13;
                                negocioBO.AN_CODIGO = codigo;
                                negocioBO.AN_TIPO_CAD = tipoCad;
                                negocioBO.AN_TIPO_PESSOA = Tipo;
                                negocioBO.AN_NOME = NReduz;
                                negocioBO.AN_NOME_FANTASIA = Nome;
                                negocioBO.AN_RAZAO_SOCIAL = Nome;
                                negocioBO.AN_CNPJ_CPF = CNPJ_CPF;
                                negocioBO.AN_IE_RG = IE_RG;
                                negocioBO.AN_COD_CEP = CEP;
                                negocioBO.AN_CEP_NUMERO = CEP;
                                negocioBO.AN_ENDERECO = Endereco;
                                negocioBO.AN_BAIRRO = Bairro;
                                negocioBO.AN_COD_CIDADE = CodMunicipio;
                                negocioBO.AN_COD_UF = "35";
                                negocioBO.AN_COD_PAIS = CodPais;
                                negocioBO.AN_NUMERO = Numero;
                                negocioBO.AN_COMPLEMENTO = Complemento;                                
                                negocioBO.AN_EMAIL = EMAIL;
                                negocioBO.AN_EMAIL_NF = EMAIL;
                                negocioBO.AN_FONE1 = Telefone;
                                negocioBO.AN_FONE2 = Telefone2;

                                negocioBO.AN_CEL = Cel;
                                negocioBO.AN_FAX = Fax;
                                negocioBO.AN_RAMAL = Fax;
                                negocioBO.AN_COD_CLIENTE = "";
                                negocioBO.AN_TIPO_CAD_CLIENTE = "";
                                negocioBO.AN_COD_CLIENTE_ENTREGA = "";
                                negocioBO.AN_TIPO_CAD_CLIENTE_ENTR = "";
                                negocioBO.AN_COD_CLIENTE_COBRANCA = "";
                                negocioBO.AN_TIPO_CAD_CLIENTE_COBR = "";
                                negocioBO.AN_COD_CLIENTE_FATURA = "";


                                negocioBO.AN_TIPO_CAD_CLIENTE_FAT = "";
                                negocioBO.AN_COD_TRANSPORTADORA = "";
                                negocioBO.AN_TIPO_CAD_TRANSP = "";
                                negocioBO.AN_COD_ATIVIDADE = "";
                                negocioBO.AN_COD_VENDEDOR = "";
                                negocioBO.AN_COD_ORCAMENTISTA = "";
                                negocioBO.AN_COD_COND_COMERCIAL = "";
                                negocioBO.AN_TIPO_CAD_VENDEDOR = "";
                                negocioBO.AN_CONTATO = "";
                                negocioBO.AN_SETOR_CONTATO = "";

                                negocioBO.AN_BLOQUEIO = "";
                                negocioBO.AN_MOTIVO_BLOQ = "";
                                negocioBO.AN_PGTO_ANTECIPADO = "";
                                negocioBO.AN_OBS = Obs;
                                negocioBO.AN_RECEBE_COMISSAO = "";
                                negocioBO.AN_COMISSAO = "";
                                negocioBO.AN_COD_COND_PGTO = "";
                                negocioBO.AN_COD_CLASS = "";
                                negocioBO.AN_COD_CARGO = "";
                                negocioBO.AN_TP_REMUN = "";

                                negocioBO.AN_SITUACAO = "";
                                negocioBO.AN_DT_ADMISSAO = "";
                                negocioBO.AN_DT_DEMISSAO = "";
                                negocioBO.AN_HORA_DIA = "";
                                negocioBO.AN_HORAS_ALM = "";
                                negocioBO.AN_ENTRADA1 = "";
                                negocioBO.AN_SAIDA1 = "";
                                negocioBO.AN_ENTRADA2 = "";
                                negocioBO.AN_SAIDA2 = "";
                                negocioBO.AN_FOTO = "";


                                negocioBO.AN_EST_CIVIL = "";
                                negocioBO.AN_SEXO = "";
                                negocioBO.AN_DT_NASC = "";
                                negocioBO.AN_SALARIO = "";
                                negocioBO.AN_VENCTO_ASO = "";
                                negocioBO.AN_AVISO_ASO = "";
                                negocioBO.AN_CRT = 1;
                                negocioBO.AN_INSC_MUNICIPAL = "";
                                negocioBO.AN_CNAE = "";
                                negocioBO.AN_HOME_PAGE = "";

                                negocioBO.AN_LOGOTIPO = "";
                                negocioBO.AN_PROPAGANDA = "";
                                negocioBO.AN_LIMITE_CREDITO_UTILIZA = "";
                                negocioBO.AN_LIMITE_CREDITO_VALOR = "";
                                negocioBO.AN_LIMITE_CREDITO_DATA_VENCTO = "";

                                if (Tipo.Equals("J"))
                                {
                                    negocioBO.AN_IND_IE_DEST = 1;
                                }
                                else
                                {
                                    negocioBO.AN_IND_IE_DEST = 9;
                                }
                               
                                negocioBO.AN_INATIVO = 0;
                                negocioBO.AN_DT_ULT_ALT = DateTime.Now;
                                negocioBO.AN_USU_ULT_ALT = "administrador";
                                negocioBO.LIXO_AN_COD_TIPO_PROPOSTA = "";
                                negocioBO.AN_PERC_LUCRO = "";

                                negocioBO.AN_DT_CADASTRO = DtInc;
                                negocioBO.AN_DT_INCLUSAO = DtInc;
                                negocioBO.AN_USU_INCLUSAO = 1;
                                negocioBO.AN_ALERTA_VENDA_ATRASO = "";
                                negocioBO.AN_CERT_DIGITAL_TIPO = "";
                                negocioBO.AN_CERT_DIGITAL_SENHA = "";
                                negocioBO.AN_CERT_DIGITAL = "";

                                ret = negocioBO.Insert();

                                //if (ret == null)
                                //{
                                //    dataTable.Rows.Add(new Object[] { "", codigo, nomeProprio, email, telefonePrincipal, telefone, tipoEntrada, curso, tipoSIAA, origemLead, dataProva, dataInscricao, situacao, unidade, CPF, dataMatricula, IES, RGM,responsavel,tag, whatsAppApi, hash });
                                //}
                            }
                            else
                            {
                                //if (!negocioBO.GERAU_ID.Equals(hash))
                                //{
                                ret = negocioBO.Delete();

                                if (ret != null)
                                {
                                    break;
                                }

                                negocioBO = new NegocioBO();
                                negocioBO.AN_ID = Guid.NewGuid().ToString();
                                negocioBO.AN_FILIAL = 13;
                                negocioBO.AN_CODIGO = codigo;
                                negocioBO.AN_TIPO_CAD = tipoCad;
                                negocioBO.AN_TIPO_PESSOA = Tipo;
                                negocioBO.AN_NOME = NReduz;
                                negocioBO.AN_NOME_FANTASIA = Nome;
                                negocioBO.AN_RAZAO_SOCIAL = Nome;
                                negocioBO.AN_CNPJ_CPF = CNPJ_CPF;
                                negocioBO.AN_IE_RG = IE_RG;
                                negocioBO.AN_COD_CEP = CEP;
                                negocioBO.AN_CEP_NUMERO = CEP;
                                negocioBO.AN_ENDERECO = Endereco;
                                negocioBO.AN_BAIRRO = Bairro;
                                negocioBO.AN_COD_CIDADE = CodMunicipio;
                                negocioBO.AN_COD_UF = "35";
                                negocioBO.AN_COD_PAIS = CodPais;
                                negocioBO.AN_NUMERO = Numero;
                                negocioBO.AN_COMPLEMENTO = Complemento;
                                negocioBO.AN_EMAIL = EMAIL;
                                negocioBO.AN_EMAIL_NF = EMAIL;
                                negocioBO.AN_FONE1 = Telefone;
                                negocioBO.AN_FONE2 = Telefone2;

                                negocioBO.AN_CEL = Cel;
                                negocioBO.AN_FAX = Fax;
                                negocioBO.AN_RAMAL = "";
                                negocioBO.AN_COD_CLIENTE = "";
                                negocioBO.AN_TIPO_CAD_CLIENTE = "";
                                negocioBO.AN_COD_CLIENTE_ENTREGA = "";
                                negocioBO.AN_TIPO_CAD_CLIENTE_ENTR = "";
                                negocioBO.AN_COD_CLIENTE_COBRANCA = "";
                                negocioBO.AN_TIPO_CAD_CLIENTE_COBR = "";
                                negocioBO.AN_COD_CLIENTE_FATURA = "";


                                negocioBO.AN_TIPO_CAD_CLIENTE_FAT = "";
                                negocioBO.AN_COD_TRANSPORTADORA = "";
                                negocioBO.AN_TIPO_CAD_TRANSP = "";
                                negocioBO.AN_COD_ATIVIDADE = "";
                                negocioBO.AN_COD_VENDEDOR = "";
                                negocioBO.AN_COD_ORCAMENTISTA = "";
                                negocioBO.AN_COD_COND_COMERCIAL = "";
                                negocioBO.AN_TIPO_CAD_VENDEDOR = "";
                                negocioBO.AN_CONTATO = "";
                                negocioBO.AN_SETOR_CONTATO = "";

                                negocioBO.AN_BLOQUEIO = "";
                                negocioBO.AN_MOTIVO_BLOQ = "";
                                negocioBO.AN_PGTO_ANTECIPADO = "";
                                negocioBO.AN_OBS = Obs;
                                negocioBO.AN_RECEBE_COMISSAO = "";
                                negocioBO.AN_COMISSAO = "";
                                negocioBO.AN_COD_COND_PGTO = "";
                                negocioBO.AN_COD_CLASS = "";
                                negocioBO.AN_COD_CARGO = "";
                                negocioBO.AN_TP_REMUN = "";

                                negocioBO.AN_SITUACAO = "";
                                negocioBO.AN_DT_ADMISSAO = "";
                                negocioBO.AN_DT_DEMISSAO = "";
                                negocioBO.AN_HORA_DIA = "";
                                negocioBO.AN_HORAS_ALM = "";
                                negocioBO.AN_ENTRADA1 = "";
                                negocioBO.AN_SAIDA1 = "";
                                negocioBO.AN_ENTRADA2 = "";
                                negocioBO.AN_SAIDA2 = "";
                                negocioBO.AN_FOTO = "";


                                negocioBO.AN_EST_CIVIL = "";
                                negocioBO.AN_SEXO = "";
                                negocioBO.AN_DT_NASC = "";
                                negocioBO.AN_SALARIO = "";
                                negocioBO.AN_VENCTO_ASO = "";
                                negocioBO.AN_AVISO_ASO = "";
                                negocioBO.AN_CRT = 1;
                                negocioBO.AN_INSC_MUNICIPAL = "";
                                negocioBO.AN_CNAE = "";
                                negocioBO.AN_HOME_PAGE = "";

                                negocioBO.AN_LOGOTIPO = "";
                                negocioBO.AN_PROPAGANDA = "";
                                negocioBO.AN_LIMITE_CREDITO_UTILIZA = "";
                                negocioBO.AN_LIMITE_CREDITO_VALOR = "";
                                negocioBO.AN_LIMITE_CREDITO_DATA_VENCTO = "";

                                if (Tipo.Equals("J"))
                                {
                                    negocioBO.AN_IND_IE_DEST = 1;
                                }
                                else
                                {
                                    negocioBO.AN_IND_IE_DEST = 9;
                                }

                                negocioBO.AN_INATIVO = 0;
                                negocioBO.AN_DT_ULT_ALT = DateTime.Now;
                                negocioBO.AN_USU_ULT_ALT = "administrador";
                                negocioBO.LIXO_AN_COD_TIPO_PROPOSTA = "";
                                negocioBO.AN_PERC_LUCRO = "";

                                negocioBO.AN_DT_CADASTRO = DtInc;
                                negocioBO.AN_DT_INCLUSAO = DtInc;
                                negocioBO.AN_USU_INCLUSAO = 1;
                                negocioBO.AN_ALERTA_VENDA_ATRASO = "";
                                negocioBO.AN_CERT_DIGITAL_TIPO = "";
                                negocioBO.AN_CERT_DIGITAL_SENHA = "";
                                negocioBO.AN_CERT_DIGITAL = "";

                                ret = negocioBO.Insert();
                            }

                            progressBar1.Value++;

                            Application.DoEvents();
                        }
                    }

                    dataGridView1.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                LogApp(ex);
            }

            this.Enabled = true;
            progressBar1.Visible = false;
            progressBar1.Value = 0;
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            //Object ret = Vsi.Sync.Custom.Worker.GetInstance().SyncEtapas(null);

            //if (ret != null)
            //{
            //    //logApp(ret);

            //    MessageBox.Show(StringUtilities.toString(ret));
            //}
            //else
            //{
            //    MessageBox.Show("Sincronização executada com sucesso");
            //}
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //this.Enabled = false;

            //if (dataGridView1.Rows.Count == 0)
            //{
            //    return;
            //}

            //
            //progressBar1.Visible = false;

            //progressBar1.Value = 0;

            Thread thread = new Thread(new ThreadStart(threadOne));
            thread.Start();
        }

        private void frmMainUI_FormClosing(object sender, FormClosingEventArgs e)
        {
            //save();
        }

        private void save()
        {
            
        }
        private void salvarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //save();
        }
        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            
        }

        private void threadOne()
        {
            //Object ret = null;

            //ret = SyncNegocios(null);

            //if (ret != null)
            //{
            //    LogApp(ret);
            //}
        }

        public Object SyncNegocios(Label outPut)
        {
            Object ret = null;

            return BooleanUtilities.parse(ret) ? null : ret;
        }
        
        private void LogApp(Exception ex)
        {
            LogApp(ex.Message);
        }

        private void LogApp(Object message)
        {
            LogApp(StringUtilities.toString(message));
        }

        private void LogApp(String message)
        {
            MessageBox.Show(message);
        }

        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
                this.Enabled = false;

                progressBar1.Visible = true;

                try
                {
                    openFileDialog1.InitialDirectory = String.IsNullOrEmpty(Vsi.Sync.Properties.Settings.Default.LOCAL) ? Application.StartupPath : new FileInfo(Vsi.Sync.Properties.Settings.Default.LOCAL).DirectoryName;
                    openFileDialog1.FileName = String.Empty;
                    openFileDialog1.Filter = "CSV files (*.csv)|*.csv";

                    int size = -1;
                    DialogResult result = openFileDialog1.ShowDialog();
                    if (result == System.Windows.Forms.DialogResult.OK)
                    {
                        Object ret = null;
                        String filename = openFileDialog1.FileName;

                        filename = filename.Replace("\\", "/");

                        String[] lines = File.ReadAllLines(filename, Encoding.Default);

                        int record = 1;
                        int records = lines.Length - 2;

                        dataTable.Rows.Clear();

                        progressBar1.Maximum = lines.Length;

                        foreach (String line in lines)
                        {
                            var array = line.Split(';');

                            var line2 = new List<string>(array);

                            //Gravar os dados
                            if (!line.StartsWith("Codigo"))
                            {
                                String codigo = line2[0];
                                String Descricao = StringUtilities.toString((line2[1]));
                                //Regex.Replace(Descricao.Replace(System.Environment.NewLine, Descricao), @"(\r\n?|\n)", Descricao);
                            
                                String Grupo = line2[2];
                                String Unidade = line2[3];

                                String DtUCompra1 = line2[4];
                                DateTime DtUCompra = new DateTime();
                                try
                                {
                                DtUCompra = ((DateTime)DateUtilities.parse(DtUCompra1, "dd/MM/yyyy hh:mm"));
                                }
                                catch (Exception ex)
                                {

                                }

                                DateTime DtUEntrada = new DateTime();
                                try
                                {
                                DtUEntrada = ((DateTime)DateUtilities.parse(DtUCompra1, "dd/MM/yyyy hh:mm"));
                                }
                                catch (Exception ex)
                                {

                                }                            

                                float VlACompra = NumberUtilities.parseFloat(line2[5]);
                                String ForUCompra = line2[6];
                                float VlCompra = NumberUtilities.parseFloat(line2[7]);
                                float Markup = NumberUtilities.parseFloat(line2[8]);
                                float VlVenda = NumberUtilities.parseFloat(line2[9]);
                                int PontoComp = NumberUtilities.parseInt(line2[10]);
                                float VlVendaMin = NumberUtilities.parseFloat(line2[11]);
                                String Base = line2[12];
                                String CODBAR = line2[13];
                                String Almox = line2[14];
                                String Bloqueado = line2[15];
                                String ClasFisc = line2[16];
                                String DescTecnica = line2[17];
                                String SitTrib = line2[18];
                                String PercDescMO = line2[19];
                                String SubGrupo = line2[20];
                                String SubstTributaria = line2[21];
                                String Localizacao = line2[22];
                                String ALIQ_APROX_IMP = line2[23];

                            //String hash = CryptoUtilities.GetMD5Hash(codigo + nomeProprio + email + telefonePrincipal + telefone + tipoEntrada + curso + tipoSIAA + origemLead + dataProva + dataInscricao + situacao + unidade + CPF + dataMatricula + IES + RGM + responsavel + tag + whatsAppApi);

                            ProdutoBO produtoBO = new ProdutoBO().Find(13, codigo, null);
                                //NegocioBO negocioBO = new NegocioBO().Find(13, codigo, null);

                            if (produtoBO == null)
                                {
                                produtoBO = new ProdutoBO();
                                produtoBO.ESAO_ID = Guid.NewGuid().ToString();
                                produtoBO.ESAO_FILIAL = 13;
                                produtoBO.ESAO_COD_PRO = codigo;
                                produtoBO.ESAO_TIPO_CAD_PROD = "P";
                                produtoBO.ESAO_REV_PROD = "1";
                                produtoBO.ESAO_NUM_PROD = codigo;
                                produtoBO.ESAO_TIP_PRO = "AC";
                                produtoBO.ESAO_PROD_COMPRA = 1;
                                produtoBO.ESAO_PROD_VENDA = 1;
                                produtoBO.ESAO_DESCRICAO = Descricao;
                                produtoBO.ESAO_COD_UNI_MED = Unidade;
                                produtoBO.ESAO_NCM_PROD = ClasFisc;
                                produtoBO.ESAO_ATIVO = 0;
                                produtoBO.ESAO_DAT_REV = "";
                                produtoBO.ESAO_DAT_VAL = "";
                                produtoBO.ESAO_ORIGEM_PROD = 0;
                                produtoBO.ESAO_SIT_PRO = "LI";
                                produtoBO.ESAO_COD_BARRA = CODBAR;
                                produtoBO.ESAO_CUSTO_LIQ = VlCompra;
                                produtoBO.ESAO_CUSTO_LIQ_DT_ULT_ALTERACAO = DtUCompra;
                                produtoBO.ESAO_CUSTO_MEDIO_PONDERADO = VlCompra;
                                produtoBO.ESAO_CUSTO_ANTERIOR = VlACompra;
                                produtoBO.ESAO_CUSTO_ULTIMO = VlCompra;
                                produtoBO.ESAO_PDV_PRECO_VENDA = VlVenda;
                                produtoBO.ESAO_COD_MOEDA = "000001";
                                produtoBO.ESAO_PERC_DESC = 20;
                                produtoBO.ESAO_EST_MINIMO = PontoComp;

                                produtoBO.ESAO_DT_ULT_ALT = DateTime.Now;
                                produtoBO.ESAO_USU_ULT_ALT = "administrador";
                                produtoBO.ESAO_CUSTO_COMPRA = VlCompra;
                                produtoBO.ESAO_PORC_LUCRO = Markup;
                                produtoBO.ESAO_CUSTO_VENDA = VlVenda;
                                produtoBO.ESAO_DATA_ULT_ENTRADA = DtUEntrada;
                                
                                //produtoBO.AN_INATIVO = 0;

                                ret = produtoBO.Insert();

                                    //if (ret == null)
                                    //{
                                    //    dataTable.Rows.Add(new Object[] { "", codigo, nomeProprio, email, telefonePrincipal, telefone, tipoEntrada, curso, tipoSIAA, origemLead, dataProva, dataInscricao, situacao, unidade, CPF, dataMatricula, IES, RGM,responsavel,tag, whatsAppApi, hash });
                                    //}
                                }
                                else
                                {
                                //if (!negocioBO.GERAU_ID.Equals(hash))
                                //{
                                //ret = produtoBO.Delete();

                                //if (ret != null)
                                //{
                                //    break;
                                //}

                                //produtoBO = new ProdutoBO();
                                //produtoBO.ESAO_ID = Guid.NewGuid().ToString();
                                //produtoBO.ESAO_FILIAL = 13;
                                //produtoBO.ESAO_COD_PRO = codigo;
                                //produtoBO.ESAO_TIPO_CAD_PROD = "P";
                                //produtoBO.ESAO_REV_PROD = "1";
                                //produtoBO.ESAO_NUM_PROD = codigo;
                                //produtoBO.ESAO_TIP_PRO = "AC";
                                //produtoBO.ESAO_PROD_COMPRA = 1;
                                //produtoBO.ESAO_PROD_VENDA = 1;
                                //produtoBO.ESAO_DESCRICAO = Descricao;
                                //produtoBO.ESAO_COD_UNI_MED = Unidade;
                                //produtoBO.ESAO_NCM_PROD = ClasFisc;
                                //produtoBO.ESAO_ATIVO = 0;
                                //produtoBO.ESAO_DAT_REV = "";
                                //produtoBO.ESAO_DAT_VAL = "";
                                //produtoBO.ESAO_ORIGEM_PROD = 0;
                                //produtoBO.ESAO_SIT_PRO = "LI";
                                //produtoBO.ESAO_COD_BARRA = CODBAR;
                                //produtoBO.ESAO_CUSTO_LIQ = VlCompra;
                                //produtoBO.ESAO_CUSTO_LIQ_DT_ULT_ALTERACAO = DtUCompra;
                                //produtoBO.ESAO_CUSTO_MEDIO_PONDERADO = VlCompra;
                                //produtoBO.ESAO_CUSTO_ANTERIOR = VlACompra;
                                //produtoBO.ESAO_CUSTO_ULTIMO = VlCompra;
                                //produtoBO.ESAO_PDV_PRECO_VENDA = VlVenda;
                                //produtoBO.ESAO_COD_MOEDA = "000001";
                                //produtoBO.ESAO_EST_MINIMO = PontoComp;

                                //produtoBO.ESAO_DT_ULT_ALT = DateTime.Now;
                                //produtoBO.ESAO_USU_ULT_ALT = "administrador";
                                //produtoBO.ESAO_CUSTO_COMPRA = VlCompra;
                                //produtoBO.ESAO_PORC_LUCRO = Markup;
                                //produtoBO.ESAO_CUSTO_VENDA = VlVenda;
                                //produtoBO.ESAO_DATA_ULT_ENTRADA = DtUEntrada;
                                
                                ////produtoBO.AN_INATIVO = 0;

                                //ret = produtoBO.Insert();
                            }

                            progressBar1.Value++;

                                Application.DoEvents();
                            }
                        }

                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    LogApp(ex);
                }

                this.Enabled = true;
                progressBar1.Visible = false;
                progressBar1.Value = 0;
            
        }
    }
}