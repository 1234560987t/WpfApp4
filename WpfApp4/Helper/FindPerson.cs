using WpfApp4.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp4.Helper
{
    public class FindPerson
    {
        private int _id;

        

        public FindPerson(int id)
        {
            _id = id;
        }

        

        public bool PersonPredicate(Person person)
        {
            return person.Id == _id;
        }
    }
}
