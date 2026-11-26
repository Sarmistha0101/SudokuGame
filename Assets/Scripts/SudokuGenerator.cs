/*using System;
using System.Linq;

/// <summary>Pure C# puzzle generator (no Unity code). Creates a puzzle with exactly one solution.</summary>
public class SudokuGenerator
{
    private readonly System.Random _rng = new System.Random();

    public int N { get; private set; }
    public int BoxRows { get; private set; }
    public int BoxCols { get; private set; }
    public int[,] Solution { get; private set; }
    public int[,] Puzzle { get; private set; }

    public void Generate(int boxRows, int boxCols, int cluesToRemove)
    {
        BoxRows = boxRows; BoxCols = boxCols; N = boxRows * boxCols;
        Solution = new int[N, N];
        Fill(Solution);

        Puzzle = (int[,])Solution.Clone();
        var order = Enumerable.Range(0, N * N).OrderBy(_ => _rng.Next()).ToList();
        int removed = 0;

        foreach (int idx in order)
        {
            if (removed >= cluesToRemove) break;
            int r = idx / N, c = idx % N;
            int backup = Puzzle[r, c];
            Puzzle[r, c] = 0;

            int count = 0;
            CountSolutions((int[,])Puzzle.Clone(), ref count);
            if (count != 1) Puzzle[r, c] = backup;   // would make puzzle ambiguous - keep the number
            else removed++;
        }
    }

    private bool Fill(int[,] b)
    {
        for (int r = 0; r < N; r++)
            for (int c = 0; c < N; c++)
            {
                if (b[r, c] != 0) continue;
                foreach (int n in Enumerable.Range(1, N).OrderBy(_ => _rng.Next()))
                {
                    if (!IsSafe(b, r, c, n)) continue;
                    b[r, c] = n;
                    if (Fill(b)) return true;
                    b[r, c] = 0;
                }
                return false;
            }
        return true;
    }

    // Counts solutions (stops at 2); always tries the cell with the fewest candidates first (fast)
    private void CountSolutions(int[,] b, ref int count)
    {
        if (count >= 2) return;

        int bestR = -1, bestC = -1, bestCnt = N + 1;
        for (int r = 0; r < N; r++)
            for (int c = 0; c < N; c++)
            {
                if (b[r, c] != 0) continue;
                int cnt = 0;
                for (int n = 1; n <= N; n++) if (IsSafe(b, r, c, n)) cnt++;
                if (cnt == 0) return;
                if (cnt < bestCnt) { bestCnt = cnt; bestR = r; bestC = c; }
            }

        if (bestR == -1) { count++; return; }

        for (int n = 1; n <= N; n++)
        {
            if (!IsSafe(b, bestR, bestC, n)) continue;
            b[bestR, bestC] = n;
            CountSolutions(b, ref count);
            b[bestR, bestC] = 0;
            if (count >= 2) return;
        }
    }

    public bool IsSafe(int[,] b, int row, int col, int n)
    {
        for (int i = 0; i < N; i++)
        {
            if (i != col && b[row, i] == n) return false;
            if (i != row && b[i, col] == n) return false;
        }
        int br = row / BoxRows * BoxRows, bc = col / BoxCols * BoxCols;
        for (int r = br; r < br + BoxRows; r++)
            for (int c = bc; c < bc + BoxCols; c++)
                if ((r != row || c != col) && b[r, c] == n) return false;
        return true;
    }
}
*/
using System;
using System.Linq;

/// <summary>Pure C# puzzle generator (no Unity code). Creates a puzzle with exactly one solution.</summary>
public class SudokuGenerator
{
    private readonly System.Random _rng = new System.Random();

    public int N { get; private set; }
    public int BoxRows { get; private set; }
    public int BoxCols { get; private set; }
    public int[,] Solution { get; private set; }
    public int[,] Puzzle { get; private set; }

    public void Generate(int boxRows, int boxCols, int cluesToRemove)
    {
        BoxRows = boxRows; BoxCols = boxCols; N = boxRows * boxCols;
        Solution = new int[N, N];
        Fill(Solution);

        Puzzle = (int[,])Solution.Clone();
        var order = Enumerable.Range(0, N * N).OrderBy(_ => _rng.Next()).ToList();
        int removed = 0;

        foreach (int idx in order)
        {
            if (removed >= cluesToRemove) break;
            int r = idx / N, c = idx % N;
            int backup = Puzzle[r, c];
            Puzzle[r, c] = 0;

            int count = 0;
            CountSolutions((int[,])Puzzle.Clone(), ref count);
            if (count != 1) Puzzle[r, c] = backup;   // would make puzzle ambiguous - keep the number
            else removed++;
        }
    }

    private bool Fill(int[,] b)
    {
        for (int r = 0; r < N; r++)
            for (int c = 0; c < N; c++)
            {
                if (b[r, c] != 0) continue;
                foreach (int n in Enumerable.Range(1, N).OrderBy(_ => _rng.Next()))
                {
                    if (!IsSafe(b, r, c, n)) continue;
                    b[r, c] = n;
                    if (Fill(b)) return true;
                    b[r, c] = 0;
                }
                return false;
            }
        return true;
    }

    // Counts solutions (stops at 2); always tries the cell with the fewest candidates first (fast)
    private void CountSolutions(int[,] b, ref int count)
    {
        if (count >= 2) return;

        int bestR = -1, bestC = -1, bestCnt = N + 1;
        for (int r = 0; r < N; r++)
            for (int c = 0; c < N; c++)
            {
                if (b[r, c] != 0) continue;
                int cnt = 0;
                for (int n = 1; n <= N; n++) if (IsSafe(b, r, c, n)) cnt++;
                if (cnt == 0) return;
                if (cnt < bestCnt) { bestCnt = cnt; bestR = r; bestC = c; }
            }

        if (bestR == -1) { count++; return; }

        for (int n = 1; n <= N; n++)
        {
            if (!IsSafe(b, bestR, bestC, n)) continue;
            b[bestR, bestC] = n;
            CountSolutions(b, ref count);
            b[bestR, bestC] = 0;
            if (count >= 2) return;
        }
    }

    public bool IsSafe(int[,] b, int row, int col, int n)
    {
        for (int i = 0; i < N; i++)
        {
            if (i != col && b[row, i] == n) return false;
            if (i != row && b[i, col] == n) return false;
        }
        int br = row / BoxRows * BoxRows, bc = col / BoxCols * BoxCols;
        for (int r = br; r < br + BoxRows; r++)
            for (int c = bc; c < bc + BoxCols; c++)
                if ((r != row || c != col) && b[r, c] == n) return false;
        return true;
    }
}