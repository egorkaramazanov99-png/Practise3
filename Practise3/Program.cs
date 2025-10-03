
using FirstLessonClass;

Console.WriteLine("Hello, World!");
List<Person> workers = new List<Person>();
workers.Add(new PersonLabor("Иванов", "Иван", 40, 101, alive: true,0, 40, 50));

Console.WriteLine(workers);
for (int i = 0; i < workers.Count; i++)
{
    Console.WriteLine(workers[i]);
}