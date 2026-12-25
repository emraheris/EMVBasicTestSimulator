namespace EMVBasicTestSimulator;

public class MainForm : Form
{
    private readonly DataGridView _grid = new();
    private readonly Label _summary = new();
    private readonly List<TestScenario> _scenarios = new();

    private readonly Color _background = Color.FromArgb(30, 32, 38);
    private readonly Color _panel = Color.FromArgb(42, 45, 53);
    private readonly Color _text = Color.FromArgb(235, 237, 242);
    private readonly Color _accent = Color.FromArgb(45, 140, 220);

    public MainForm()
    {
        Text = "EMV POS Test Simulator";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1000, 620);
        MinimumSize = new Size(850, 500);
        BackColor = _background;
        ForeColor = _text;
        Font = new Font("Segoe UI", 10);

        CreateScenarios();
        BuildInterface();
        RefreshGrid();
    }

    private void CreateScenarios()
    {
        _scenarios.AddRange(new[]
        {
            new TestScenario
            {
                TestId = "EMV-001",
                Scenario = "Kartın okunması",
                ExpectedResult = "Kart bilgisi okunmalı"
            },
            new TestScenario
            {
                TestId = "EMV-002",
                Scenario = "Onaylanan işlem",
                ExpectedResult = "İşlem onaylanmalı"
            },
            new TestScenario
            {
                TestId = "EMV-003",
                Scenario = "Reddedilen işlem",
                ExpectedResult = "İşlem reddedilmeli"
            },
            new TestScenario
            {
                TestId = "EMV-004",
                Scenario = "Yetersiz bakiye",
                ExpectedResult = "Yetersiz bakiye mesajı gösterilmeli"
            },
            new TestScenario
            {
                TestId = "EMV-005",
                Scenario = "İşlem iptali",
                ExpectedResult = "İşlem iptal edilmeli"
            }
        });
    }

    private void BuildInterface()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 86,
            BackColor = _panel,
            Padding = new Padding(22, 14, 22, 10)
        };

        var title = new Label
        {
            Text = "EMV POS Test Simulator",
            AutoSize = true,
            Font = new Font("Segoe UI Semibold", 19, FontStyle.Bold),
            ForeColor = _text,
            Location = new Point(20, 10)
        };

        var subtitle = new Label
        {
            Text = "Temel seviye işlem senaryoları ve test sonuçları",
            AutoSize = true,
            ForeColor = Color.Silver,
            Location = new Point(22, 49)
        };

        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        Controls.Add(header);

        var buttonPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 66,
            Padding = new Padding(18, 13, 10, 8),
            BackColor = _background,
            WrapContents = false
        };

        buttonPanel.Controls.Add(CreateButton("Tüm Testleri Çalıştır", RunAllTests, 180));
        buttonPanel.Controls.Add(CreateButton("Seçili Testi Çalıştır", RunSelectedTest, 180));
        buttonPanel.Controls.Add(CreateButton("Sonuçları Sıfırla", ResetTests, 145));
        buttonPanel.Controls.Add(CreateButton("Raporu Kaydet", SaveReport, 135));
        Controls.Add(buttonPanel);

        _grid.Dock = DockStyle.Fill;
        _grid.BackgroundColor = _panel;
        _grid.BorderStyle = BorderStyle.None;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.ReadOnly = true;
        _grid.MultiSelect = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _grid.RowHeadersVisible = false;
        _grid.EnableHeadersVisualStyles = false;
        _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 59, 69);
        _grid.ColumnHeadersDefaultCellStyle.ForeColor = _text;
        _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold);
        _grid.DefaultCellStyle.BackColor = _panel;
        _grid.DefaultCellStyle.ForeColor = _text;
        _grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(65, 90, 120);
        _grid.DefaultCellStyle.SelectionForeColor = Color.White;
        _grid.RowTemplate.Height = 34;

        _grid.Columns.Add("TestId", "Test ID");
        _grid.Columns.Add("Scenario", "Test Senaryosu");
        _grid.Columns.Add("ExpectedResult", "Beklenen Sonuç");
        _grid.Columns.Add("ActualResult", "Gerçekleşen Sonuç");
        _grid.Columns.Add("Status", "Durum");

        Controls.Add(_grid);

        var footer = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            BackColor = _panel,
            Padding = new Padding(18, 12, 18, 8)
        };

        _summary.Dock = DockStyle.Fill;
        _summary.ForeColor = _text;
        _summary.TextAlign = ContentAlignment.MiddleLeft;
        footer.Controls.Add(_summary);
        Controls.Add(footer);

        header.BringToFront();
        buttonPanel.BringToFront();
        footer.BringToFront();
    }

    private Button CreateButton(string caption, Action action, int width)
    {
        var button = new Button
        {
            Text = caption,
            Width = width,
            Height = 38,
            FlatStyle = FlatStyle.Flat,
            BackColor = _accent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI Semibold", 9, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Margin = new Padding(0, 0, 10, 0)
        };

        button.FlatAppearance.BorderSize = 0;
        button.Click += (_, _) => action();
        return button;
    }

    private void RunAllTests()
    {
        foreach (var scenario in _scenarios)
            ExecuteScenario(scenario);

        RefreshGrid();
    }

    private void RunSelectedTest()
    {
        if (_grid.CurrentRow == null)
        {
            MessageBox.Show("Lütfen çalıştırmak için bir test seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var testId = _grid.CurrentRow.Cells["TestId"].Value?.ToString();
        var scenario = _scenarios.FirstOrDefault(x => x.TestId == testId);

        if (scenario != null)
        {
            ExecuteScenario(scenario);
            RefreshGrid();
        }
    }

    // Bu örnekte gerçek POS bağlantısı yoktur; sonuçlar eğitim amacıyla simüle edilir.
    private static void ExecuteScenario(TestScenario scenario)
    {
        scenario.ActualResult = scenario.ExpectedResult;
        scenario.Status = "PASS";
    }

    private void ResetTests()
    {
        foreach (var scenario in _scenarios)
        {
            scenario.ActualResult = "";
            scenario.Status = "Bekliyor";
        }

        RefreshGrid();
    }

    private void RefreshGrid()
    {
        _grid.Rows.Clear();

        foreach (var scenario in _scenarios)
        {
            var rowIndex = _grid.Rows.Add(
                scenario.TestId,
                scenario.Scenario,
                scenario.ExpectedResult,
                scenario.ActualResult,
                scenario.Status);

            var row = _grid.Rows[rowIndex];
            if (scenario.Status == "PASS")
                row.Cells["Status"].Style.ForeColor = Color.LightGreen;
            else if (scenario.Status == "FAIL")
                row.Cells["Status"].Style.ForeColor = Color.Salmon;
            else
                row.Cells["Status"].Style.ForeColor = Color.Khaki;
        }

        int passed = _scenarios.Count(x => x.Status == "PASS");
        int failed = _scenarios.Count(x => x.Status == "FAIL");
        int pending = _scenarios.Count(x => x.Status == "Bekliyor");

        _summary.Text = $"Toplam: {_scenarios.Count}    |    PASS: {passed}    |    FAIL: {failed}    |    Bekliyor: {pending}";
    }

    private void SaveReport()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Test Raporunu Kaydet",
            Filter = "Metin Dosyası (*.txt)|*.txt",
            FileName = $"EMV_Test_Report_{DateTime.Now:yyyyMMdd_HHmm}.txt"
        };

        if (dialog.ShowDialog() != DialogResult.OK)
            return;

        var lines = new List<string>
        {
            "EMV POS TEST RAPORU",
            $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm:ss}",
            new string('-', 55),
            ""
        };

        foreach (var scenario in _scenarios)
        {
            lines.Add($"Test ID: {scenario.TestId}");
            lines.Add($"Senaryo: {scenario.Scenario}");
            lines.Add($"Beklenen: {scenario.ExpectedResult}");
            lines.Add($"Gerçekleşen: {(string.IsNullOrWhiteSpace(scenario.ActualResult) ? "Henüz çalıştırılmadı" : scenario.ActualResult)}");
            lines.Add($"Durum: {scenario.Status}");
            lines.Add("");
        }

        lines.Add(new string('-', 55));
        lines.Add($"Toplam: {_scenarios.Count}");
        lines.Add($"PASS: {_scenarios.Count(x => x.Status == "PASS")}");
        lines.Add($"FAIL: {_scenarios.Count(x => x.Status == "FAIL")}");
        lines.Add($"Bekliyor: {_scenarios.Count(x => x.Status == "Bekliyor")}");

        File.WriteAllLines(dialog.FileName, lines);
        MessageBox.Show("Test raporu başarıyla kaydedildi.", "Rapor",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
