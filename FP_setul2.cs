using System;

namespace TemeAlgoritmiVectori
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== MENU PROBLEME VECTORI ===");
                Console.WriteLine("1.  Cate numere sunt pare");
                Console.WriteLine("2.  Statistica (negative, zero, pozitive)");
                Console.WriteLine("3.  Suma si produsul numerelor de la 1 la n");
                Console.WriteLine("4.  Pozitia unui numar in secventa");
                Console.WriteLine("5.  Elemente egale cu pozitia lor");
                Console.WriteLine("6.  Verificare secventa crescatoare");
                Console.WriteLine("7.  Maxim si Minim");
                Console.WriteLine("8.  Al n-lea numar Fibonacci");
                Console.WriteLine("9.  Verificare secventa monotona");
                Console.WriteLine("10. Numar maxim de elemente consecutive egale");
                Console.WriteLine("11. Suma inverselor");
                Console.WriteLine("12. Grupuri de numere (delimitate de 0)");
                Console.WriteLine("13. Secventa crescatoare rotita");
                Console.WriteLine("14. Secventa monotona rotita");
                Console.WriteLine("15. Secventa bitonica");
                Console.WriteLine("16. Secventa bitonica rotita");
                Console.WriteLine("17. Verificare paranteze (0 si 1)");
                Console.WriteLine("0.  Iesire");
                Console.Write("\nAlegeti numarul problemei: ");

                string optiune = Console.ReadLine();
                Console.WriteLine();

                switch (optiune)
                {
                    case "1": P1_NumerePare(); break;
                    case "2": P2_Statistici(); break;
                    case "3": P3_SumaProdus(); break;
                    case "4": P4_CautarePozitie(); break;
                    case "5": P5_ValoareEgalaPozitie(); break;
                    case "6": P6_VerificareCrescator(); break;
                    case "7": P7_MinMax(); break;
                    case "8": P8_Fibonacci(); break;
                    case "9": P9_Monotonie(); break;
                    case "10": P10_ConsecutiveEgale(); break;
                    case "11": P11_SumaInverse(); break;
                    case "12": P12_GrupuriNumere(); break;
                    case "13": P13_CrescatorRotit(); break;
                    case "14": P14_MonotonRotit(); break;
                    case "15": P15_Bitonic(); break;
                    case "16": P16_BitonicRotit(); break;
                    case "17": P17_Paranteze(); break;
                    case "0": return;
                    default: Console.WriteLine("Optiune invalida."); break;
                }

                Console.WriteLine("\nApasati orice tasta pentru a reveni la meniu...");
                Console.ReadKey();
            }
        }

        // --- Functii Ajutatoare pentru citire ---

        static int ReadInt(string label)
        {
            Console.Write(label);
            return int.Parse(Console.ReadLine());
        }

        static int[] ReadArray(string label, int n)
        {
            Console.WriteLine(label);
            int[] v = new int[n];
            for (int i = 0; i < n; i++)
            {
                // Putem citi fie linie cu linie, fie cu un mesaj
                // Aici presupunem un numar pe linie pentru simplitate
                v[i] = int.Parse(Console.ReadLine());
            }
            return v;
        }

        // --- Implementarea Problemelor ---

        // 1. Cate numere sunt pare
        static void P1_NumerePare()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray($"Introdu cele {n} numere:", n);

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (v[i] % 2 == 0) count++;
            }
            Console.WriteLine($"Sunt {count} numere pare.");
        }

        // 2. Cate sunt negative, zero, pozitive
        static void P2_Statistici()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu numerele:", n);

            int neg = 0, zero = 0, poz = 0;
            foreach (int x in v)
            {
                if (x < 0) neg++;
                else if (x == 0) zero++;
                else poz++;
            }
            Console.WriteLine($"Negative: {neg}, Zero: {zero}, Pozitive: {poz}");
        }

        // 3. Suma si produsul 1..n
        static void P3_SumaProdus()
        {
            int n = ReadInt("Introdu n: ");
            long suma = 0;
            long produs = 1;

            for (int i = 1; i <= n; i++)
            {
                suma += i;
                produs *= i;
            }
            Console.WriteLine($"Suma: {suma}");
            Console.WriteLine($"Produsul: {produs}");
        }

        // 4. Pozitia numarului a in secventa
        static void P4_CautarePozitie()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu secventa:", n);
            int a = ReadInt("Numarul cautat a: ");

            int pozitie = -1;
            for (int i = 0; i < n; i++)
            {
                if (v[i] == a)
                {
                    pozitie = i;
                    break;
                }
            }
            Console.WriteLine($"Pozitia este: {pozitie}");
        }

        // 5. Elemente egale cu pozitia lor
        static void P5_ValoareEgalaPozitie()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (v[i] == i) count++;
            }
            Console.WriteLine($"{count} elemente sunt egale cu pozitia lor.");
        }

        // 6. Verificare secventa crescatoare
        static void P6_VerificareCrescator()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            bool crescator = true;
            for (int i = 0; i < n - 1; i++)
            {
                if (v[i] > v[i + 1])
                {
                    crescator = false;
                    break;
                }
            }
            Console.WriteLine(crescator ? "Secventa este crescatoare." : "NU este crescatoare.");
        }

        // 7. Maxim si Minim
        static void P7_MinMax()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            if (n == 0) return;

            int min = v[0];
            int max = v[0];

            for (int i = 1; i < n; i++)
            {
                if (v[i] < min) min = v[i];
                if (v[i] > max) max = v[i];
            }
            Console.WriteLine($"Minim: {min}, Maxim: {max}");
        }

        // 8. Fibonacci
        static void P8_Fibonacci()
        {
            int n = ReadInt("Al catelea numar Fibonacci (n): ");
            if (n < 1) { Console.WriteLine("n >= 1"); return; }
            if (n == 1) { Console.WriteLine("0"); return; }
            if (n == 2) { Console.WriteLine("1"); return; }

            long f1 = 0, f2 = 1, fn = 0;
            for (int i = 3; i <= n; i++)
            {
                fn = f1 + f2;
                f1 = f2;
                f2 = fn;
            }
            Console.WriteLine($"Termenul {n} este {fn}");
        }

        // 9. Monotonie
        static void P9_Monotonie()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            bool crescator = true;
            bool descrescator = true;

            for (int i = 0; i < n - 1; i++)
            {
                if (v[i] > v[i + 1]) crescator = false;
                if (v[i] < v[i + 1]) descrescator = false;
            }

            if (crescator || descrescator) Console.WriteLine("Este monotona.");
            else Console.WriteLine("NU este monotona.");
        }

        // 10. Consecutive egale
        static void P10_ConsecutiveEgale()
        {
            int n = ReadInt("Introdu n: ");
            if (n == 0) return;
            int[] v = ReadArray("Introdu elementele:", n);

            int maxLen = 1;
            int currentLen = 1;

            for (int i = 1; i < n; i++)
            {
                if (v[i] == v[i - 1]) currentLen++;
                else currentLen = 1;

                if (currentLen > maxLen) maxLen = currentLen;
            }
            Console.WriteLine($"Maxim consecutive egale: {maxLen}");
        }

        // 11. Suma inverselor
        static void P11_SumaInverse()
        {
            int n = ReadInt("Introdu n: ");
            Console.WriteLine("Introdu numerele:");
            double suma = 0;
            for (int i = 0; i < n; i++)
            {
                double x = double.Parse(Console.ReadLine());
                if (x != 0) suma += 1.0 / x;
            }
            Console.WriteLine($"Suma inverselor: {suma}");
        }

        // 12. Grupuri delimitate de 0
        static void P12_GrupuriNumere()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            int grupuri = 0;
            for (int i = 0; i < n; i++)
            {
                if (v[i] != 0 && (i == 0 || v[i - 1] == 0))
                {
                    grupuri++;
                }
            }
            Console.WriteLine($"Numar grupuri: {grupuri}");
        }

        // 13. Crescator Rotit
        static void P13_CrescatorRotit()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            int ruperi = 0;
            for (int i = 0; i < n - 1; i++)
            {
                if (v[i] > v[i + 1]) ruperi++;
            }
            if (v[n - 1] > v[0]) ruperi++;

            Console.WriteLine(ruperi <= 1 ? "Este crescatoare rotita." : "NU este.");
        }

        // 14. Monoton Rotit
        static void P14_MonotonRotit()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            int ruperiCresc = 0;
            int ruperiDesc = 0;

            for (int i = 0; i < n; i++)
            {
                if (v[i] > v[(i + 1) % n]) ruperiCresc++;
                if (v[i] < v[(i + 1) % n]) ruperiDesc++;
            }

            if (ruperiCresc <= 1 || ruperiDesc <= 1)
                Console.WriteLine("Este monotona rotita.");
            else
                Console.WriteLine("NU este.");
        }

        // 15. Bitonic (Munte)
        static void P15_Bitonic()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            if (CheckBitonicSimple(v))
                Console.WriteLine("Este bitonica.");
            else
                Console.WriteLine("Nu este bitonica.");
        }

        // Functie ajutatoare doar pentru verificare
        static bool CheckBitonicSimple(int[] arr)
        {
            int n = arr.Length;
            if (n < 3) return false;
            int i = 0;
            // Urcam
            while (i < n - 1 && arr[i] <= arr[i + 1]) i++;
            if (i == 0 || i == n - 1) return false; // Nu a urcat deloc sau nu a coborat deloc
            // Coboram
            while (i < n - 1 && arr[i] >= arr[i + 1]) i++;

            return i == n - 1; // Am ajuns la final corect
        }

        // 16. Bitonic Rotit
        static void P16_BitonicRotit()
        {
            int n = ReadInt("Introdu n: ");
            int[] v = ReadArray("Introdu elementele:", n);

            bool found = false;
            // Incercam fiecare rotire posibila
            for (int k = 0; k < n; k++)
            {
                int[] temp = new int[n];
                for (int j = 0; j < n; j++)
                {
                    temp[j] = v[(j + k) % n];
                }

                if (CheckBitonicSimple(temp))
                {
                    found = true;
                    break;
                }
            }
            Console.WriteLine(found ? "Este bitonica rotita." : "NU este.");
        }

        // 17. Paranteze
        static void P17_Paranteze()
        {
            int n = ReadInt("Introdu n: ");
            Console.WriteLine("Introdu secventa (0 pentru '(', 1 pentru ')'):");

            int balance = 0;
            int maxDepth = 0;
            bool ok = true;

            for (int i = 0; i < n; i++)
            {
                int p = int.Parse(Console.ReadLine());
                if (p == 0)
                {
                    balance++;
                    if (balance > maxDepth) maxDepth = balance;
                }
                else
                {
                    balance--;
                }

                if (balance < 0) ok = false;
            }
            if (balance != 0) ok = false;

            if (ok) Console.WriteLine($"Corect. Adancime maxima: {maxDepth}");
            else Console.WriteLine("Incorect.");
        }
    }
}