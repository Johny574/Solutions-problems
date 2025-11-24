using System.Diagnostics;

public static class Program
{
    public static void Main(string[] args)
    {
        string stockfishpath = "C:\\Users\\johny\\Projects\\Solutions\\Stockfish\\stockfish-windows-x86-64-avx2.exe";
        Process stockfish = new Process();
        stockfish.StartInfo.FileName = stockfishpath;
        stockfish.StartInfo.RedirectStandardInput = true;
        stockfish.StartInfo.RedirectStandardOutput = true;
        stockfish.StartInfo.UseShellExecute = false;



        stockfish.Start();
    
        stockfish.StandardInput.WriteLine("uci");
        stockfish.StandardInput.Flush();
        

        stockfish.StandardInput.WriteLine("ucinewgame");
        stockfish.StandardInput.Flush();
        stockfish.StandardOutput.BaseStream.Flush();
        stockfish.StandardInput.WriteLine("isready");
        stockfish.StandardInput.Flush();



        stockfish.StandardInput.WriteLine("position startpos moves e2e4");
        stockfish.StandardInput.Flush();
        stockfish.StandardInput.WriteLine("go movetime 1000");
        stockfish.StandardInput.Flush();



        while (!stockfish.StandardOutput.EndOfStream)
        {
            string line = stockfish.StandardOutput.ReadLine();
            Console.WriteLine(line);
        }

        stockfish.Kill();
    }   
}


