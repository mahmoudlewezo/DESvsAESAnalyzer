
using DESvsAESAnalyzer.Models;
using DESvsAESAnalyzer.Services;
using System.Globalization;
using System.Text;
using System.Drawing;

namespace DESvsAESAnalyzer
{
    public partial class Form1 : Form
    {
        private DataGridView grid = new();
        private Panel chartPanel = new();
        private Panel decryptionChartPanel = new();
        private Label conclusionLabel = new();
        private Button runButton = new();
        private Button exportButton = new();

        private List<BenchmarkResult> results = new();

        public Form1()
        {
            InitializeComponent();
            BuildDashboard();
        }

        private void BuildDashboard()
        {
            Text = "DES vs AES Performance Analyzer";
            Size = new Size(1150, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(24, 29, 40);

            Label title = new Label
            {
                Text = "DES vs AES Performance Analyzer",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(25, 20)
            };

            runButton.Text = "Run Benchmark";
            runButton.Location = new Point(25, 80);
            runButton.Size = new Size(170, 45);
            runButton.BackColor = Color.SeaGreen;
            runButton.ForeColor = Color.White;
            runButton.FlatStyle = FlatStyle.Flat;
            runButton.Click += RunBenchmark_Click;

            exportButton.Text = "Export CSV";
            exportButton.Location = new Point(210, 80);
            exportButton.Size = new Size(150, 45);
            exportButton.BackColor = Color.SteelBlue;
            exportButton.ForeColor = Color.White;
            exportButton.FlatStyle = FlatStyle.Flat;
            exportButton.Enabled = false;
            exportButton.Click += ExportCSV_Click;

            grid.Location = new Point(25, 145);
            grid.Size = new Size(1080, 260);
            grid.BackgroundColor = Color.White;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.Columns.Add("Algorithm", "Algorithm");
            grid.Columns.Add("FileSize", "File Size");
            grid.Columns.Add("EncryptedSize", "Encrypted Size");
            grid.Columns.Add("Encryption", "Encryption (ms)");
            grid.Columns.Add("Decryption", "Decryption (ms)");
            grid.Columns.Add("Throughput", "Throughput (MB/s)");
            grid.Columns.Add("Verified", "Verified");

            //chartPanel.Location = new Point(25, 420);
            //chartPanel.Size = new Size(1080, 250);
            //chartPanel.BackColor = Color.FromArgb(35, 42, 56);
            //chartPanel.Paint += ChartPanel_Paint;
            // Encryption Chart
            chartPanel = new Panel
            {
                Location = new Point(25, 420),
                Size = new Size(530, 250),
                BackColor = Color.FromArgb(35, 42, 56),
                BorderStyle = BorderStyle.FixedSingle
            };

            chartPanel.Paint += ChartPanel_Paint;

            // Decryption Chart
            decryptionChartPanel = new Panel
            {
                Location = new Point(575, 420),
                Size = new Size(530, 250),
                BackColor = Color.FromArgb(35, 42, 56),
                BorderStyle = BorderStyle.FixedSingle
            };

            decryptionChartPanel.Paint += DecryptionChartPanel_Paint;




            conclusionLabel.Location = new Point(25, 690);
            conclusionLabel.Size = new Size(1080, 50);
            conclusionLabel.ForeColor = Color.White;
            conclusionLabel.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            Controls.Add(title);
            Controls.Add(runButton);
            Controls.Add(exportButton);
            Controls.Add(grid);
            Controls.Add(chartPanel);
            Controls.Add(decryptionChartPanel);
            Controls.Add(conclusionLabel);
        }

        private async void RunBenchmark_Click(
            object? sender, EventArgs e)
        {
            try
            {
                runButton.Enabled = false;
                runButton.Text = "Testing...";

                grid.Rows.Clear();
                conclusionLabel.Text =
                    "Running performance tests...";

                BenchmarkService service = new();

                results = await Task.Run(
                    () => service.RunAllTests()
                );

                DisplayResults();

                chartPanel.Invalidate();
                decryptionChartPanel.Invalidate();

                ShowConclusion();

                exportButton.Enabled = true;

                MessageBox.Show(
                    "Benchmark completed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Benchmark Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                runButton.Enabled = true;
                runButton.Text = "Run Benchmark";
            }
        }

        private void DisplayResults()
        {
            grid.Rows.Clear();

            foreach (var result in results)
            {
                grid.Rows.Add(
                    result.Algorithm,
                    result.FileSize,
                    $"{result.EncryptedSizeBytes:N0} Bytes",
                    result.EncryptionTimeMs.ToString("F4"),
                    result.DecryptionTimeMs.ToString("F4"),
                    result.ThroughputMBps.ToString("F2"),
                    result.IsVerified ? "PASS" : "FAIL"
                );
            }
        }

        private void ShowConclusion()
        {
            var aesAverage = results
                .Where(x => x.Algorithm == "AES")
                .Average(x => x.EncryptionTimeMs);

            var desAverage = results
                .Where(x => x.Algorithm == "DES")
                .Average(x => x.EncryptionTimeMs);

            string faster = aesAverage < desAverage
                ? "AES"
                : desAverage < aesAverage
                    ? "DES"
                    : "Both algorithms have similar performance";

            bool allVerified = results.All(x => x.IsVerified);

            conclusionLabel.Text =
                $"Fastest average encryption: {faster} | " +
                $"All files verified: {(allVerified ? "YES" : "NO")}";
        }


        //    private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        //    {
        //        Graphics g = e.Graphics;

        //        // Prevent drawing if panel has no valid size
        //        if (chartPanel.Width <= 0 || chartPanel.Height <= 0)
        //            return;

        //        // Drawing settings
        //        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        //        g.Clear(Color.FromArgb(32, 38, 52));

        //        // Fonts and brushes
        //        using Font titleFont = new Font("Arial", 12, FontStyle.Bold);
        //        using Font labelFont = new Font("Arial", 9, FontStyle.Regular);
        //        using Font valueFont = new Font("Arial", 8, FontStyle.Bold);

        //        using Brush whiteBrush = new SolidBrush(Color.White);
        //        using Brush grayBrush = new SolidBrush(Color.LightGray);
        //        using Brush aesBrush = new SolidBrush(Color.DodgerBlue);
        //        using Brush desBrush = new SolidBrush(Color.Orange);

        //        using Pen gridPen = new Pen(Color.FromArgb(65, 75, 95), 1);

        //        // Chart title
        //        g.DrawString(
        //            "Encryption Time Comparison (ms)",
        //            titleFont,
        //            whiteBrush,
        //            new PointF(20f, 12f)
        //        );

        //        if (results == null || results.Count == 0)
        //        {
        //            g.DrawString(
        //                "Run benchmark to display results.",
        //                labelFont,
        //                grayBrush,
        //                new PointF(20f, 50f)
        //            );

        //            return;
        //        }

        //        // Chart dimensions
        //        float left = 90f;
        //        float right = chartPanel.Width - 30f;
        //        float top = 65f;
        //        float bottom = chartPanel.Height - 45f;

        //        float chartWidth = right - left;
        //        float chartHeight = bottom - top;

        //        if (chartWidth <= 0 || chartHeight <= 0)
        //            return;

        //        // Find maximum encryption time
        //        double maxTime = results.Max(x => x.EncryptionTimeMs);

        //        if (maxTime <= 0)
        //            maxTime = 1;

        //        maxTime *= 1.2;

        //        // Draw horizontal grid lines
        //        for (int i = 0; i <= 5; i++)
        //        {
        //            float y = bottom - (chartHeight / 5f * i);

        //            g.DrawLine(gridPen, left, y, right, y);

        //            double value = maxTime / 5 * i;

        //            g.DrawString(
        //                value.ToString("0.00"),
        //                labelFont,
        //                grayBrush,
        //                new PointF(10f, y - 8f)
        //            );
        //        }

        //        // File sizes
        //        string[] fileSizes =
        //        {
        //    "10 KB",
        //    "100 KB",
        //    "1 MB",
        //    "10 MB"
        //};

        //        float groupWidth = chartWidth / fileSizes.Length;
        //        float barWidth = Math.Min(35f, groupWidth / 4f);

        //        for (int i = 0; i < fileSizes.Length; i++)
        //        {
        //            string size = fileSizes[i];

        //            var aesResult = results.FirstOrDefault(
        //                x => x.Algorithm == "AES" && x.FileSize == size
        //            );

        //            var desResult = results.FirstOrDefault(
        //                x => x.Algorithm == "DES" && x.FileSize == size
        //            );

        //            float centerX = left + groupWidth * (i + 0.5f);

        //            // AES bar
        //            if (aesResult != null)
        //            {
        //                float aesHeight = (float)(
        //                    aesResult.EncryptionTimeMs / maxTime * chartHeight
        //                );

        //                float aesX = centerX - barWidth - 3f;
        //                float aesY = bottom - aesHeight;

        //                g.FillRectangle(
        //                    aesBrush,
        //                    aesX,
        //                    aesY,
        //                    barWidth,
        //                    aesHeight
        //                );

        //                g.DrawString(
        //                    aesResult.EncryptionTimeMs.ToString("0.00"),
        //                    valueFont,
        //                    whiteBrush,
        //                    new PointF(aesX - 5f, aesY - 18f)
        //                );
        //            }

        //            // DES bar
        //            if (desResult != null)
        //            {
        //                float desHeight = (float)(
        //                    desResult.EncryptionTimeMs / maxTime * chartHeight
        //                );

        //                float desX = centerX + 3f;
        //                float desY = bottom - desHeight;

        //                g.FillRectangle(
        //                    desBrush,
        //                    desX,
        //                    desY,
        //                    barWidth,
        //                    desHeight
        //                );

        //                g.DrawString(
        //                    desResult.EncryptionTimeMs.ToString("0.00"),
        //                    valueFont,
        //                    whiteBrush,
        //                    new PointF(desX - 5f, desY - 18f)
        //                );
        //            }

        //            // File size label
        //            SizeF labelSize = g.MeasureString(size, labelFont);

        //            g.DrawString(
        //                size,
        //                labelFont,
        //                whiteBrush,
        //                new PointF(
        //                    centerX - labelSize.Width / 2f,
        //                    bottom + 10f
        //                )
        //            );
        //        }

        //        // Legend
        //        float legendY = chartPanel.Height - 20f;

        //        g.FillRectangle(aesBrush, left, legendY, 12f, 12f);

        //        g.DrawString(
        //            "AES",
        //            labelFont,
        //            whiteBrush,
        //            new PointF(left + 17f, legendY - 1f)
        //        );

        //        g.FillRectangle(
        //            desBrush,
        //            left + 75f,
        //            legendY,
        //            12f,
        //            12f
        //        );

        //        g.DrawString(
        //            "DES",
        //            labelFont,
        //            whiteBrush,
        //            new PointF(left + 92f, legendY - 1f)
        //        );
        //    }


        private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            DrawComparisonChart(
                e.Graphics,
                chartPanel,
                "Encryption Time Comparison (ms)",
                x => x.EncryptionTimeMs
            );
        }

        private void DecryptionChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            DrawComparisonChart(
                e.Graphics,
                decryptionChartPanel,
                "Decryption Time Comparison (ms)",
                x => x.DecryptionTimeMs
            );
        }

