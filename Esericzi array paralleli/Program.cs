namespace Esericzi_array_paralleli
{
    internal class Program
    {
        //funzione Inventario magazzino
        static void Stampa_Inventario(string[] prodotti, int[] quantita)
        {           
            for (int i=0;  i < prodotti.Length; i++)
            {
                Console.WriteLine("[" + prodotti[i] + "]" + "[" +  quantita[i] + "]");
            }           
        }

        //funzione biblioteca digitale
        static string Cerca_Libro(string[] titoli, string[] autori)
        {
            for (int i = 0; i < titoli.Length; i++) {
                if (titoli[i] == autori[i])
                {
                    Console.WriteLine("[" + titoli[i] + "]" + "[" + autori[i] + "]");
                }
                else
                {
                    Console.WriteLine("libro non trovato");
                }
            }
        }
        static void Main(string[] args)
        {
            //magazzino
            string[] prodotti = { "mela", "banana", "arancia" };
            int[] quantita = { 1, 2, 3 };
            Stampa_Inventario(prodotti, quantita);

            //liberia
            string[] titoli = { "Il nome della rosa", "1984", "Harry Potter" };
            string[] autori = { "Umberto Eco", "George Orwell", "J.K. Rowling" };
            
        }
    }
}
