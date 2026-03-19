using Khronus.Framework.DataAccess.Components;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Data;
using VSIntegra.Framework.v6008.Core;
using VSIntegra.Framework.v6008.Provider.Excel;
using VSIntegra.Framework.v6008.Provider.Excel.Model;

namespace Injel.Tasks
{
    class Program : TaskBase
    {
        //
        // Para debug
        // 
        private static void Main()
        {
            const string API_KEY = "96dd6ee6-75d9-4ea7-b9fb-b103006ef315";

            TaskBase task = new Program();
            task.ApiKey = API_KEY;
            task.IsRunning = true;
            task.DebugMode = true;

            TaskService taskService = new TaskService(task);
            taskService.Execute();

            Console.WriteLine($"{GetAssemblyName()} inicializado");
            Console.WriteLine($"{GetAssemblyName()} pressione qualquer tecla para fechar");

            Console.ReadLine();
        }

        //
        // 
        // 
        private void TaskImportarPlanilhaEstoqueIonix()
        {
            Log("TaskImportarEstoqueIonix iniciado...");

            try
            {
                DataAccessManager dataAccessManager = new DataAccessManager();
                dataAccessManager.Provider = ConnectionProviders.MYSQL;
                dataAccessManager.ConnectionString = "server=mysql.vsintegra.com.br;port=3306;database=vsisolucoes04;uid=vsisolucoes04;pwd=v123456;charset=utf8"; //;zeroDateTimeBehavior=convertToNull

                string fullPathFilename = "E:\\Dev\\Injel\\Projetos\\Docs\\Importacao\\estoque2024.xls";

                ExcelProvider excelProvider = new ExcelProvider(fullPathFilename);

                ExcelProviderParam excelProviderParam = new ExcelProviderParam();
                excelProviderParam.SheetIndex = 1;
                excelProviderParam.StartRowIndex = 1;

                IEnumerable excelRows = excelProvider.List<ExcelRow>(excelProviderParam);

                foreach (ExcelRow excelRow in excelRows)
                {
                    try
                    {
                        object ret;

                        string codigo = "";
                        string numProd = ToString(excelRow.Columns[0].Value); // ESAO_NUM_PROD
                        string descricao = ToString(excelRow.Columns[1].Value).Trim(); // ESAO_DESCRICAO
                        string qtd = ToString(ToFloat(excelRow.Columns[2].Value)).Replace(",", ".");
                        string percLucro = ToString(ToDecimal(excelRow.Columns[3].Value)).Replace(",", "."); // ESAO_PORC_LUCRO
                        string codBar = ToString(excelRow.Columns[4].Value).Trim(); // ESAO_COD_BARRA

                        if (!numProd.Equals("004734"))
                        {
                            continue;
                        }

                        string sql = $"SELECT * FROM esao WHERE ESAO_FILIAL=13 AND ESAO_NUM_PROD='{numProd}'";

                        DataTable dataTable1 = dataAccessManager.ExecuteDataTable(sql, null);

                        if (dataTable1.Rows.Count == 0)
                        {
                            //throw new ValidationException($"Produto não encontrado {numProd}");
                            sql = $"INSERT INTO esao (ESAO_ID, ESAO_FILIAL, ESAO_COD_PRO, ESAO_TIPO_CAD_PROD, ESAO_NUM_PROD, ESAO_DESCRICAO, ESAO_COD_BARRA, ESAO_PORC_LUCRO)  " +
                                $"VALUES(UUID(), 13, '{numProd}', 'P', '{numProd}', '{descricao}', '{codBar}', {percLucro})";

                            ret = dataAccessManager.ExecuteNonQuery(sql, null);

                            if (ret != null)
                            {
                                throw new ValidationException($"Falha ao executar {sql}");
                            }

                            codigo = numProd;
                        }
                        else
                        {
                            codigo = ToString(dataTable1.Rows[dataTable1.Rows.Count - 1]["ESAO_COD_PRO"]);
                        }

                        sql = $"UPDATE esao " +
                            $"SET ESAO_DESCRICAO='{descricao}', ESAO_COD_BARRA='{codBar}', ESAO_PORC_LUCRO={percLucro} " +
                            $"WHERE ESAO_FILIAL=13 AND ESAO_COD_PRO='{codigo}'";

                        ret = dataAccessManager.ExecuteNonQuery(sql, null);

                        if (ret != null)
                        {
                            throw new ValidationException($"Falha ao executar {sql}");
                        }

                        sql = $"SELECT * FROM esau WHERE ESAU_FILIAL=13 AND ESAU_COD_LOCAL='000001' AND ESAU_COD_PRODUTO='{codigo}'";

                        DataTable dataTable2 = dataAccessManager.ExecuteDataTable(sql, null);

                        if (dataTable2.Rows.Count == 0)
                        {
                            sql = $"INSERT INTO esau " +
                                $"(ESAU_ID, ESAU_FILIAL, ESAU_COD_LOCAL, ESAU_COD_PRODUTO, ESAU_TIPO_PRODUTO, ESAU_QTD) " +
                                $"VALUES (UUID(), 13, '000001', '{codigo}', 'P', {qtd})";
                        }
                        else
                        {
                            sql = $"UPDATE esau " +
                                $"SET ESAU_QTD={qtd} " +
                                $"WHERE ESAU_FILIAL=13 AND ESAU_COD_LOCAL='000001' AND ESAU_COD_PRODUTO='{codigo}'";
                        }

                        ret = dataAccessManager.ExecuteNonQuery(sql, null);

                        if (ret != null)
                        {
                            throw new ValidationException($"Falha ao executar {sql}");
                        }

                        Log(numProd);
                    }
                    catch (Exception e)
                    {
                        Log(e);
                    }
                }
            }
            catch (Exception e)
            {
                Log(e);
            }

            Log("TaskImportarEstoqueIonix finalizado");

            Delay(60);
        }

