using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proj2.Classes
{
    internal class DB
    {
        public static CompanyDBEntities db { get; set; } = new CompanyDBEntities();

        public DB() { }


    }
}
