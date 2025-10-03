using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static FirstLessonClass.ICreature;

namespace FirstLessonClass
{
    internal class Person : ICreature
    {
        public event StatusHandler StatusE;    // событие движения
        

        private string last { get; set; }
        private string first { get; set; }
        private byte age { get; set; }
        private int id { get; set; }

        private bool alive { get; set; }

        private byte sex { get; set; }

        public Person(string lastName, string firstName, byte age, int id, bool alive, byte sex)
        {
            last = lastName;
            first = firstName;
            this.age = age;       
            this.id = id;
            this.alive = alive; 
            this.sex = sex;
        }
        public void bullshit()
        {
            StatusE?.Invoke("Произошло действие");
        }
     

    }
    
}
