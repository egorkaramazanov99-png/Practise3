using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstLessonClass
{
    internal class PersonLabor : Person
    {
        private int labornessExp { get; set; }

        private int retireAge;
        protected int _retireAge
        {
            get { return retireAge; }
            set
            {

                //if (this.alive == true)
                {
                    retireAge = value < 65 ? 65 : value;
                }
                // else
                {
                    retireAge = value < 65 ? 65 : value;
                }


            }
        }

        public PersonLabor(string lastName, string firstName, byte age, int id, bool alive, byte sex, int laborness, int retireAge)
    : base(lastName, firstName, age, id, alive, sex)
        {
            this.labornessExp = laborness;
            this.retireAge = retireAge;
        }
    }
}
