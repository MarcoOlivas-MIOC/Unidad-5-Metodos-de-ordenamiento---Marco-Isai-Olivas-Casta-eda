using System;

namespace Programa05_TiemposShellSort
{
    public class OrdenadorShell
    {
        public int Comparaciones { get; private set; }
        public int Movimientos { get; private set; }

        // Ordena tiempos en milisegundos usando ShellSort con reducción de gap a la mitad
        public void OrdenarTiempos(double[] tiempos)
        {
            Comparaciones = 0;
            Movimientos = 0;
            int n = tiempos.Length;

            // Secuencia de intervalos (gap) decreciente: n/2, n/4, ..., 1
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                // Ordenamiento por inserción con salto 'gap'
                for (int i = gap; i < n; i++)
                {
                    double temp = tiempos[i];
                    Movimientos++;
                    int j = i;

                    while (j >= gap)
                    {
                        Comparaciones++;
                        if (tiempos[j - gap] > temp)
                        {
                            tiempos[j] = tiempos[j - gap];
                            Movimientos++;
                            j -= gap;
                        }
                        else
                        {
                            break;
                        }
                    }

                    tiempos[j] = temp;
                    Movimientos++;
                }
            }
        }

        public void MostrarTiempos(double[] tiempos, string titulo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            for (int i = 0; i < tiempos.Length; i++)
            {
                Console.WriteLine($"Ejecución #{i + 1,2}: {tiempos[i],8:F3} ms");
            }
        }
    }
}
