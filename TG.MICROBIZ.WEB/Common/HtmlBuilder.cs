using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TG.MODEL.Administration.Accounts;

namespace TG.MICROBIZ.WEB.Common
{
    public class HtmlBuilder
    {
        public string Rootaccounthtml(List<ChartOfAccountsModel> _rootchartofaccountslist)
        {
            try
            {
                string _roothtml = "";
                //List<ChartOfAccountsModel> _rootchartofaccountslist = _ichartofaccountsmanager.Getrootaccountlist();

                _roothtml += "<ul style='list-style-type: none;padding-bottom:5px'>";
                foreach (ChartOfAccountsModel lavel1 in _rootchartofaccountslist)
                {
                    _roothtml += "<li style='margin-bottom: 5px'>"
                        +
                        "<a href='#" + lavel1.AccountCode + "' class='btn btn-sq btn-primary root' style='text-align: center;color:white'>"
                            + "<span>" + lavel1.AccountName + "</span>" +
                        "</a>" +
                        "</li>";
                }
                _roothtml += "</ul>";

                return _roothtml;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public string ChartOfAccountsListhtml(List<ChartOfAccountsModel> _chartofaccountslist)
        {
            try
            {
                string _html = "";                
                _html += "<ul>";
                foreach (ChartOfAccountsModel lavel1 in _chartofaccountslist)
                {
                    if (lavel1.Lavel == 1)
                    {
                        _html += "<li>" + "<a class='child' href=#" + lavel1.AccountCode + ">" + lavel1.AccountCode + "-" + lavel1.AccountName + "</a>";
                        {
                            _html += "<ul>";
                            foreach (ChartOfAccountsModel lavel2 in _chartofaccountslist.Where(e => e.Lavel == 2 && e.ParentCode == lavel1.AccountCode))
                            {
                                if (lavel2.TitelAcc == true && lavel2.Lavel == 2)
                                {
                                    _html += "<li>" + "<a class='child' href=#" + lavel2.AccountCode + ">" + lavel2.AccountCode + "-" + lavel2.AccountName + "</a>";
                                    _html += "<ul>";
                                    foreach (ChartOfAccountsModel lavel3 in _chartofaccountslist.Where(e => e.Lavel == 3 && e.ParentCode == lavel2.AccountCode))
                                    {

                                        if (lavel3.TitelAcc == true && lavel3.Lavel == 3)
                                        {
                                            _html += "<li>" + "<a  class='child' href=#" + lavel3.AccountCode + ">" + lavel3.AccountCode + "-" + lavel3.AccountName + "<a/>";
                                            _html += "<ul>";
                                            foreach (ChartOfAccountsModel lavel4 in _chartofaccountslist.Where(e => e.Lavel == 4 && e.ParentCode == lavel3.AccountCode))
                                            {
                                                if (lavel4.TitelAcc == true && lavel4.Lavel == 4)
                                                {
                                                    _html += "<li>" + "<a class='child' href=#" + lavel4.AccountCode + ">" + lavel4.AccountCode + "-" + lavel4.AccountName + "</a>";
                                                    _html += "<ul>";

                                                    foreach (ChartOfAccountsModel lavel5 in _chartofaccountslist.Where(e => e.Lavel == 5 && e.ParentCode == lavel4.AccountCode))
                                                    {
                                                        _html += "<li>" + "<a  class='child' href=#" + lavel5.AccountCode + ">" + lavel5.AccountCode + "-" + lavel5.AccountName + "</a>";
                                                        _html += "</li>";
                                                    }

                                                    _html += "</ul>";
                                                    _html += "</li>";
                                                }
                                                else
                                                {
                                                    _html += "<li>" + "<a  class='child' href=#" + lavel4.AccountCode + ">" + lavel4.AccountCode + "-" + lavel4.AccountName + "</a>";
                                                    _html += "</li>";
                                                }
                                            }
                                            _html += "</ul>";
                                            _html += "</li>";
                                        }
                                        else
                                        {
                                            _html += "<li>" + "<a  class='child' href=#" + lavel3.AccountCode + ">" + lavel3.AccountCode + "-" + lavel3.AccountName + "</a>";
                                            _html += "</li>";
                                        }
                                    }
                                    _html += "</ul>";
                                    _html += "</li>";
                                }
                                else
                                {
                                    _html += "<li>" + "<a  class='child' href=#" + lavel2.AccountCode + ">" + lavel2.AccountCode + "-" + lavel2.AccountName + "</a>";
                                    _html += "</li>";
                                }
                            }
                            _html += "</ul>";
                        }
                        _html += "</li>";
                    }
                    //else
                    //{
                    //    _html += "<li>" + lavel1.AccountCode + "-" + lavel1.AccountName;
                    //    _html += "</li>";
                    //}
                }
                _html += "</ul>";
                return _html;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}