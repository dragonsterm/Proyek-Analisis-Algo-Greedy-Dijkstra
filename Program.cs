// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

const int GridSize = 10;
const int DelayMs = 20;

CancellationTokenSource? _cancellationTokenSource = null;

int _unoptimizedOps = 0;
int _optimizedOps = 0;
int _highlyOptimizedOps = 0;
int _unoptimizedDist = 0;
int _optimizedDist = 0; 
int _highlyOptimizedDist = 0;

bool[,] _walls = new bool[GridSize, GridSize];

Point _startPoint = new Point(0, 0);
Point _endPoint = new Point(GridSize - 1, GridSize - 1);

Visual.InitializeGUI(GridSize);
Visual.MainWindow.Load += (s, e) => StartSimulation();
Visual.RestartButton.Click += (s, e) => StartSimulation();
Application.Run(Visual.MainWindow);

async void StartSimulation()
{
    _cancellationTokenSource?.Cancel();
    _cancellationTokenSource = new CancellationTokenSource();
    var token = _cancellationTokenSource.Token;

    _unoptimizedOps = 0;
    _optimizedOps = 0;
    _highlyOptimizedOps = 0;
    _unoptimizedDist = 0;
    _optimizedDist = 0;
    _highlyOptimizedDist = 0;
    GenerateRandomWalls();
    UpdateHUD();

    try
    {
        var task1 = RunUnoptimizedDijkstra(token);
        var task2 = RunOptimizedDijkstra(token);
        var task3 = RunHighlyOptimizedDijkstra(token);
        await Task.WhenAll(task1, task2, task3);
    }
    catch (OperationCanceledException) { }
}

void GenerateRandomWalls()
{
    var rand = new Random();
    
    HashSet<Point> safePath = new HashSet<Point>();
    int curX = _startPoint.X;
    int curY = _startPoint.Y;
    safePath.Add(new Point(curX, curY));

    while (curX != _endPoint.X || curY != _endPoint.Y)
    {
        if (curX < _endPoint.X && curY < _endPoint.Y)
        {
            if (rand.Next(2) == 0) curX++;
            else curY++;
        }
        else if (curX < _endPoint.X) curX++;
        else if (curY < _endPoint.Y) curY++;
        
        else if (curX > _endPoint.X) curX--;
        else if (curY > _endPoint.Y) curY--;
        
        safePath.Add(new Point(curX, curY));
    }

    for (int x = 0; x < GridSize; x++)
    {
        for (int y = 0; y < GridSize; y++)
        {
            // Jika kotak ini termasuk jalur aman, paksa menjadi jalan
            if (safePath.Contains(new Point(x, y)))
            {
                _walls[x, y] = false;
            }
            else
            {
                _walls[x, y] = (rand.Next(100) < 25);
            }

            Color cellColor = _walls[x, y] ? Color.FromArgb(10, 10, 15) : Color.FromArgb(30, 30, 40);
            
            if (x == _startPoint.X && y == _startPoint.Y) cellColor = Color.Crimson;
            if (x == _endPoint.X && y == _endPoint.Y) cellColor = Color.SpringGreen;

            Visual.UnoptGrid[x, y].BackColor = cellColor;
            Visual.OptGrid[x, y].BackColor = cellColor;
            Visual.HighlyOptGrid[x, y].BackColor = cellColor;
        }
    }
}

