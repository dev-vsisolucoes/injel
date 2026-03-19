using com.sotisolutions.khronus.dal;
using Khronus.Framework.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Xml;

namespace Vsi.Sync.Custom
{
    public class Utilities
    {
        public static int GetNumerator(int store, String module)
        {
            int ret = 0;

            String sql = "SELECT AA_VALOR FROM tbaa WHERE AA_FILIAL=" + store + " AND AA_CODIGO = '" + module + "'";

            DataTable dataTable = DataAccessLayerManager.getInstance().GetListBySelect(sql);
            if (dataTable.Rows.Count > 0)
            {
                ret = int.Parse(dataTable.Rows[0][0].ToString()) + 1;

                DataAccessLayerManager.getInstance().ExecuteNonQuery("UPDATE tbaa SET AA_VALOR=" + ret + " WHERE AA_FILIAL=" + store + " AND AA_CODIGO = '" + module + "'", null);
            }
            else
            {
                ret++;

                DataAccessLayerManager.getInstance().ExecuteNonQuery("INSERT INTO tbaa(AA_FILIAL, AA_CODIGO, AA_VALOR) VALUES(" + store + ", '" + module + "', " + ret + ")", null);
            }

            return ret;
        }

        public static String GetNodeValue(XmlNode node, String path, XmlNamespaceManager nsmgr)
        {
            String ret = String.Empty;

            if (node != null)
            {
                node = node.SelectSingleNode(path, nsmgr);

                if (node != null)
                {
                    ret = node.InnerText;
                }

            }

            return ret;
        }

        public static JObject SendCommand(string url, string method, JObject entity, String apiKey)
        {
            //String apiKey = "72bd7a57-2d13-4cf9-b726-c9af51b79b87";
            Thread.Sleep(1000);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Headers.Add("apikey", apiKey);
            request.Method = method;

            if (entity != null)
            {
                Byte[] bytes = Encoding.UTF8.GetBytes(entity.ToString());

                using (var requestStream = request.GetRequestStream())
                {
                    requestStream.Write(bytes, 0, bytes.Length);
                }
            }

            HttpWebResponse response = (HttpWebResponse)request.GetResponse();

            if (response.StatusCode != HttpStatusCode.OK)
            {
                throw new Exception(response.StatusDescription);
            }

            return JObject.Parse(new StreamReader(response.GetResponseStream()).ReadToEnd());
        }
        public static DateTime parseDate(Object datetime)
        {
            DateTime ret = new DateTime();
            try
            {
                //dtProva = (DateTime)DateUtilities.parse(DateUtilities.parse(row[9]) != null ? ((DateTime)DateUtilities.parse(row[9])).ToString("MM/dd/yyyy") : null);
                ret = (DateTime)DateUtilities.parse(datetime, "yyyy-MM-dd HH:mm:ss");
            }
            catch (Exception ex)
            {
                try
                {
                    ret = (DateTime)DateUtilities.parse(datetime, "yyyy-MM-dd");
                }
                catch (Exception ex1)
                {
                    try
                    {
                        ret = (DateTime)DateUtilities.parse(datetime, "MM/dd/yyyy HH:mm:ss");
                    }
                    catch (Exception ex2)
                    {
                        try
                        {
                            ret = (DateTime)DateUtilities.parse(datetime, "MM/dd/yyyy");
                        }
                        catch (Exception ex3)
                        {
                            try
                            {
                                ret = (DateTime)DateUtilities.parse(datetime, "dd/MM/yyyy HH:mm:ss");
                            }
                            catch (Exception ex4)
                            {
                                try
                                {
                                    ret = (DateTime)DateUtilities.parse(datetime, "dd/MM/yyyy");
                                }
                                catch (Exception ex5)
                                {

                                }
                            }
                        }
                    }
                }
            }

            return ret;
        }

        public static void LogApp(Exception exception)
        {
            LogApp(exception.Message + " - " + exception.StackTrace);
        }
        public static void LogApp(Object message)
        {
            LogApp(StringUtilities.toString(message));
        }
        public static void LogApp(String message)
        {
            try
            {
                //String logFilename = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\VSI Soluções\\" + Environment.CurrentDirectory + ".log";
                String logFilename = Worker.GetInstance().LogFileName;

                if (!File.Exists(logFilename))
                {
                    FileInfo fileInfo = new FileInfo(logFilename);

                    Directory.CreateDirectory(fileInfo.DirectoryName);

                    File.CreateText(logFilename).Close();
                }

                long length = new FileInfo(logFilename).Length;
                if (length > (1024 * 1024) / 4)
                {
                    using (StreamWriter log = File.CreateText(logFilename))
                    {
                        log.Close();
                    }
                }

                using (StreamWriter log = File.AppendText(logFilename))
                {
                    log.WriteLine(DateTime.Now + " - " + message + "\n");
                    log.Close();
                }
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}

