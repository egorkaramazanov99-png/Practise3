using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstLessonClass
{
    internal interface ICreature
    {
        static bool alive;
        delegate void StatusHandler(string message);  // определение делегата для события
        event StatusHandler StatusE;    // событие движения
        void Status()
        {
            Console.WriteLine("Status");
        }
    }
}
