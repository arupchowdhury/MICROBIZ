using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.DAL;
using TG.MODEL.Administration.Generalsettings;

namespace TG.MANAGER.Administration.Generalsettings
{
    public class DocseriesMANAGER : IDocseriesMANAGER
    {
        #region Object declaration
        private readonly IDBManager _idbmanager;
        private readonly DocmasterMODEL _docmastermodel;
        private readonly DocdetailsMODEL _docdetailsmodel;
        private readonly PeriodMODEL _periodmodel;
        #endregion

        #region Constructors
        public DocseriesMANAGER()
            : this(new DBManager())
        {

        }

        public DocseriesMANAGER(IDBManager idbmanager)
        {
            this._idbmanager = idbmanager;
            _docmastermodel = new DocmasterMODEL();
            _docdetailsmodel = new DocdetailsMODEL();
            _periodmodel = new PeriodMODEL();
        }
        #endregion
        public void Savedocnumber(List<DocdetailsMODEL> docdetailslist)
        {
            try
            {
                foreach (DocdetailsMODEL docdetailsmodel in docdetailslist)
                {
                    if (docdetailsmodel.Sid == null)
                    {
                        docdetailsmodel.Sid = _idbmanager.PrimaryKey("Docseries");
                    }
                }
                _idbmanager.Savecollection(docdetailslist);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<DocmasterMODEL> Getdocmasterlist()
        {
            try
            {
                return _idbmanager.Getdefaultcollection(_docmastermodel, string.Format("[Administration].[spGetdocmasterlist]"));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<DocdetailsMODEL> Getdocdetailsbydocmaster(Int64 docmasterid)
        {
            try
            {
                return _idbmanager.Getdefaultcollection(_docdetailsmodel, string.Format("[Administration].[spGetdocdetailsbydocnum] {0}", docmasterid));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public PeriodMODEL Getperiodbyperiodindecatorid(long indecatorid)
        {
            try
            {
                return _idbmanager.Singlecollection(_periodmodel, string.Format("[Administration].[spGetpostingperidbyindecatorcode] {0}", indecatorid));
            }
            catch (Exception)
            {

                throw;
            }
        }

        public object VCboperiodindecator()
        {
            try
            {
                return _idbmanager.PopulatecomboBox("SELECT * FROM Administration.PERIODINDECTOR WHERE Active=1", "Periodindecatorid", "Periodindecatorcode", "--Select period indecator--");
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
