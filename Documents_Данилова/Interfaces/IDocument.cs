using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Documents_Данилова.Model;

namespace Documents_Данилова.Interfaces
{
    public interface IDocument
    {
        void Save(bool Update = false);
        List<Document> AllDocuments();
        void Delete();
    }
}