// 1. Unoptimized Dijkstra (O(V^2))
// Menggunakan List pencarian linear untuk mendapatkan node dengan jarak terdekat
async Task RunUnoptimizedDijkstra(CancellationToken token)
{
    int[,] dist = new int[GridSize, GridSize];
    Point?[,] prev = new Point?[GridSize, GridSize];
    List<Point> unvisited = new List<Point>();

    for (int x = 0; x < GridSize; x++)
    {
        for (int y = 0; y < GridSize; y++)
        {
            dist[x, y] = int.MaxValue;
            if (!_walls[x, y]) unvisited.Add(new Point(x, y));
        }
    }
    dist[_startPoint.X, _startPoint.Y] = 0;

    while (unvisited.Count > 0)
    {
        token.ThrowIfCancellationRequested();

        // [PENYEBAB O(V^2)]: Pencarian linear ke semua kotak yang belum dikunjungi
        Point current = new Point(-1, -1);
        int minDist = int.MaxValue;
        
        foreach (var p in unvisited)
        {
            _unoptimizedOps++; // Menghitung setiap kali algoritma memindai array
            if (dist[p.X, p.Y] < minDist)
            {
                minDist = dist[p.X, p.Y];
                current = p;
            }
        }

        UpdateHUD();

        // Jika tidak ada jalan lagi atau target sudah ditemukan
        if (minDist == int.MaxValue || current == _endPoint) break;

        unvisited.Remove(current);

        // Warnai node yang sedang dieksplorasi kecuali start atau end
        if (current != _startPoint && current != _endPoint)
        {
            Visual.MainWindow.Invoke(() => Visual.UnoptGrid[current.X, current.Y].BackColor = Color.SteelBlue);
        }

        // Relaksasi Tetangga (Atas, Bawah, Kiri, Kanan)
        var neighbors = GetNeighbors(current);
        foreach (var n in neighbors)
        {
            _unoptimizedOps++;
            int altDist = dist[current.X, current.Y] + 1;
            if (altDist < dist[n.X, n.Y])
            {
                dist[n.X, n.Y] = altDist;
                prev[n.X, n.Y] = current;
                
                if (n != _startPoint && n != _endPoint)
                    Visual.MainWindow.Invoke(() => Visual.UnoptGrid[n.X, n.Y].BackColor = Color.LightSkyBlue);
            }
        }
        await Task.Delay(DelayMs, token);
    }
    if (dist[_endPoint.X, _endPoint.Y] != int.MaxValue)
        _unoptimizedDist = dist[_endPoint.X, _endPoint.Y];
    
    UpdateHUD();
    await DrawPathUnopt(prev);
}

// 2. Optimized Dijkstra (O((V+E) log V))
// Menggunakan PriorityQueue, pencarian target terdekat langsung didapat (instan)
async Task RunOptimizedDijkstra(CancellationToken token)
{
    int[,] dist = new int[GridSize, GridSize];
    Point?[,] prev = new Point?[GridSize, GridSize];
    PriorityQueue<Point, int> pq = new PriorityQueue<Point, int>();

    for (int x = 0; x < GridSize; x++)
        for (int y = 0; y < GridSize; y++)
            dist[x, y] = int.MaxValue;

    dist[_startPoint.X, _startPoint.Y] = 0;
    pq.Enqueue(_startPoint, 0);

    while (pq.Count > 0)
    {
        token.ThrowIfCancellationRequested();

        // [OPTIMASI]: Mengambil node terdekat langsung dari atas Antrean Prioritas
        Point current = pq.Dequeue();
        _optimizedOps++; // Dihitung sebagai operasi pengambilan (cepat)
        UpdateHUD();

        if (current == _endPoint) break;

        if (current != _startPoint && current != _endPoint)
        {
            Visual.MainWindow.Invoke(() => Visual.OptGrid[current.X, current.Y].BackColor = Color.ForestGreen);
        }

        var neighbors = GetNeighbors(current);
        foreach (var n in neighbors)
        {
            _optimizedOps++;
            int altDist = dist[current.X, current.Y] + 1;
            if (altDist < dist[n.X, n.Y])
            {
                dist[n.X, n.Y] = altDist;
                prev[n.X, n.Y] = current;
                pq.Enqueue(n, altDist);

                if (n != _startPoint && n != _endPoint)
                    Visual.MainWindow.Invoke(() => Visual.OptGrid[n.X, n.Y].BackColor = Color.LightGreen);
            }
        }
        await Task.Delay(DelayMs, token);
    }
    if (dist[_endPoint.X, _endPoint.Y] != int.MaxValue)
        _optimizedDist = dist[_endPoint.X, _endPoint.Y];
    
    UpdateHUD();
    await DrawPathOpt(prev);
}