        private void DrawComparisonChart(
            Graphics g,
            Panel panel,
            string chartTitle,
            Func<BenchmarkResult, double> getTime)
        {
            if (panel.Width <= 0 || panel.Height <= 0)
                return;

            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            g.Clear(Color.FromArgb(32, 38, 52));

            using Font titleFont = new Font("Arial", 12, FontStyle.Bold);
            using Font labelFont = new Font("Arial", 9);
            using Font valueFont = new Font("Arial", 8, FontStyle.Bold);

            using Brush whiteBrush = new SolidBrush(Color.White);
            using Brush grayBrush = new SolidBrush(Color.LightGray);
            using Brush aesBrush = new SolidBrush(Color.DodgerBlue);
            using Brush desBrush = new SolidBrush(Color.Orange);

            using Pen gridPen = new Pen(Color.FromArgb(65, 75, 95), 1);

            g.DrawString(
                chartTitle,
                titleFont,
                whiteBrush,
                new PointF(20f, 12f)
            );

            if (results == null || results.Count == 0)
            {
                g.DrawString(
                    "Run benchmark to display results.",
                    labelFont,
                    grayBrush,
                    new PointF(20f, 50f)
                );
                return;
            }

            float left = 90f;
            float right = panel.Width - 20f;
            float top = 65f;
            float bottom = panel.Height - 45f;

            float chartWidth = right - left;
            float chartHeight = bottom - top;

            if (chartWidth <= 0 || chartHeight <= 0)
                return;

            double maxTime = results.Max(x => getTime(x));

            if (maxTime <= 0)
                maxTime = 1;

            maxTime *= 1.2;

            // Grid lines
            for (int i = 0; i <= 5; i++)
            {
                float y = bottom - (chartHeight / 5f * i);

                g.DrawLine(gridPen, left, y, right, y);

                double value = maxTime / 5 * i;

                g.DrawString(
                    value.ToString("0.00"),
                    labelFont,
                    grayBrush,
                    new PointF(10f, y - 8f)
                );
            }

            string[] fileSizes =
            {
        "10 KB",
        "100 KB",
        "1 MB",
        "10 MB"
    };

            float groupWidth = chartWidth / fileSizes.Length;
            float barWidth = Math.Min(35f, groupWidth / 4f);

            for (int i = 0; i < fileSizes.Length; i++)
            {
                string size = fileSizes[i];

                var aesResult = results.FirstOrDefault(
                    x => x.Algorithm == "AES" && x.FileSize == size
                );

                var desResult = results.FirstOrDefault(
                    x => x.Algorithm == "DES" && x.FileSize == size
                );

                float centerX = left + groupWidth * (i + 0.5f);

                // AES bar
                if (aesResult != null)
                {
                    double time = getTime(aesResult);

                    float barHeight = (float)(
                        time / maxTime * chartHeight
                    );

                    float barX = centerX - barWidth - 3f;
                    float barY = bottom - barHeight;

                    g.FillRectangle(
                        aesBrush,
                        barX,
                        barY,
                        barWidth,
                        barHeight
                    );

                    g.DrawString(
                        time.ToString("0.00"),
                        valueFont,
                        whiteBrush,
                        new PointF(barX - 5f, barY - 18f)
                    );
                }

                // DES bar
                if (desResult != null)
                {
                    double time = getTime(desResult);

                    float barHeight = (float)(
                        time / maxTime * chartHeight
                    );

                    float barX = centerX + 3f;
                    float barY = bottom - barHeight;

                    g.FillRectangle(
                        desBrush,
                        barX,
                        barY,
                        barWidth,
                        barHeight
                    );

                    g.DrawString(
                        time.ToString("0.00"),
                        valueFont,
                        whiteBrush,
                        new PointF(barX - 5f, barY - 18f)
                    );
                }

                SizeF labelSize = g.MeasureString(size, labelFont);

                g.DrawString(
                    size,
                    labelFont,
                    whiteBrush,
                    new PointF(
                        centerX - labelSize.Width / 2f,
                        bottom + 10f
                    )
                );
            }

            // Legend
            float legendY = panel.Height - 20f;

            g.FillRectangle(aesBrush, left, legendY, 12f, 12f);

            g.DrawString(
                "AES",
                labelFont,
                whiteBrush,
                new PointF(left + 17f, legendY - 1f)
            );

            g.FillRectangle(
                desBrush,
                left + 75f,
                legendY,
                12f,
                12f
            );

            g.DrawString(
                "DES",
                labelFont,
                whiteBrush,
                new PointF(left + 92f, legendY - 1f)
            );
        }




        private void ExportCSV_Click(
            object? sender, EventArgs e)
        {
            try
            {
                using SaveFileDialog dialog = new();

                dialog.Filter = "CSV Files (*.csv)|*.csv";
                dialog.FileName = "DES_AES_Results.csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder csv = new();

                csv.AppendLine(
                    "Algorithm,File Size,Original Bytes," +
                    "Encrypted Bytes,Encryption Time (ms)," +
                    "Decryption Time (ms),Throughput (MB/s),Verified"
                );

                foreach (var r in results)
                {
                    csv.AppendLine(string.Join(",",
                        r.Algorithm,
                        r.FileSize,
                        r.OriginalSizeBytes,
                        r.EncryptedSizeBytes,
                        r.EncryptionTimeMs.ToString(
                            "F4", CultureInfo.InvariantCulture),
                        r.DecryptionTimeMs.ToString(
                            "F4", CultureInfo.InvariantCulture),
                        r.ThroughputMBps.ToString(
                            "F2", CultureInfo.InvariantCulture),
                        r.IsVerified
                    ));
                }

                File.WriteAllText(
                    dialog.FileName,
                    csv.ToString(),
                    Encoding.UTF8
                );

                MessageBox.Show(
                    "Results exported successfully!",
                    "Export",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
