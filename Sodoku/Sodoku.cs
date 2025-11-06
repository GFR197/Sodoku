using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

// --- 1. Enumeración de Dificultad ---
public enum Dificultad
{
    MuyFacil,
    Facil,
    Medio,
    Dificil,
    MuyDificil
}

// --- 2. Clase del Generador de Sudoku ---
public class SudokuGenerator
{
    private int[,] grid;
    private static Random _random = new Random();

    public SudokuGenerator()
    {
        grid = new int[9, 9];
    }

    /// <summary>
    /// Genera un nuevo par de (solución, puzzle)
    /// </summary>
    public (int[,] Solucion, int[,] Puzzle) Generar(Dificultad dificultad)
    {
        grid = new int[9, 9]; // Reiniciar el tablero
        LlenarGrid(); // 1. Crear un tablero resuelto

        // Clonar la solución antes de empezar a "cavar"
        int[,] solucion = (int[,])grid.Clone();

        // 2. Cavar agujeros según la dificultad
        int[,] puzzle = CavarPuzzle(solucion, dificultad);

        return (solucion, puzzle);
    }

    // ---------- 1. Lógica de Creación (Backtracking) ----------

    /// <summary>
    /// Rellena el grid usando backtracking
    /// </summary>
    private bool LlenarGrid()
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (grid[r, c] == 0) // Si la celda está vacía
                {
                    // Obtener números del 1 al 9 en orden aleatorio
                    foreach (int num in Enumerable.Range(1, 9).OrderBy(x => _random.Next()))
                    {
                        if (EsSeguro(r, c, num))
                        {
                            grid[r, c] = num;

                            // Recursión
                            if (LlenarGrid())
                            {
                                return true; // ¡Solución encontrada!
                            }

                            // Backtrack
                            grid[r, c] = 0;
                        }
                    }
                    return false; // No se encontró ningún número válido
                }
            }
        }
        return true; // Todo el tablero está lleno
    }

    /// <summary>
    /// Comprueba si es seguro poner un número en (fila, col)
    /// </summary>
    private bool EsSeguro(int fila, int col, int num)
    {
        // Comprobar fila
        for (int c = 0; c < 9; c++)
            if (grid[fila, c] == num) return false;

        // Comprobar columna
        for (int r = 0; r < 9; r++)
            if (grid[r, col] == num) return false;

        // Comprobar caja 3x3
        int inicioFila = fila - fila % 3;
        int inicioCol = col - col % 3;
        for (int r = 0; r < 3; r++)
            for (int c = 0; c < 3; c++)
                if (grid[r + inicioFila, c + inicioCol] == num) return false;

        return true;
    }

    // ---------- 2. Lógica de "Cavado" (Crear Puzzle) ----------

    /// <summary>
    /// Quita celdas del tablero solución para crear el puzzle.
    /// </summary>
    private int[,] CavarPuzzle(int[,] solucion, Dificultad dificultad)
    {
        int[,] puzzle = (int[,])solucion.Clone();
        int pistasAGuardar = ObtenerPistas(dificultad);
        int celdasARemover = 81 - pistasAGuardar;

        // Crear una lista de todas las posiciones (0,0) a (8,8)
        List<(int r, int c)> posiciones = new List<(int r, int c)>();
        for (int r = 0; r < 9; r++)
            for (int c = 0; c < 9; c++)
                posiciones.Add((r, c));

        // Mezclarlas aleatoriamente
        posiciones = posiciones.OrderBy(x => _random.Next()).ToList();

        // Remover el número de celdas requerido
        for (int i = 0; i < celdasARemover; i++)
        {
            var pos = posiciones[i];
            puzzle[pos.r, pos.c] = 0; // 0 representa una celda vacía
        }

        return puzzle;
    }

    /// <summary>
    /// Devuelve el número de pistas a dejar según la dificultad
    /// </summary>
    private int ObtenerPistas(Dificultad dificultad)
    {
        switch (dificultad)
        {
            case Dificultad.MuyFacil:
                return _random.Next(36, 45); // 36-44
            case Dificultad.Facil:
                return _random.Next(32, 36); // 32-35
            case Dificultad.Medio:
                return _random.Next(28, 32); // 28-31
            case Dificultad.Dificil:
                return _random.Next(24, 28); // 24-27
            case Dificultad.MuyDificil:
                return _random.Next(17, 24); // 17-23
            default:
                return _random.Next(28, 32);
        }
    }
}

// --- 3. Clase de Lógica del Juego ---
public class SudokuGame
{
    private int[,] _solucion;
    private int[,] _tableroActual;
    private bool[,] _esPistaOriginal; // Para no dejar borrar las pistas

    public int Vidas { get; private set; }
    public bool JuegoTerminado { get; private set; }
    public bool JuegoGanado { get; private set; }

    // Propiedades públicas para que la UI las lea
    public int[,] TableroActual => _tableroActual;
    public bool[,] EsPistaOriginal => _esPistaOriginal;

