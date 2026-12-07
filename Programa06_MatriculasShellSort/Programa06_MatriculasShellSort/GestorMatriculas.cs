using System;

namespace Programa06_MatriculasShellSort
{
    public class GestorMatriculas
    {
        public int PasadasGap { get; private set; }
        public int Comparaciones { get; private set; }

        // Ordena matrículas enteras ascendentemente usando ShellSort
        public void OrdenarMatriculas(int[] matriculas)
        {
            PasadasGap = 0;
            Comparaciones = 0;
            int n = matriculas.Length;

            int gap = n / 2;
            while (gap > 0)
            {
                PasadasGap++;
                for (int i = gap; i < n; i++)
                {
                    int actual = matriculas[i];
                    int j = i;

                    while (j >= gap)
                    {
                        Comparaciones++;
                        if (matriculas[j - gap] > actual)
                        {
                            matriculas[j] = matriculas[j - gap];
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }
                    matriculas[j] = actual;
                }
                gap /= 2;
            }
        }

        public void MostrarMatriculas(int[] matriculas, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < matriculas.Length; i++)
            {
                Console.WriteLine($"[{i + 1,2}] Matrícula: {matriculas[i]}");
            }
        }
    }
}
