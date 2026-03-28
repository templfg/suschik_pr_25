using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace suschik_pr_25.Classes
{
    internal class StringPair
    {
        public StringPair( string adress, string name )
        {
            EmailAdress = String.IsNullOrEmpty(adress) ?
                throw new Exception("Нельзя вставлять пробелы и пустые значения!") :
                adress;
            Name = String.IsNullOrEmpty(name) ?
                throw new Exception("Нельзя вставлять пробелы и пустые значения!") :
                name;
        }

        public string EmailAdress {  get; set; }
        public string Name { get; set; }
    }
}
