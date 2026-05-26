using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

public static class Visual
{
    public static Form MainWindow = null!;
    public static Panel UnoptimizedCanvas = null!;
    public static Panel OptimizedCanvas = null!;
    public static Panel HighlyOptimizedCanvas = null!;
    
    public static Label UnoptimizedCounterText = null!;
    public static Label OptimizedCounterText = null!;
    public static Label HighlyOptimizedCounterText = null!;
    
    public static Label UnoptimizedDistanceText = null!;
    public static Label OptimizedDistanceText = null!;
    public static Label HighlyOptimizedDistanceText = null!;
    
    public static Button RestartButton = null!;

    public static Panel[,] UnoptGrid = null!;
    public static Panel[,] OptGrid = null!;
    public static Panel[,] HighlyOptGrid = null!;

    public static void EnableDoubleBuffered(Control control)
    {
        typeof(Control).InvokeMember("DoubleBuffered",
            BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
            null, control, new object[] { true });
    }

    public static void InitializeGUI(int gridSize)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // Lebar jendela diperbesar menjadi 1530 agar memuat margin kanan
        MainWindow = new Form
        {
            Text = "Algoritma Greedy (Dijkstra) Visualization",
            Size = new Size(1530, 930), // <-- Ubah dari 1450 menjadi 1530
            BackColor = Color.FromArgb(13, 13, 17),
            StartPosition = FormStartPosition.CenterScreen,
            FormBorderStyle = FormBorderStyle.FixedDialog
        };
        EnableDoubleBuffered(MainWindow);

        Label title = new Label { Text = "Algoritma Greedy (Dijkstra)", ForeColor = Color.White, Font = new Font("Segoe UI", 24, FontStyle.Bold), AutoSize = false, Size = new Size(1530, 50), TextAlign = ContentAlignment.MiddleCenter, Location = new Point(0, 15) }; // <-- Ubah Size X dari 1450 ke 1530
        MainWindow.Controls.Add(title);

