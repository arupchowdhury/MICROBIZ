using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TG.MODEL.Accounts.Financial;

namespace TG.MANAGER.Accounts.Financial
{
    public interface IJournalEntryManager
    {
        void SaveJournalEntry(List<JournalMasterModel> journalMaster, List<JournalDetailsModel> journalDetails);
        void CancelJournalEntry(List<JournalMasterModel> journalMaster, List<JournalDetailsModel> journalDetails);
        List<JournalMasterModel> FindJournalMasterList();
        JournalMasterModel FindJournalMaster(Int64 transId);
        List<JournalDetailsModel> FindJournalDetails(String transId);
        object FindJournalMasterList_1(String transId, String postingDate, String periodCode, String ref1, String ref2, String ref3);
    }
}