    public SudokuGame(Dificultad dificultad)
    {
        Vidas = 5; // 5 Vidas
        JuegoTerminado = false;
        JuegoGanado = false;

        SudokuGenerator generator = new SudokuGenerator();
        (_solucion, _tableroActual) = generator.Generar(dificultad);

        // Marcar las pistas originales para que no se puedan editar
        _esPistaOriginal = new bool[9, 9];
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                if (_tableroActual[r, c] != 0)
                {
                    _esPistaOriginal[r, c] = true;
                }
            }
        }
    }

    /// <summary>
    /// Intenta poner un número en el tablero.
    /// </summary>
    /// <returns>True si el movimiento fue válido, False si fue incorrecto.</returns>
    public bool HacerMovimiento(int fila, int col, int valor)
    {
        if (JuegoTerminado || _esPistaOriginal[fila, col])
        {
            return false; // No se puede mover o ya está terminado
        }

        // Comprobar si el valor es correcto
        if (_solucion[fila, col] == valor)
        {
            _tableroActual[fila, col] = valor;
            
            // Comprobar si ha ganado
            if (EstaResuelto())
            {
                JuegoGanado = true;
                JuegoTerminado = true;
            }
            return true;
        }
        else
        {
            // Movimiento incorrecto
            Vidas--;
            if (Vidas <= 0)
            {
                JuegoTerminado = true;
                JuegoGanado = false;
            }
            return false;
        }
    }

    /// <summary>
    /// Comprueba si el tablero está lleno y es correcto
    /// </summary>
    private bool EstaResuelto()
    {
        for (int r = 0; r < 9; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                // Si una celda está vacía o es incorrecta
                if (_tableroActual[r, c] == 0 || _tableroActual[r, c] != _solucion[r, c])
                {
                    return false;
                }
            }
        }
        return true;
    }
}

// --- 4. Clase Principal del Programa (UI de Consola) ---
class Program
{
    static SudokuGame juego;

    static void Main(string[] args)
    {
        // Para los símbolos como ╔ ═ ╗ y ❤️
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Dificultad dificultad = MostrarMenu();
            juego = new SudokuGame(dificultad);
            Jugar();

            Console.WriteLine("¿Jugar de nuevo? (s/n)");
            if (Console.ReadLine().ToLower() != "s")
            {
                break;
            }
        }
    }

    static Dificultad MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("=== BIENVENIDO AL SUDOKU ===");
        Console.WriteLine("Elige un nivel de dificultad:");
        Console.WriteLine("1. Muy Fácil (36-44 pistas)");
        Console.WriteLine("2. Fácil (32-35 pistas)");
        Console.WriteLine("3. Medio (28-31 pistas)");
        Console.WriteLine("4. Difícil (24-27 pistas)");
        Console.WriteLine("5. Muy Difícil (17-23 pistas)");

        while (true)
        {
            Console.Write("Opción (1-5): ");
            switch (Console.ReadKey().KeyChar)
            {
                case '1': return Dificultad.MuyFacil;
                case '2': return Dificultad.Facil;
                case '3': return Dificultad.Medio;
                case '4': return Dificultad.Dificil;
                case '5': return Dificultad.MuyDificil;
                default:
                    Console.WriteLine("\nOpción no válida. Intenta de nuevo.");
                    break;
            }
        }
    }

    static void Jugar()
    {
        while (!juego.JuegoTerminado)
        {
            Console.Clear();
            ImprimirTablero();
            Console.WriteLine($"Vidas restantes: {juego.Vidas} ❤️");
            Console.WriteLine("Introduce tu movimiento (ej: 3,4,8 para fila 3, col 4, valor 8)");
            Console.WriteLine("Usa 1-9 para filas/cols. Escribe 'salir' para terminar.");
            string input = Console.ReadLine();

            if (input.ToLower() == "salir") break;

            // Validar entrada
            string[] partes = input.Split(',');
            if (partes.Length != 3 ||
                !int.TryParse(partes[0], out int fila) ||
                !int.TryParse(partes[1], out int col) ||
                !int.TryParse(partes[2], out int valor) ||
                fila < 1 || fila > 9 || col < 1 || col > 9 || valor < 1 || valor > 9)
            {
                Console.WriteLine("Entrada inválida. (Formato: fila,col,valor). Presiona Enter.");
                Console.ReadLine();
                continue;
            }

            // Convertir a índice 0-8
            fila--;
            col--;

            if (juego.EsPistaOriginal[fila, col])
            {
                Console.WriteLine("¡No puedes cambiar una pista original! Presiona Enter.");
                Console.ReadLine();
                continue;
            }

            // Realizar el movimiento
            if (!juego.HacerMovimiento(fila, col, valor))
            {
                Console.WriteLine("¡Incorrecto! Pierdes una vida. Presiona Enter.");
                Console.ReadLine();
            }
        }

        // Fin del juego
        Console.Clear();
        ImprimirTablero();
        if (juego.JuegoGanado)
        {
            Console.WriteLine("🎉 ¡FELICIDADES! ¡Has resuelto el Sudoku! 🎉");
        }
        else
        {
            Console.WriteLine("💔 ¡GAME OVER! Te has quedado sin vidas. 💔");
        }
    }

    static void ImprimirTablero()
    {
        Console.WriteLine("   1 2 3   4 5 6   7 8 9");
        Console.WriteLine(" ╔═════╦═════╦═════╗");
        for (int r = 0; r < 9; r++)
        {
            if (r == 3 || r == 6)
            {
                Console.WriteLine(" ╠═════╬═════╬═════╣");
            }
            Console.Write($"{r + 1}║ ");
            for (int c = 0; c < 9; c++)
            {
                int val = juego.TableroActual[r, c];
                
                // Poner color a las pistas originales
                if (juego.EsPistaOriginal[r, c])
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.White;
                }

                Console.Write(val == 0 ? "." : val.ToString());
                Console.ResetColor();
                Console.Write(" ");

                if (c == 2 || c == 5) Console.Write("║ ");
            }
            Console.WriteLine("║");
        }
        Console.WriteLine(" ╚═════╦═════╦═════╝");
    }
}