        private void TaskImportarClientesTsPro()
        {
            Log("TaskImportarClientesTsPro iniciado...");

            try
            {
                DataAccessManager dataAccessManager1 = new DataAccessManager();
                dataAccessManager1.Provider = ConnectionProviders.MSACCESS;
                dataAccessManager1.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\\Dev\\Injel\\Projetos\\Docs\\Importacao\\TSPRO\\TSPRO.mdb";

                DataAccessManager dataAccessManager2 = new DataAccessManager();
                dataAccessManager2.Provider = ConnectionProviders.MYSQL;
                dataAccessManager2.ConnectionString = "server=mysql.vsintegra.com.br;port=3306;database=vsisolucoes04;uid=vsisolucoes04;pwd=v123456;charset=utf8;ConvertZeroDateTime=true"; //ZeroDateTimeBehavior=convertToNull

                string sql = $"SELECT * FROM cliente ORDER BY Codigo"; //  WHERE Codigo >= '002700'

                DataTable dataTable1 = dataAccessManager1.ExecuteDataTable(sql, null);

                foreach (DataRow dataRow in dataTable1.Rows)
                {
                    string codigo = ToString(dataRow["Codigo"]);
                    string loja = ToString(dataRow["Loja"]);
                    string nReduz = ToString(dataRow["NReduz"]);
                    string nome = ToString(dataRow["Nome"]);
                    string contato = ToString(dataRow["Contato"]);
                    string endereco = ToString(dataRow["Endereco"]);
                    string numero = ToString(dataRow["Numero"]);
                    string complemento = ToString(dataRow["Complemento"]);
                    string codMunicipio = ToString(dataRow["CodMunicipio"]);
                    string municipio = ToString(dataRow["Municipio"]);
                    string bairro = ToString(dataRow["Bairro"]);
                    string cep = StringClear(dataRow["Cep"]);
                    string uf = ToString(dataRow["Uf"]).Equals("MG") ? "31" : "35";
                    string telefone = StringClear(dataRow["Telefone"]);
                    string telefone2 = StringClear(dataRow["Telefone2"]);
                    string fax = StringClear(dataRow["Fax"]);
                    string cel = ToString(dataRow["Cel"]);
                    string tipo = ToString(dataRow["Tipo"]);
                    string ieRg = StringClear(dataRow["Ie_Rg"]);
                    string cnpjCpf = StringClear(dataRow["CNPJ_CPF"]);
                    string email = ToString(dataRow["email"]);
                    string obs = ToString(dataRow["Obs"]);
                    string codPais = ToString(dataRow["CodPais"]);
                    string nomePais = ToString(dataRow["NomePais"]);
                    string indIeDest = ToString(dataRow["Ind_Ie_Dest"]);
                    string dtInc = ToDate(dataRow["DtInc"]).ToString("yyyy-MM-dd");

                    try
                    {
                        //if (IsNullOrEmpty(cnpj))
                        //{
                        //    throw new ValidationException($"Não encontrado: {codigo}-{nReduz}-{cnpj}");
                        //}
                        //if (cnpj != 0)
                        //{
                        //    sql = $"SELECT * FROM esao WHERE ESAO_FILIAL=13 AND TRIM(REPLACE(REPLACE(REPLACE(IFNULL(AN_CNPJ_CPF, ''), '.', ''), '-', ''), '/', ''))='{cnpj}'";
                        //}
                        //else
                        //{
                        //    sql = $"SELECT * FROM esao WHERE ESAO_FILIAL=13 AND TRIM(REPLACE(AN_CNPJ_CPF, '*', ''))='{cnpj}'";
                        //}

                        sql = $"SELECT * FROM tban WHERE AN_FILIAL=13 AND AN_NOME='{nReduz}'";

                        DataTable dataTable2 = dataAccessManager2.ExecuteDataTable(sql, null);

                        if (dataTable2.Rows.Count == 0)
                        {
                            sql = $"SELECT * FROM tban WHERE AN_FILIAL=13 AND AN_CODIGO='{codigo}'";

                            dataTable2 = dataAccessManager2.ExecuteDataTable(sql, null);

                            if (dataTable2.Rows.Count == 0)
                            {
                                sql = $"INSERT INTO tban (" +
                                $"AN_ID, " +
                                $"AN_FILIAL, " +
                                $"AN_CODIGO, " +
                                $"AN_TIPO_CAD," +
                                $"AN_TIPO_PESSOA, " +
                                $"AN_NOME, " +
                                $"AN_NOME_FANTASIA, " +
                                $"AN_RAZAO_SOCIAL, " +
                                $"AN_CNPJ_CPF," +
                                $"AN_IE_RG," +
                                $"AN_COD_CEP," +
                                $"AN_CEP_NUMERO," +
                                $"AN_ENDERECO," +
                                $"AN_BAIRRO," +
                                $"AN_COD_CIDADE," +
                                $"AN_COD_UF," +
                                $"AN_COD_PAIS," +
                                $"AN_NUMERO," +
                                $"AN_COMPLEMENTO," +
                                $"AN_EMAIL," +
                                $"AN_FONE1," +
                                $"AN_FONE2," +
                                $"AN_FAX," +
                                $"AN_CEL," +
                                $"AN_CONTATO," +
                                $"AN_IND_IE_DEST," +
                                $"AN_OBS," +
                                $"AN_DT_CADASTRO," +
                                $"AN_DT_INCLUSAO" +
                                $")  " +
                                $"VALUES(" +
                                $"UUID(), " +
                                $"13, " +
                                $"'{codigo}', " +
                                $"'CL'," +
                                $"'{tipo}', " +
                                $"'{nReduz}', " +
                                $"'{nome}', " +
                                $"'{nome}', " +
                                $"'{cnpjCpf}'," +
                                $"'{ieRg}'," +
                                $"'{cep}'," +
                                $"'{cep}'," +
                                $"'{endereco}'," +
                                $"'{bairro}'," +
                                $"'{codMunicipio}'," +
                                $"'{uf}'," +
                                $"'{codPais}'," +
                                $"'{numero}'," +
                                $"'{complemento}'," +
                                $"'{email}'," +
                                $"'{telefone}'," +
                                $"'{telefone2}'," +
                                $"'{fax}'," +
                                $"'{cel}'," +
                                $"'{contato}'," +
                                $"'{indIeDest}'," +
                                $"'{obs}'," +
                                $"'{dtInc}'," +
                                $"'{dtInc}'" +
                                $")";

                                object ret = dataAccessManager2.ExecuteNonQuery(sql, null);

                                if (ret != null)
                                {
                                    throw new ValidationException($"Falha ao executar {sql}");
                                }
                            }
                            else
                            {
                                string id = ToString(dataTable2.Rows[0]["AN_ID"]);

                                sql = $"UPDATE tban SET " +
                                    $"AN_CODIGO='{codigo}', " +
                                    $"AN_TIPO_CAD='CL', " +
                                    $"AN_TIPO_PESSOA='{tipo}'," +
                                    $"AN_NOME='{nReduz}', " +
                                    $"AN_NOME_FANTASIA='{nome}', " +
                                    $"AN_RAZAO_SOCIAL='{nome}', " +
                                    $"AN_CNPJ_CPF='{cnpjCpf}', " +
                                    $"AN_IE_RG='{ieRg}', " +
                                    $"AN_COD_CEP='{cep}', " +
                                    $"AN_CEP_NUMERO='{cep}', " +
                                    $"AN_ENDERECO='{endereco}', " +
                                    $"AN_BAIRRO='{bairro}', " +
                                    $"AN_COD_CIDADE='{codMunicipio}', " +
                                    $"AN_COD_UF='{uf}', " +
                                    $"AN_COD_PAIS='{codPais}', " +
                                    $"AN_NUMERO='{numero}', " +
                                    $"AN_COMPLEMENTO='{complemento}', " +
                                    $"AN_EMAIL='{email}', " +
                                    $"AN_FONE1='{telefone}', " +
                                    $"AN_FONE2='{telefone2}', " +
                                    $"AN_FAX='{fax}', " +
                                    $"AN_CEL='{cel}', " +
                                    $"AN_CONTATO='{contato}', " +
                                    $"AN_IND_IE_DEST='{indIeDest}', " +
                                    $"AN_OBS='{obs}', " +
                                    $"AN_DT_CADASTRO='{dtInc}', " +
                                    $"AN_DT_INCLUSAO='{dtInc}' " +
                                    $"WHERE AN_FILIAL=13 AND AN_ID='{id}'";

                                object ret = dataAccessManager2.ExecuteNonQuery(sql, null);

                                if (ret != null)
                                {
                                    throw new ValidationException($"Falha ao executar {sql}");
                                }
                            }
                        }
                        else
                        {
                            string id = ToString(dataTable2.Rows[0]["AN_ID"]);

                            sql = $"UPDATE tban SET " +
                                $"AN_CODIGO='{codigo}', " +
                                $"AN_TIPO_CAD='CL', " +
                                $"AN_TIPO_PESSOA='{tipo}'," +
                                $"AN_NOME='{nReduz}', " +
                                $"AN_NOME_FANTASIA='{nome}', " +
                                $"AN_RAZAO_SOCIAL='{nome}', " +
                                $"AN_CNPJ_CPF='{cnpjCpf}', " +
                                $"AN_IE_RG='{ieRg}', " +
                                $"AN_COD_CEP='{cep}', " +
                                $"AN_CEP_NUMERO='{cep}', " +
                                $"AN_ENDERECO='{endereco}', " +
                                $"AN_BAIRRO='{bairro}', " +
                                $"AN_COD_CIDADE='{codMunicipio}', " +
                                $"AN_COD_UF='{uf}', " +
                                $"AN_COD_PAIS='{codPais}', " +
                                $"AN_NUMERO='{numero}', " +
                                $"AN_COMPLEMENTO='{complemento}', " +
                                $"AN_EMAIL='{email}', " +
                                $"AN_FONE1='{telefone}', " +
                                $"AN_FONE2='{telefone2}', " +
                                $"AN_FAX='{fax}', " +
                                $"AN_CEL='{cel}', " +
                                $"AN_CONTATO='{contato}', " +
                                $"AN_IND_IE_DEST='{indIeDest}', " +
                                $"AN_OBS='{obs}', " +
                                $"AN_DT_CADASTRO='{dtInc}', " +
                                $"AN_DT_INCLUSAO='{dtInc}' " +
                                $"WHERE AN_FILIAL=13 AND AN_ID='{id}'";

                            object ret = dataAccessManager2.ExecuteNonQuery(sql, null);

                            if (ret != null)
                            {
                                throw new ValidationException($"Falha ao executar {sql}");
                            }
                        }


                    }
                    catch (Exception e)
                    {
                        Log(e);
                    }

                    Log(codigo);
                }
            }
            catch (Exception e)
            {
                Log(e);
            }

            Log("TaskImportarClientesTsPro finalizado");

            Delay(60 * 60);
        }


