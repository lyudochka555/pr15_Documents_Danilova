using Documents_Данилова.Classes;
using Documents_Данилова.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Documents_Данилова.Interfaces
{
    public interface IDocument
    {
        void Save(bool Update = false);
        List<DocumentContext> AllDocuments();
        void Delete();
    }
}