        Label unoptTitle = new Label { Text = "Unoptimized (O(V²))", ForeColor = Color.FromArgb(255, 76, 76), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16), Location = new Point(50, 80) };
        Label optTitle = new Label { Text = "Optimized (O((V+E) log V))", ForeColor = Color.FromArgb(76, 255, 76), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16), Location = new Point(550, 80) };
        Label highlyOptTitle = new Label { Text = "Highly Opt (Lazy Deletion)", ForeColor = Color.FromArgb(76, 219, 255), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 16), Location = new Point(1050, 80) };
        
        MainWindow.Controls.Add(unoptTitle);
        MainWindow.Controls.Add(optTitle);
        MainWindow.Controls.Add(highlyOptTitle);

        UnoptimizedCanvas = new Panel { Size = new Size(400, 400), Location = new Point(50, 120), BackColor = Color.FromArgb(20, 20, 20), BorderStyle = BorderStyle.FixedSingle };
        OptimizedCanvas = new Panel { Size = new Size(400, 400), Location = new Point(550, 120), BackColor = Color.FromArgb(20, 20, 20), BorderStyle = BorderStyle.FixedSingle };
        HighlyOptimizedCanvas = new Panel { Size = new Size(400, 400), Location = new Point(1050, 120), BackColor = Color.FromArgb(20, 20, 20), BorderStyle = BorderStyle.FixedSingle };
        
        EnableDoubleBuffered(UnoptimizedCanvas);
        EnableDoubleBuffered(OptimizedCanvas);
        EnableDoubleBuffered(HighlyOptimizedCanvas);
        
        MainWindow.Controls.Add(UnoptimizedCanvas);
        MainWindow.Controls.Add(OptimizedCanvas);
        MainWindow.Controls.Add(HighlyOptimizedCanvas);

        UnoptimizedCounterText = new Label { Text = "Operasi: 0", ForeColor = Color.FromArgb(255, 76, 76), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(50, 530) };
        OptimizedCounterText = new Label { Text = "Operasi: 0", ForeColor = Color.FromArgb(76, 255, 76), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(550, 530) };
        HighlyOptimizedCounterText = new Label { Text = "Operasi: 0", ForeColor = Color.FromArgb(76, 219, 255), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 14, FontStyle.Bold), Location = new Point(1050, 530) };
        
        UnoptimizedDistanceText = new Label { Text = "Jarak: 0", ForeColor = Color.FromArgb(255, 150, 150), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(50, 560) };
        OptimizedDistanceText = new Label { Text = "Jarak: 0", ForeColor = Color.FromArgb(150, 255, 150), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(550, 560) };
        HighlyOptimizedDistanceText = new Label { Text = "Jarak: 0", ForeColor = Color.FromArgb(150, 235, 255), AutoSize = false, Size = new Size(400, 30), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(1050, 560) };
        
        MainWindow.Controls.Add(UnoptimizedCounterText);
        MainWindow.Controls.Add(OptimizedCounterText);
        MainWindow.Controls.Add(HighlyOptimizedCounterText);
        MainWindow.Controls.Add(UnoptimizedDistanceText);
        MainWindow.Controls.Add(OptimizedDistanceText);
        MainWindow.Controls.Add(HighlyOptimizedDistanceText);

        RestartButton = new Button { Text = "Restart Simulation", BackColor = Color.FromArgb(122, 162, 247), ForeColor = Color.FromArgb(22, 22, 30), Font = new Font("Segoe UI", 14, FontStyle.Bold), Size = new Size(200, 45), Location = new Point(650, 595), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
        RestartButton.FlatAppearance.BorderSize = 0;
        MainWindow.Controls.Add(RestartButton);

        UnoptGrid = new Panel[gridSize, gridSize];
        OptGrid = new Panel[gridSize, gridSize];
        HighlyOptGrid = new Panel[gridSize, gridSize];

        int cellSize = 400 / gridSize;
        for (int x = 0; x < gridSize; x++)
        {
            for (int y = 0; y < gridSize; y++)
            {
                UnoptGrid[x, y] = new Panel { Size = new Size(cellSize - 1, cellSize - 1), Location = new Point(x * cellSize, y * cellSize), BackColor = Color.FromArgb(30, 30, 40) };
                OptGrid[x, y] = new Panel { Size = new Size(cellSize - 1, cellSize - 1), Location = new Point(x * cellSize, y * cellSize), BackColor = Color.FromArgb(30, 30, 40) };
                HighlyOptGrid[x, y] = new Panel { Size = new Size(cellSize - 1, cellSize - 1), Location = new Point(x * cellSize, y * cellSize), BackColor = Color.FromArgb(30, 30, 40) };
                
                UnoptimizedCanvas.Controls.Add(UnoptGrid[x, y]);
                OptimizedCanvas.Controls.Add(OptGrid[x, y]);
                HighlyOptimizedCanvas.Controls.Add(HighlyOptGrid[x, y]);
            }
        }

        RichTextBox codeBoxUnopt = AddCodeBoxToForm(new Point(50, 640));
        AppendText(codeBoxUnopt, "function ", Color.FromArgb(247, 118, 142));
        AppendText(codeBoxUnopt, "dijkstraStandard", Color.FromArgb(122, 162, 247));
        AppendText(codeBoxUnopt, "(Graph, start)\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxUnopt, "// O(V²) - Pencarian linear min dist\n", Color.FromArgb(86, 95, 137));
        AppendText(codeBoxUnopt, "while unvisitedNodes is not empty:\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxUnopt, "    curr = GetMinDistNode", Color.FromArgb(125, 207, 255));
        AppendText(codeBoxUnopt, "(unvisited)\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxUnopt, "    unvisitedNodes.Remove(curr)\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxUnopt, "    for each neighbor in curr.neighbors:\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxUnopt, "        updateDist(neighbor)\n", Color.FromArgb(169, 177, 214));

        RichTextBox codeBoxOpt = AddCodeBoxToForm(new Point(550, 640));
        AppendText(codeBoxOpt, "function ", Color.FromArgb(247, 118, 142));
        AppendText(codeBoxOpt, "dijkstraOptimized", Color.FromArgb(122, 162, 247));
        AppendText(codeBoxOpt, "(Graph, start)\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxOpt, "// O((V+E) log V) - Pakai Priority Queue\n", Color.FromArgb(86, 95, 137));
        AppendText(codeBoxOpt, "PQ = new PriorityQueue()\n", Color.FromArgb(125, 207, 255));
        AppendText(codeBoxOpt, "PQ.Enqueue(start, 0)\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxOpt, "while PQ is not empty:\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxOpt, "    curr = PQ.Dequeue()\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxOpt, "    for each neighbor in curr.neighbors:\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxOpt, "        if updateDist(neighbor):\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxOpt, "            PQ.Enqueue(neighbor, dist)\n", Color.FromArgb(169, 177, 214));
            
        RichTextBox codeBoxHighlyOpt = AddCodeBoxToForm(new Point(1050, 640));
        AppendText(codeBoxHighlyOpt, "function ", Color.FromArgb(247, 118, 142));
        AppendText(codeBoxHighlyOpt, "dijkstraUltimate", Color.FromArgb(122, 162, 247));
        AppendText(codeBoxHighlyOpt, "(Graph, start)\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxHighlyOpt, "// O((V+E) log V) - Lazy Deletion\n", Color.FromArgb(86, 95, 137));
        AppendText(codeBoxHighlyOpt, "PQ = new PriorityQueue()\n", Color.FromArgb(125, 207, 255));
        AppendText(codeBoxHighlyOpt, "while PQ is not empty:\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxHighlyOpt, "    curr, dist = PQ.Dequeue()\n", Color.FromArgb(169, 177, 214));
        AppendText(codeBoxHighlyOpt, "    if dist > curr.dist: continue\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxHighlyOpt, "    if visited[curr]: continue\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxHighlyOpt, "    for each neighbor in curr.neighbors:\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxHighlyOpt, "        if updateDist(neighbor):\n", Color.FromArgb(187, 154, 247));
        AppendText(codeBoxHighlyOpt, "            PQ.Enqueue(neighbor, dist)\n", Color.FromArgb(169, 177, 214));
    }

    private static RichTextBox AddCodeBoxToForm(Point location)
    {
        Panel container = new Panel { Size = new Size(400, 230), Location = location, BackColor = Color.FromArgb(22, 22, 30), Padding = new Padding(15) };
        RichTextBox rtb = new RichTextBox
        {
            BackColor = Color.FromArgb(22, 22, 30), ForeColor = Color.White, ReadOnly = true, BorderStyle = BorderStyle.None, Font = new Font("Consolas", 10.5f), Dock = DockStyle.Fill, ScrollBars = RichTextBoxScrollBars.None
        };
        container.Controls.Add(rtb);
        MainWindow.Controls.Add(container);
        return rtb;
    }

    private static void AppendText(RichTextBox box, string text, Color color)
    {
        box.SelectionStart = box.TextLength;
        box.SelectionLength = 0;
        box.SelectionColor = color;
        box.AppendText(text);
    }
}