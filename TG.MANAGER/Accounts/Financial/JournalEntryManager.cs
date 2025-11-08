using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MANAGER.Common;
using TG.MODEL.Accounts.Financial;

namespace TG.MANAGER.Accounts.Financial
{
    public class JournalEntryManager : IJournalEntryManager
    {
        #region Object declaration
        private readonly IDBManager idBManager;
        private readonly IHtmlFinderTable ihtmlFinderTable;
        private readonly JournalMasterModel journalMasterModel;
        private readonly JournalDetailsModel journalDetailsModel;
        #endregion
        #region Constructors
        public JournalEntryManager():this(new DBManager(),new HtmlFinderTable())
        {
        }
        public JournalEntryManager(IDBManager dBManager,IHtmlFinderTable htmlFinderTable)
        {
            this.idBManager = dBManager;
            this.journalMasterModel = new JournalMasterModel();
            this.journalDetailsModel = new JournalDetailsModel();
            this.ihtmlFinderTable = htmlFinderTable;
        }
        #endregion

        #region Get Methods
        public List<JournalDetailsModel> FindJournalDetails(String transId)
        {
            try
            {
                return idBManager.Getdefaultcollection(journalDetailsModel, String.Format("[Financial].[spGetJournalDetailsByTransId] {0}", Convert.ToInt64(transId)));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public JournalMasterModel FindJournalMaster(long transId)
        {
            throw new NotImplementedException();
        }

        public List<JournalMasterModel> FindJournalMasterList()
        {
            throw new NotImplementedException();
        }
        #endregion
        #region Post Methods
        public void SaveJournalEntry(List<JournalMasterModel> journalMaster, List<JournalDetailsModel> journalDetails)
        {
            try
            {
                foreach(JournalMasterModel jm in journalMaster)
                {
                    if (jm.TransactionId == null)
                    {
                        jm.TransactionId = idBManager.PrimaryKey("JournalMaster");
                        jm.DocOriginId = jm.TransactionId;
                    }
                    foreach(JournalDetailsModel jd in journalDetails)
                    {
                        if (jd.DocRowId == null)
                        {
                            jd.DocRowId = idBManager.PrimaryKey("JournalDetails");
                            jd.TransId = jm.TransactionId;
                        }
                        
                    }
                }
                idBManager.SavecollectionV_2(journalMaster, journalDetails);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        public void CancelJournalEntry(List<JournalMasterModel> journalMaster, List<JournalDetailsModel> journalDetails)
        {
            try
            {
                foreach (JournalMasterModel jm in journalMaster)
                {
                    jm.CanceledDocId = jm.TransactionId;
                    jm.TransactionId = idBManager.PrimaryKey("JournalMaster");
                    jm.DocOriginId = jm.TransactionId;
                    
                    foreach (JournalDetailsModel jd in journalDetails)
                    {
                        jd.TransId = jm.TransactionId;                       
                        jd.DocRowId = idBManager.PrimaryKey("JournalDetails");

                    }
                }
                idBManager.SavecollectionV_2(journalMaster, journalDetails);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public object FindJournalMasterList_1(String transId, string postingDate, string periodCode, string ref1, string ref2, string ref3)
        {
            try
            {
                //Dictionary<String, Object> queryParm = new Dictionary<string, object> { { "transId", transId},{ "postingDate", postingDate}, { "periodCode", periodCode }, { "ref1", ref1 }, { "ref2", ref2 }, { "ref3", ref3 } };
                String queryString = "";
                if (transId != "")
                    queryString += " TransactionId=" + transId + " AND";
                if (postingDate != "")
                    queryString += " PostingDate=''" + Convert.ToDateTime(postingDate).ToString(Static._Datetimeformatebd)+"'' AND";
                if (periodCode != "")
                    queryString += " PeriodCodeid=''" + periodCode + "'' AND";
                if(ref1!= "")
                    queryString += " Ref1=''" + ref1 + "'' AND";
                if (ref2 != "")
                    queryString += " Ref2=''" + ref2 + "'' AND";
                if (ref3 != "")
                    queryString += " Ref3=''" + ref3 + "'' AND";

                if(queryString!="")
                    queryString = queryString.Remove(queryString.Length - 3);
                //List<JournalMasterModel> journalMasterlist = idBManager.Getdefaultcollection(journalMasterModel, "MapParameter_1", String.Format("[Financial].[spFindJournalMasterListByParm] '{0}'", queryString));

                return ihtmlFinderTable.HtmlTable(String.Format("[Financial].[spFindJournalMasterListByParm] '{0}'", queryString));
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        
        #endregion
    }
}
