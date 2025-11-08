using TG.MANAGER.Report;
using TG.MODEL.Report;
using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using TG.DAL;

namespace TG.MICROBIZ.WEB.ReportViewer
{
    public partial class ReportViewer : System.Web.UI.Page
    {
        List<ReportParameterModel> prmModelList;
        DBManager _dbmanager = new DBManager();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {                
                prmModelList = new List<ReportParameterModel>();
                foreach(var prm in Session["ParameterList"] as List<ReportChildModel>)
                {
                    ReportParameterModel model = new ReportParameterModel();
                    model.ParameterName = prm.ParmName;
                    model.ParameterValue = prm.ParmVal;
                    prmModelList.Add(model);
                }

                var reportName = Convert.ToString(Request.QueryString["ReportName"]);

                LocalReport rep = ReportViewerMain.LocalReport;

                rep.ReportPath = Server.MapPath(reportName).Replace("ReportViewer", "Reports");

                LoadReportDataSet_1(rep, prmModelList);
                Session.Remove("ParameterList");
                Session.Remove("pdf");
            }
        }


        private void LoadReportDataSet_1(LocalReport localReport, List<ReportParameterModel> reportParamList)
        {
            try
            {
                XmlNodeList xmlDataSet = GetCustomNodeList("DataSet", localReport);
                XmlNodeList ndSearchList = null;

                var rptCommandText = "";
                localReport.DataSources.Clear();
                foreach (XmlNode xmlTable in xmlDataSet)
                {
                    CommandType cmdType;
                    var dataSetName = xmlTable.Attributes["Name"].InnerText;
                    try
                    {
                        if (xmlTable["Query"]["CommandType"].InnerText == "StoredProcedure")
                            cmdType = CommandType.StoredProcedure;
                    }
                    catch
                    {
                        cmdType = CommandType.Text;
                    }
                    rptCommandText = xmlTable["Query"]["CommandText"].InnerText;
                    //For Parameters
                    try
                    {
                        ndSearchList = xmlTable["Query"]["QueryParameters"].ChildNodes;
                    }
                    catch { ndSearchList = null; }
                    if (ndSearchList != null)
                    {
                        foreach (XmlNode xmlParam in ndSearchList)
                        {
                            var parmNameWithAt = xmlParam.Attributes["Name"].InnerText.ToString();
                            var parmName = parmNameWithAt.Substring(1, parmNameWithAt.Length - 1);
                            var paramValue = "";

                            var nameOfProperty = parmName;
                            if (reportParamList != null)
                            {
                                foreach (var prm in reportParamList)
                                {
                                    if (prm.ParameterName.ToString() == nameOfProperty)
                                        paramValue = prm.ParameterValue.ToString();
                                }
                                var param = new ReportParameter(parmName, paramValue);
                                localReport.SetParameters(param);
                            }
                            
                        }
                    }
                    //For Fields
                    try
                    {
                        ndSearchList = xmlTable["Fields"].ChildNodes;
                    }
                    catch { ndSearchList = null; }

                    var ds = new ReportDataSource { Name = dataSetName };
                    var sqlParameter = loadSourceData(localReport);
                    ds.Value = _dbmanager.GetReportData(rptCommandText, sqlParameter);
                    //localReport.DataSources.Clear();
                    localReport.DataSources.Add(ds);
                    //localReport.Refresh();
                    if ((bool)Session["pdf"] == true)
                    {
                        Export();
                        localReport.Dispose();
                    }

                }
                localReport.Refresh();
                //if ((bool)Session["pdf"] == true)
                //{
                //    Export();
                //    localReport.Dispose();
                //}                
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }
        private void LoadReportDataSet(LocalReport localReport, ReportParameterModel reportParamModel)
        {
            try
            {
                XmlNodeList xmlDataSet = GetCustomNodeList("DataSet", localReport);
                XmlNodeList ndSearchList = null;

                var rptCommandText = "";

                foreach (XmlNode xmlTable in xmlDataSet)
                {
                    CommandType cmdType;
                    var dataSetName = xmlTable.Attributes["Name"].InnerText;
                    try
                    {
                        if (xmlTable["Query"]["CommandType"].InnerText == "StoredProcedure")
                            cmdType = CommandType.StoredProcedure;
                    }
                    catch
                    {
                        cmdType = CommandType.Text;
                    }
                    rptCommandText = xmlTable["Query"]["CommandText"].InnerText;
                    //For Parameters
                    try
                    {
                        ndSearchList = xmlTable["Query"]["QueryParameters"].ChildNodes;
                    }
                    catch { ndSearchList = null; }
                    if (ndSearchList != null)
                    {
                        foreach (XmlNode xmlParam in ndSearchList)
                        {
                            var parmNameWithAt = xmlParam.Attributes["Name"].InnerText.ToString();
                            var parmName = parmNameWithAt.Substring(1, parmNameWithAt.Length - 1);
                            var paramValue = "";

                            var nameOfProperty = parmName;
                            var propertyInfo = reportParamModel.GetType().GetProperty(nameOfProperty);
                            if (propertyInfo != null)
                                paramValue = propertyInfo.GetValue(reportParamModel, null).ToString();

                            var param = new ReportParameter(parmName, paramValue);
                            localReport.SetParameters(param);
                        }
                    }
                    //For Fields
                    try
                    {
                        ndSearchList = xmlTable["Fields"].ChildNodes;
                    }
                    catch { ndSearchList = null; }

                    var ds = new ReportDataSource { Name = dataSetName };
                    var sqlParameter = loadSourceData(localReport);
                    ds.Value = ReportViewManager.GetReportData(rptCommandText, sqlParameter);
                    localReport.DataSources.Clear();
                    localReport.DataSources.Add(ds);
                    localReport.Refresh();
                    //Export();
                    localReport.Dispose();
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        private XmlDocument xmlDocument = null;
        private XmlNodeList GetCustomNodeList(String rdlcTagName, LocalReport localReport)
        {


            try
            {
                if (xmlDocument == null)
                {
                    xmlDocument = new XmlDocument();
                    try
                    {
                        xmlDocument.Load(localReport.ReportPath);
                    }
                    catch { }
                }

                XmlNodeList nodList = xmlDocument.GetElementsByTagName(rdlcTagName);
                return nodList;
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

        private IDbDataParameter[] loadSourceData(LocalReport localReport)
        {
            IDbDataParameter[] sqlParam;
            sqlParam = new IDbDataParameter[localReport.GetParameters().Count];

            var reportParamList = localReport.GetParameters();

            var i = 0;
            foreach (var param in reportParamList)
            {
                sqlParam[i] = new SqlParameter();
                sqlParam[i].ParameterName = param.Name;
                if (param.Values.Count > 0)
                    sqlParam[i].Value = param.Values[0];
                else
                    sqlParam[i].Value = "";

                i++;
            }

            return sqlParam;
        }



        /*-----------------------------------------------------*/

        public string Path;
        public void Export()
        {
            Path = "";
            Warning[] warnings = null;
            string[] streamids = null;
            string mimeType = null;
            string encoding = null;
            string extension = null;
            //string path = Server.MapPath(@"Pdf\");
            //string[] files = System.IO.Directory.GetFiles(path, "*.pdf");
            //if (files.Count() > 0)
            //{
            //    foreach (string f in files)
            //    {
            //        System.IO.File.Delete(f);
            //    }
            //}

            //Guid id = Guid.NewGuid();
            //dynamic savePath2 = (path + "\\FriendList" + id.ToString() + ".pdf");

            byte[] bytes = ReportViewerMain.LocalReport.Render("PDF", null, out mimeType, out encoding, out extension, out streamids, out warnings);

            //FileStream file =
            //    default(FileStream);

            //file = new FileStream(savePath2, FileMode.Create);
            //file.Write(bytes, 0, bytes.Length);
            //file.Close();
            //file.Dispose();
            //Path = savePath2;
            ShowPdf(bytes);
        }

        public void ShowPdf(byte[] FileBuffer)
        {
            //string FilePath = Path;
            //WebClient User = new WebClient();
            //Byte[] FileBuffer = User.DownloadData(FilePath);
            if (FileBuffer != null)
            {
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-length", FileBuffer.Length.ToString());
                Response.BinaryWrite(FileBuffer);
            }
        }
    }
}