        public void TaskImportarProdutosTsPro()
        {
            Log("TaskImportarProdutosTsPro iniciado...");

            try
            {
                DataAccessManager dataAccessManager1 = new DataAccessManager();
                dataAccessManager1.Provider = ConnectionProviders.MSACCESS;
                dataAccessManager1.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=E:\\Dev\\Injel\\Projetos\\Docs\\Importacao\\TSPRO\\TSPRO.mdb";

                DataAccessManager dataAccessManager2 = new DataAccessManager();
                dataAccessManager2.Provider = ConnectionProviders.MYSQL;
                dataAccessManager2.ConnectionString = "server=mysql.vsintegra.com.br;port=3306;database=vsisolucoes04;uid=vsisolucoes04;pwd=v123456;charset=utf8;ConvertZeroDateTime=true"; //ZeroDateTimeBehavior=convertToNull

                string sql = $"SELECT * FROM produto ORDER BY Codigo"; //  WHERE Codigo >= '002700'

                DataTable dataTable1 = dataAccessManager1.ExecuteDataTable(sql, null);

                foreach (DataRow dataRow in dataTable1.Rows)
                {
                    string codigo = ToString(dataRow["Codigo"]);
                    string vlCompra = ToString(ToDecimal(dataRow["VlCompra"])).Replace(",", ".");
                    string markup = ToString(ToDecimal(dataRow["Markup"])).Replace(",", ".");
                    string vlVenda = ToString(ToDecimal(dataRow["VlVenda"])).Replace(",", ".");

                    try
                    {
                        sql = $"SELECT * " +
                            $"FROM esao " +
                            $"WHERE ESAO_FILIAL=13 AND ESAO_COD_PRO='{codigo}'";

                        DataTable dataTable2 = dataAccessManager2.ExecuteDataTable(sql, null);

                        if (dataTable2.Rows.Count == 0)
                        {
                            //sql = $"SELECT * FROM tban WHERE AN_FILIAL=13 AND AN_CODIGO='{codigo}'";

                            //dataTable2 = dataAccessManager2.ExecuteDataTable(sql, null);

                            //if (dataTable2.Rows.Count == 0)
                            //{
                            //    //sql = $"INSERT INTO tban (" +
                            //    //$"AN_ID, " +
                            //    //$"AN_FILIAL, " +
                            //    //$"AN_CODIGO, " +
                            //    //$")  " +
                            //    //$"VALUES(" +
                            //    //$"UUID(), " +
                            //    //$"13, " +
                            //    //$"'{codigo}', " +
                            //    //$"'CL'," +
                            //    //$")";

                            //    //object ret = dataAccessManager2.ExecuteNonQuery(sql, null);

                            //    //if (ret != null)
                            //    //{
                            //    //    throw new ValidationException($"Falha ao executar {sql}");
                            //    //}
                            //}
                            //else
                            //{
                            //    string id = ToString(dataTable2.Rows[0]["AN_ID"]);

                            //    sql = $"UPDATE esao SET " +
                            //        $"AN_CODIGO='{codigo}', " +
                            //        $"WHERE AN_FILIAL=13 AND AN_ID='{id}'";

                            //    object ret = dataAccessManager2.ExecuteNonQuery(sql, null);

                            //    if (ret != null)
                            //    {
                            //        throw new ValidationException($"Falha ao executar {sql}");
                            //    }
                            //}

                            Log($"Não encontrou {codigo}");
                        }
                        else
                        {
                            string id = ToString(dataTable2.Rows[0]["ESAO_ID"]);

                            sql = $"UPDATE esao SET " +
                                $"ESAO_CUSTO_LIQ={vlCompra}, " +
                                $"ESAO_CUSTO_COMPRA={vlCompra}," +
                                $"ESAO_PORC_LUCRO={markup}," +
                                $"ESAO_CUSTO_VENDA={vlVenda} " +
                                $"WHERE ESAO_FILIAL=13 AND ESAO_ID='{id}'";

                            object ret = dataAccessManager2.ExecuteNonQuery(sql, null);

                            if (ret != null)
                            {
                                throw new ValidationException($"Falha ao executar {sql}");
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Log(e);
                    }

                    Log(codigo);
                }
            }
            catch (Exception e)
            {
                Log(e);
            }

            Log("TaskImportarProdutosTsPro finalizado");

            Delay(60 * 60);
        }
    }
}