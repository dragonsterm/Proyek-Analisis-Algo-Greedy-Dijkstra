# Project Analisis Algoritma IF-D

---

### Anggota
1. Jauza Ilham Maharhdika Putra (123240174)
2. Mufid Dhamarjati Kusuma (123240171)
3. Dimas Hafid Fathoni (123240159)

---

### Algoritma Greedy

Algoritma Greedy adalah metode pemecahan masalah yang bekerja langkah demi langkah[cite: 33].Pada setiap langkahnya, algoritma ini selalu mengambil pilihan terbaik yang bisa didapatkan saat itu juga (disebut optimum lokal), tanpa memedulikan konsekuensi ke depannya.

Harapannya, kumpulan pilihan sesaat tersebut akan berujung pada hasil akhir yang paling baik (optimum global).Prinsip utamanya ibarat *"take what you can get now!"*.

---

### Algoritma Dijkstra
Algoritma Dijkstra adalah salah satu penerapan algoritma Greedy yang paling populer, digunakan untuk mencari rute atau jarak terpendek dari titik awal ke titik tujuan di dalam sebuah graf/peta. Algoritma ini bertindak *greedy* karena pada setiap pergerakannya, ia akan selalu memilih dan mengunci titik tetangga yang jaraknya paling dekat, membuang opsi rute yang terlihat lebih jauh.

---

### Implementasi Kode (Murni Tanpa Visualisasi)

Di bawah ini adalah implementasi murni algoritma pencarian rute terpendek pada grid 2D menggunakan bahasa **C#**. Terdapat dua fungsi utama: versi yang belum dioptimasi dan versi yang dioptimasi menggunakan `PriorityQueue`.

```csharp
using System;
using System.Collections.Generic;
using System.Drawing;

public class DijkstraPathfinder
{
    // Fungsi bantuan untuk mendapatkan tetangga (Atas, Bawah, Kiri, Kanan)
    private List<Point> GetNeighbors(Point p, bool[,] walls, int gridSize)
    {
        List<Point> neighbors = new List<Point>();
        int[] dx = { 0, 0, 1, -1 };
        int[] dy = { 1, -1, 0, 0 };

        for (int i = 0; i < 4; i++)
        {
            int nx = p.X + dx[i];
            int ny = p.Y + dy[i];

            // Cek apakah di dalam batas grid dan bukan tembok
            if (nx >= 0 && nx < gridSize && ny >= 0 && ny < gridSize && !walls[nx, ny])
            {
                neighbors.Add(new Point(nx, ny));
            }
        }
        return neighbors;
    }

    // 1. Unoptimized Dijkstra (O(V^2))
    // Menggunakan pencarian linear pada List untuk mencari node terdekat
    public int RunUnoptimizedDijkstra(Point startPoint, Point endPoint, bool[,] walls, int gridSize)
    {
        int[,] dist = new int[gridSize, gridSize];
        List<Point> unvisited = new List<Point>();

        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                dist[x, y] = int.MaxValue;
                if (!walls[x, y]) unvisited.Add(new Point(x, y));
            }
        }
        
        dist[startPoint.X, startPoint.Y] = 0;

        while (unvisited.Count > 0)
        {
            Point current = new Point(-1, -1);
            int minDist = int.MaxValue;
            
            // [PENYEBAB O(V^2)]: Pencarian manual / linear scan
            foreach (var p in unvisited)
            {
                if (dist[p.X, p.Y] < minDist)
                {
                    minDist = dist[p.X, p.Y];
                    current = p;
                }
            }

            // Target ditemukan atau tidak ada jalan lagi
            if (minDist == int.MaxValue || current == endPoint) break;

            unvisited.Remove(current);

            // Relaksasi Tetangga
            var neighbors = GetNeighbors(current, walls, gridSize);
            foreach (var n in neighbors)
            {
                int altDist = dist[current.X, current.Y] + 1;
                if (altDist < dist[n.X, n.Y])
                {
                    dist[n.X, n.Y] = altDist;
                }
            }
        }
        
        return dist[endPoint.X, endPoint.Y];
    }

    // 2. Optimized Dijkstra (O((V+E) log V))
    // Menggunakan PriorityQueue (Min-Heap) untuk langsung mendapat node terdekat
    public int RunOptimizedDijkstra(Point startPoint, Point endPoint, bool[,] walls, int gridSize)
    {
        int[,] dist = new int[gridSize, gridSize];
        PriorityQueue<Point, int> pq = new PriorityQueue<Point, int>();

        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                dist[x, y] = int.MaxValue;
            }
        }

        dist[startPoint.X, startPoint.Y] = 0;
        pq.Enqueue(startPoint, 0);

        while (pq.Count > 0)
        {
            // [OPTIMASI]: O(log V) Mengambil elemen terkecil secara instan
            Point current = pq.Dequeue();

            // Target ditemukan
            if (current == endPoint) break;

            // Relaksasi Tetangga
            var neighbors = GetNeighbors(current, walls, gridSize);
            foreach (var n in neighbors)
            {
                int altDist = dist[current.X, current.Y] + 1;
                if (altDist < dist[n.X, n.Y])
                {
                    dist[n.X, n.Y] = altDist;
                    pq.Enqueue(n, altDist);
                }
            }
        }
        
        return dist[endPoint.X, endPoint.Y];
    }
}
// 3. Highly Optimized Dijkstra (O((V+E) log V) with Lazy Deletion)
    // Menggabungkan Min-Heap dengan pengecekan node berulang dan pemotongan cabang yang sudah maksimal (Closed Set)
    public int RunHighlyOptimizedDijkstra(Point startPoint, Point endPoint, bool[,] walls, int gridSize)
    {
        int[,] dist = new int[gridSize, gridSize];
        bool[,] visited = new bool[gridSize, gridSize];
        PriorityQueue<Point, int> pq = new PriorityQueue<Point, int>();

        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                dist[x, y] = int.MaxValue;
            }
        }

        dist[startPoint.X, startPoint.Y] = 0;
        pq.Enqueue(startPoint, 0);

        while (pq.Count > 0)
        {
            // Menyimpan priority/jarak sekaligus (TryDequeue)
            pq.TryDequeue(out Point current, out int currentDist);

            // [OPTIMASI KETIGA]: Lazy Deletion & Closed Set
            // Abaikan jarak lama yang tersisa dalam antrean jika kita sudah menemukan jalur lebih singkat sebelumnya
            if (currentDist > dist[current.X, current.Y]) continue;
            if (visited[current.X, current.Y]) continue; 
            
            visited[current.X, current.Y] = true;

            // Target ditemukan
            if (current == endPoint) break;

            // Relaksasi Tetangga
            var neighbors = GetNeighbors(current, walls, gridSize);
            foreach (var n in neighbors)
            {
                if (visited[n.X, n.Y]) continue; // Abaikan bila node tetangga sudah diproses sepenuhnya

                int altDist = dist[current.X, current.Y] + 1;
                if (altDist < dist[n.X, n.Y])
                {
                    dist[n.X, n.Y] = altDist;
                    pq.Enqueue(n, altDist);
                }
            }
        }
        
        return dist[endPoint.X, endPoint.Y];
    }
}