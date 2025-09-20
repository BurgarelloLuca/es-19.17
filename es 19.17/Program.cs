using System.Runtime.InteropServices;

namespace es_19._17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> list1 = new();
            List<int> list2 = new();
            List<int> list3 = new();
            int n1;
            do
            {
                Console.WriteLine("inserisci i numeri della prima lista, premere 0 per terminare");

                while (!int.TryParse(Console.ReadLine(), out n1))
                {
                    Console.WriteLine("input non valido, riprova");
                }
                if (n1 != 0)
                {
                    list1.Add(n1);
                }
            } while (n1 != 0);
            int n2;
            int i = 0;
            do
            {
                Console.WriteLine("inserisci i numeri della seconda lista");

                while (!int.TryParse(Console.ReadLine(), out n1))
                {
                    Console.WriteLine("input non valido, riprova");
                }
                list2.Add(n1);
                i++;
            } while (i < list1.Count);
            list3 = UnisciListe(list1, list2);
            Console.WriteLine("la lista risultante e':");
            foreach (int n in list3)
            {
                Console.WriteLine(n);
            }
        }
        static List<int> UnisciListe(List<int> list1, List<int> list2)
        {
            List<int> list3 = new();
            for (int i = 0; i < list1.Count; i++)
            {
                list3.Add(list1[i] + list2[i]);
            }
            return list3;
        }
    }
}