// 3. Highly Optimized Dijkstra (O((V+E) log V) with Lazy Deletion)
// Menggabungkan Min-Heap dengan pengecekan node berulang dan pemotongan cabang yang sudah maksimal (Closed Set)
async Task RunHighlyOptimizedDijkstra(CancellationToken token)
{
    int[,] dist = new int[GridSize, GridSize];
    Point?[,] prev = new Point?[GridSize, GridSize];
    bool[,] visited = new bool[GridSize, GridSize];
    PriorityQueue<Point, int> pq = new PriorityQueue<Point, int>();

    for (int x = 0; x < GridSize; x++)
        for (int y = 0; y < GridSize; y++)
            dist[x, y] = int.MaxValue;

    dist[_startPoint.X, _startPoint.Y] = 0;
    pq.Enqueue(_startPoint, 0);

    while (pq.Count > 0)
    {
        token.ThrowIfCancellationRequested();

        // Menyimpan priority/jarak sekaligus (TryDequeue)
        pq.TryDequeue(out Point current, out int currentDist);
        _highlyOptimizedOps++; 

        // [OPTIMASI KETIGA]: Lazy Deletion & Closed Set
        // Abaikan jarak lama yang tersisa dalam antrean jika kita sudah menemukan jalur lebih singkat sebelumnya
        if (currentDist > dist[current.X, current.Y]) continue;
        if (visited[current.X, current.Y]) continue; 
        
        visited[current.X, current.Y] = true;
        UpdateHUD();

        if (current == _endPoint) break;

        if (current != _startPoint && current != _endPoint)
        {
            Visual.MainWindow.Invoke(() => Visual.HighlyOptGrid[current.X, current.Y].BackColor = Color.Teal);
        }

        var neighbors = GetNeighbors(current);
        foreach (var n in neighbors)
        {
            if (visited[n.X, n.Y]) continue; // Abaikan bila node tetangga sudah diproses sepenuhnya

            _highlyOptimizedOps++;
            int altDist = dist[current.X, current.Y] + 1;
            if (altDist < dist[n.X, n.Y])
            {
                dist[n.X, n.Y] = altDist;
                prev[n.X, n.Y] = current;
                pq.Enqueue(n, altDist);

                if (n != _startPoint && n != _endPoint)
                    Visual.MainWindow.Invoke(() => Visual.HighlyOptGrid[n.X, n.Y].BackColor = Color.MediumTurquoise);
            }
        }
        await Task.Delay(DelayMs, token);
    }
    if (dist[_endPoint.X, _endPoint.Y] != int.MaxValue)
        _highlyOptimizedDist = dist[_endPoint.X, _endPoint.Y];
    
    UpdateHUD();
    await DrawPathHighlyOpt(prev);
}

// Rute kuning dari akhir ke awal
async Task DrawPathUnopt(Point?[,] prev)
{
    Point? curr = prev[_endPoint.X, _endPoint.Y];
    while (curr != null && curr != _startPoint)
    {
        Visual.MainWindow.Invoke(() => Visual.UnoptGrid[curr.Value.X, curr.Value.Y].BackColor = Color.Gold);
        curr = prev[curr.Value.X, curr.Value.Y];
        await Task.Delay(15);
    }
}

async Task DrawPathOpt(Point?[,] prev)
{
    Point? curr = prev[_endPoint.X, _endPoint.Y];
    while (curr != null && curr != _startPoint)
    {
        Visual.MainWindow.Invoke(() => Visual.OptGrid[curr.Value.X, curr.Value.Y].BackColor = Color.Gold);
        curr = prev[curr.Value.X, curr.Value.Y];
        await Task.Delay(15);
    }
}

async Task DrawPathHighlyOpt(Point?[,] prev)
{
    Point? curr = prev[_endPoint.X, _endPoint.Y];
    while (curr != null && curr != _startPoint)
    {
        Visual.MainWindow.Invoke(() => Visual.HighlyOptGrid[curr.Value.X, curr.Value.Y].BackColor = Color.Gold);
        curr = prev[curr.Value.X, curr.Value.Y];
        await Task.Delay(15);
    }
}

List<Point> GetNeighbors(Point p)
{
    List<Point> neighbors = new List<Point>();
    int[] dx = { 0, 0, 1, -1 };
    int[] dy = { 1, -1, 0, 0 };

    for (int i = 0; i < 4; i++)
    {
        int nx = p.X + dx[i];
        int ny = p.Y + dy[i];

        if (nx >= 0 && nx < GridSize && ny >= 0 && ny < GridSize && !_walls[nx, ny])
        {
            neighbors.Add(new Point(nx, ny));
        }
    }
    return neighbors;
}

void UpdateHUD()
{
    Visual.MainWindow.Invoke(() => {
        Visual.UnoptimizedCounterText.Text = $"Operasi (Memindai Array): {_unoptimizedOps}";
        Visual.OptimizedCounterText.Text = $"Operasi (Min-Heap): {_optimizedOps}";
        Visual.HighlyOptimizedCounterText.Text = $"Operasi (Lazy Deletion): {_highlyOptimizedOps}";
        
        Visual.UnoptimizedDistanceText.Text = $"Jarak: {_unoptimizedDist}";
        Visual.OptimizedDistanceText.Text = $"Jarak: {_optimizedDist}";
        Visual.HighlyOptimizedDistanceText.Text = $"Jarak: {_highlyOptimizedDist}";
    });
}