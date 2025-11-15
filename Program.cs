using System.Diagnostics;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length < 3)
        {
            Console.WriteLine("Uso: Program <arquivo_entrada> <origem> <destino>");
            Console.WriteLine("Exemplo: Program teste_3x3.txt \"0,0\" \"2,2\"");
            return;
        }

        string inputFile = args[0];
        string[] origemStr = args[1].Replace("\"", "").Split(',');
        string[] destinoStr = args[2].Replace("\"", "").Split(',');

        int origemX = int.Parse(origemStr[0]);
        int origemY = int.Parse(origemStr[1]);
        int destinoX = int.Parse(destinoStr[0]);
        int destinoY = int.Parse(destinoStr[1]);

        try
        {
            int[,] grafo = LerGrafo(inputFile);
            int tamanho = (int)Math.Sqrt(grafo.GetLength(0));

            Node origem = new Node(origemX, origemY);
            Node destino = new Node(destinoX, destinoY);

            // Executar todos os algoritmos
            ExecutarAlgoritmos(inputFile, grafo, tamanho, origem, destino);

            Console.WriteLine("Arquivos de saída gerados com sucesso!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro: {ex.Message}");
        }
    }

    static int[,] LerGrafo(string arquivo)
    {
        string[] linhas = File.ReadAllLines(arquivo);
        int n = linhas.Length;
        int[,] grafo = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            string[] valores = linhas[i].Trim().Split(new[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < n; j++)
            {
                grafo[i, j] = int.Parse(valores[j]);
            }
        }

        return grafo;
    }

    static void ExecutarAlgoritmos(string inputFile, int[,] grafo, int tamanho,
        Node origem, Node destino)
    {
        // BFS
        var resultBFS = BFS(grafo, tamanho, origem, destino);
        SalvarResultado(inputFile + ".bfs", "BFS", null, origem, destino, resultBFS);

        // DFS
        var resultDFS = DFS(grafo, tamanho, origem, destino);
        SalvarResultado(inputFile + ".dfs", "DFS", null, origem, destino, resultDFS);

        // Dijkstra
        var resultDijkstra = Dijkstra(grafo, tamanho, origem, destino);
        SalvarResultado(inputFile + ".dijkstra", "DIJKSTRA", null, origem, destino, resultDijkstra);

        // Greedy Best-First Search - Manhattan
        var resultGBSManhattan = GreedyBestFirstSearch(grafo, tamanho, origem, destino,
            HeuristicType.Manhattan);
        SalvarResultado(inputFile + ".gbs.manhattan", "GREEDY BEST-FIRST-SEARCH",
            "Manhattan", origem, destino, resultGBSManhattan);

        // Greedy Best-First Search - Euclidiana
        var resultGBSEuclidiana = GreedyBestFirstSearch(grafo, tamanho, origem, destino,
            HeuristicType.Euclidiana);
        SalvarResultado(inputFile + ".gbs.euclidiana", "GREEDY BEST-FIRST-SEARCH",
            "Euclidiana", origem, destino, resultGBSEuclidiana);

        // A* - Manhattan
        var resultAStarManhattan = AStar(grafo, tamanho, origem, destino,
            HeuristicType.Manhattan);
        SalvarResultado(inputFile + ".a.manhattan", "A*", "Manhattan", origem, destino,
            resultAStarManhattan);

        // A* - Euclidiana
        var resultAStarEuclidiana = AStar(grafo, tamanho, origem, destino,
            HeuristicType.Euclidiana);
        SalvarResultado(inputFile + ".a.euclidiana", "A*", "Euclidiana", origem, destino,
            resultAStarEuclidiana);
    }

    static Result BFS(int[,] grafo, int tamanho, Node origem, Node destino)
    {
        var sw = Stopwatch.StartNew();
        var fila = new Queue<Node>();
        var visitados = new HashSet<string>();
        var ordemVisita = new List<Node>();
        var parent = new Dictionary<string, Node>();
        int nosExpandidos = 0;

        fila.Enqueue(origem);
        visitados.Add(origem.Key);
        parent[origem.Key] = null;

        while (fila.Count > 0)
        {
            var atual = fila.Dequeue();
            ordemVisita.Add(new Node(atual.X, atual.Y));
            nosExpandidos++;

            if (atual.X == destino.X && atual.Y == destino.Y)
            {
                sw.Stop();
                var caminho = ReconstruirCaminho(parent, destino);
                int custo = CalcularCusto(grafo, tamanho, caminho);
                return new Result(caminho, custo, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
            }

            foreach (var vizinho in ObterVizinhos(grafo, tamanho, atual))
            {
                if (!visitados.Contains(vizinho.Key))
                {
                    visitados.Add(vizinho.Key);
                    parent[vizinho.Key] = atual;
                    fila.Enqueue(vizinho);
                }
            }
        }

        sw.Stop();
        return new Result(null, 0, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
    }

    static Result DFS(int[,] grafo, int tamanho, Node origem, Node destino)
    {
        var sw = Stopwatch.StartNew();
        var pilha = new Stack<Node>();
        var visitados = new HashSet<string>();
        var ordemVisita = new List<Node>();
        var parent = new Dictionary<string, Node>();
        int nosExpandidos = 0;

        pilha.Push(origem);

        while (pilha.Count > 0)
        {
            var atual = pilha.Pop();

            if (visitados.Contains(atual.Key))
                continue;

            visitados.Add(atual.Key);
            ordemVisita.Add(new Node(atual.X, atual.Y));
            nosExpandidos++;

            if (atual.X == destino.X && atual.Y == destino.Y)
            {
                sw.Stop();
                var caminho = ReconstruirCaminho(parent, destino);
                int custo = CalcularCusto(grafo, tamanho, caminho);
                return new Result(caminho, custo, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
            }

            foreach (var vizinho in ObterVizinhos(grafo, tamanho, atual))
            {
                if (!visitados.Contains(vizinho.Key))
                {
                    if (!parent.ContainsKey(vizinho.Key))
                        parent[vizinho.Key] = atual;
                    pilha.Push(vizinho);
                }
            }
        }

        sw.Stop();
        return new Result(null, 0, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
    }

    static Result Dijkstra(int[,] grafo, int tamanho, Node origem, Node destino)
    {
        var sw = Stopwatch.StartNew();
        var distancias = new Dictionary<string, int>();
        var parent = new Dictionary<string, Node>();
        var visitados = new HashSet<string>();
        var ordemVisita = new List<Node>();
        var pq = new SortedSet<(int dist, string key, Node node)>(
            Comparer<(int, string, Node)>.Create((a, b) =>
            {
                int cmp = a.Item1.CompareTo(b.Item1);
                return cmp != 0 ? cmp : a.Item2.CompareTo(b.Item2);
            }));
        int nosExpandidos = 0;

        distancias[origem.Key] = 0;
        pq.Add((0, origem.Key, origem));

        while (pq.Count > 0)
        {
            // CORRIGIDO: Substituído '_' por keyDescartada para evitar erro CS0128
            var (distAtual, keyDescartada, atual) = pq.Min;
            pq.Remove(pq.Min);

            if (visitados.Contains(atual.Key))
                continue;

            visitados.Add(atual.Key);
            ordemVisita.Add(atual);
            nosExpandidos++;

            if (atual.X == destino.X && atual.Y == destino.Y)
            {
                sw.Stop();
                var caminho = ReconstruirCaminho(parent, destino);
                return new Result(caminho, distancias[destino.Key], nosExpandidos, ordemVisita,
                    sw.Elapsed.TotalMilliseconds);
            }

            foreach (var vizinho in ObterVizinhos(grafo, tamanho, atual))
            {
                int peso = ObterPeso(grafo, tamanho, atual, vizinho);
                int novaDist = distAtual + peso;

                if (!distancias.ContainsKey(vizinho.Key) ||
                    novaDist < distancias[vizinho.Key])
                {
                    distancias[vizinho.Key] = novaDist;
                    parent[vizinho.Key] = atual;
                    pq.Add((novaDist, vizinho.Key, vizinho));
                }
            }
        }

        sw.Stop();
        return new Result(null, 0, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
    }

    static Result GreedyBestFirstSearch(int[,] grafo, int tamanho, Node origem,
        Node destino, HeuristicType heuristic)
    {
        var sw = Stopwatch.StartNew();
        var pq = new SortedSet<(double h, string key, Node node)>(
            Comparer<(double, string, Node)>.Create((a, b) =>
            {
                int cmp = a.Item1.CompareTo(b.Item1);
                return cmp != 0 ? cmp : a.Item2.CompareTo(b.Item2);
            }));
        var visitados = new HashSet<string>();
        var ordemVisita = new List<Node>();
        var parent = new Dictionary<string, Node>();
        int nosExpandidos = 0;

        double hInicial = CalcularHeuristica(origem, destino, heuristic);
        pq.Add((hInicial, origem.Key, origem));

        while (pq.Count > 0)
        {
            // CORRIGIDO: Substituído '_' por hDescartado e keyDescartada para evitar erro CS0128
            var (hDescartado, keyDescartada, atual) = pq.Min;
            pq.Remove(pq.Min);

            if (visitados.Contains(atual.Key))
                continue;

            visitados.Add(atual.Key);
            ordemVisita.Add(atual);
            nosExpandidos++;

            if (atual.X == destino.X && atual.Y == destino.Y)
            {
                sw.Stop();
                var caminho = ReconstruirCaminho(parent, destino);
                int custo = CalcularCusto(grafo, tamanho, caminho);
                return new Result(caminho, custo, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
            }

            foreach (var vizinho in ObterVizinhos(grafo, tamanho, atual))
            {
                if (!visitados.Contains(vizinho.Key))
                {
                    parent[vizinho.Key] = atual;
                    double h = CalcularHeuristica(vizinho, destino, heuristic);
                    pq.Add((h, vizinho.Key, vizinho));
                }
            }
        }

        sw.Stop();
        return new Result(null, 0, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
    }

    static Result AStar(int[,] grafo, int tamanho, Node origem, Node destino,
        HeuristicType heuristic)
    {
        var sw = Stopwatch.StartNew();
        var gScore = new Dictionary<string, int>();
        var fScore = new Dictionary<string, double>();
        var parent = new Dictionary<string, Node>();
        var visitados = new HashSet<string>();
        var ordemVisita = new List<Node>();
        var pq = new SortedSet<(double f, string key, Node node)>(
            Comparer<(double, string, Node)>.Create((a, b) =>
            {
                int cmp = a.Item1.CompareTo(b.Item1);
                return cmp != 0 ? cmp : a.Item2.CompareTo(b.Item2);
            }));
        int nosExpandidos = 0;

        gScore[origem.Key] = 0;
        fScore[origem.Key] = CalcularHeuristica(origem, destino, heuristic);
        pq.Add((fScore[origem.Key], origem.Key, origem));

        while (pq.Count > 0)
        {
            // CORRIGIDO: Substituído '_' por fDescartado e keyDescartada para evitar erro CS0128
            var (fDescartado, keyDescartada, atual) = pq.Min;
            pq.Remove(pq.Min);

            if (visitados.Contains(atual.Key))
                continue;

            visitados.Add(atual.Key);
            ordemVisita.Add(atual);
            nosExpandidos++;

            if (atual.X == destino.X && atual.Y == destino.Y)
            {
                sw.Stop();
                var caminho = ReconstruirCaminho(parent, destino);
                return new Result(caminho, gScore[destino.Key], nosExpandidos, ordemVisita,
                    sw.Elapsed.TotalMilliseconds);
            }

            foreach (var vizinho in ObterVizinhos(grafo, tamanho, atual))
            {
                int peso = ObterPeso(grafo, tamanho, atual, vizinho);
                int tentativaG = (gScore.ContainsKey(atual.Key) ? gScore[atual.Key] : int.MaxValue) + peso;

                if (!gScore.ContainsKey(vizinho.Key) ||
                    tentativaG < gScore[vizinho.Key])
                {
                    parent[vizinho.Key] = atual;
                    gScore[vizinho.Key] = tentativaG;
                    double h = CalcularHeuristica(vizinho, destino, heuristic);
                    fScore[vizinho.Key] = tentativaG + h;

                    pq.Add((fScore[vizinho.Key], vizinho.Key, vizinho));
                }
            }
        }

        sw.Stop();
        return new Result(null, 0, nosExpandidos, ordemVisita, sw.Elapsed.TotalMilliseconds);
    }

    static List<Node> ObterVizinhos(int[,] grafo, int tamanho, Node node)
    {
        var vizinhos = new List<Node>();
        int nodeIndex = node.X * tamanho + node.Y;

        for (int i = 0; i < grafo.GetLength(0); i++)
        {
            if (grafo[nodeIndex, i] > 0)
            {
                int x = i / tamanho;
                int y = i % tamanho;
                vizinhos.Add(new Node(x, y));
            }
        }

        return vizinhos;
    }

    static int ObterPeso(int[,] grafo, int tamanho, Node de, Node para)
    {
        int deIndex = de.X * tamanho + de.Y;
        int paraIndex = para.X * tamanho + para.Y;
        return grafo[deIndex, paraIndex];
    }

    static double CalcularHeuristica(Node a, Node b, HeuristicType type)
    {
        if (type == HeuristicType.Manhattan)
            return Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        else // Euclidiana
            return Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
    }

    static List<Node> ReconstruirCaminho(Dictionary<string, Node> parent, Node destino)
    {
        var caminho = new List<Node>();
        var atual = destino;

        while (atual != null)
        {
            caminho.Add(atual);
            if (parent.ContainsKey(atual.Key))
                atual = parent[atual.Key];
            else
                break;
        }

        caminho.Reverse();
        return caminho;
    }

    static int CalcularCusto(int[,] grafo, int tamanho, List<Node> caminho)
    {
        if (caminho == null || caminho.Count < 2)
            return 0;

        int custo = 0;
        for (int i = 0; i < caminho.Count - 1; i++)
        {
            custo += ObterPeso(grafo, tamanho, caminho[i], caminho[i + 1]);
        }

        return custo;
    }

    static void SalvarResultado(string arquivo, string algoritmo, string heuristica,
        Node origem, Node destino, Result result)
    {
        using (StreamWriter writer = new StreamWriter(arquivo))
        {
            writer.WriteLine($"ALGORITIMO: {algoritmo}");
            writer.WriteLine($"HEURISTICA: {heuristica ?? ""}");
            writer.WriteLine($"ORIGEM: ({origem.X},{origem.Y})");
            writer.WriteLine($"DESTINO: ({destino.X},{destino.Y})");

            if (result.Caminho != null && result.Caminho.Count > 0)
            {
                string caminhoStr = string.Join(" -> ",
                    result.Caminho.Select(n => $"({n.X},{n.Y})"));
                writer.WriteLine($"CAMINHO: {caminhoStr}");
            }
            else
            {
                writer.WriteLine("CAMINHO: ");
            }

            writer.WriteLine($"CUSTO: {result.Custo}");
            writer.WriteLine($"NOS EXPANDIDOS: {result.NosExpandidos}");

            if (result.NosVisitados != null && result.NosVisitados.Count > 0)
            {
                string visitadosStr = string.Join(" -> ",
                    result.NosVisitados.Select(n => $"({n.X},{n.Y})"));
                writer.WriteLine($"NOS VISITADOS: {visitadosStr}");
            }
            else
            {
                writer.WriteLine("NOS VISITADOS: ");
            }

            writer.WriteLine($"TEMPO (ms): {result.Tempo:F2}");
        }
    }
}

class Node
{
    public int X { get; set; }
    public int Y { get; set; }
    public string Key => $"{X},{Y}";

    public Node(int x, int y)
    {
        X = x;
        Y = y;
    }
}

class Result
{
    public List<Node> Caminho { get; set; }
    public int Custo { get; set; }
    public int NosExpandidos { get; set; }
    public List<Node> NosVisitados { get; set; }
    public double Tempo { get; set; }

    public Result(List<Node> caminho, int custo, int nosExpandidos, List<Node> nosVisitados, double tempo)
    {
        Caminho = caminho;
        Custo = custo;
        NosExpandidos = nosExpandidos;
        NosVisitados = nosVisitados;
        Tempo = tempo;
    }
}

enum HeuristicType
{
    Manhattan,
    Euclidiana
}