namespace YMH219_KeyEventLogger
{
    public partial class Form1 : Form
    {
        // Kayıt kurallarını yöneten sınıf; Form sadece onu çağırır
        private readonly KeyLogger _logger = new KeyLogger();

        public Form1()
        {
            InitializeComponent();

            // Olayları (events) kodla bağlıyoruz
            btnStart.Click += btnStart_Click;
            btnStop.Click += btnStop_Click;
            btnClear.Click += btnClear_Click;
            btnSave.Click += btnSave_Click;

            KeyDown += Form1_KeyDown;          // Tuşa basılınca
            KeyUp += Form1_KeyUp;              // Tuş bırakılınca
            Deactivate += Form1_Deactivate;    // Pencere arka plana geçince

            UpdateRecordingState();
            UpdateStats();                     // YENİ (Adım 7)
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // ---------- Klavye olayları ----------
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            AddRecord(e.KeyCode, KeyEventType.Pressed);
        }

        private void Form1_KeyUp(object? sender, KeyEventArgs e)
        {
            AddRecord(e.KeyCode, KeyEventType.Released);
        }

        /// <summary>Olayı KeyLogger'a verir; kaydedildiyse listeye ekler.</summary>
        private void AddRecord(Keys key, KeyEventType type)
        {
            KeyRecord? record = _logger.Record(GetKeyName(key), type);
            if (record == null)
            {
                return;   // Kayıt kapalı veya tuş tekrarı: bir şey yapma
            }

            lstRecords.Items.Add(record);
            lstRecords.TopIndex = lstRecords.Items.Count - 1;   // Listeyi en son kayda kaydır
            UpdateStats();                                      // YENİ (Adım 7)
        }

        /// <summary>D1, D2 gibi adları "1", "2" olarak okunur yapar.</summary>
        private static string GetKeyName(Keys key)
        {
            if (key >= Keys.D0 && key <= Keys.D9)
            {
                return ((int)key - (int)Keys.D0).ToString();
            }

            return key.ToString();
        }

        private void Form1_Deactivate(object? sender, EventArgs e)
        {
            // Başka pencereye geçildi: tuş bırakma olayını biz göremeyiz, bu yüzden sıfırla
            _logger.ResetHeldKeys();
        }

        // ---------- Butonlar ----------
        private void btnStart_Click(object? sender, EventArgs e)
        {
            _logger.Start();
            UpdateRecordingState();
            txtTest.Focus();   // Hemen yazmaya başlanabilsin
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            _logger.Stop();
            UpdateRecordingState();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            _logger.Clear();
            lstRecords.Items.Clear();
            UpdateStats();   // YENİ (Adım 7)
        }

        // Kayıtları kullanıcının seçtiği .txt dosyasına yazar
        private void btnSave_Click(object? sender, EventArgs e)
        {
            if (_logger.Records.Count == 0)
            {
                MessageBox.Show("Kaydedilecek kayıt yok. Önce Başlat'a basıp tuşlara bas.",
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using SaveFileDialog dialog = new SaveFileDialog
            {
                Title = "Kayıtları .txt olarak kaydet",
                Filter = "Metin dosyası (*.txt)|*.txt",
                DefaultExt = "txt",
                FileName = $"keylog_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;   // Kullanıcı vazgeçti
            }

            if (LogStorage.TrySave(dialog.FileName, _logger.Records, out string error))
            {
                MessageBox.Show($"{_logger.Records.Count} kayıt dosyaya yazıldı:\n{dialog.FileName}",
                    "Kaydedildi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Dosya kaydedilemedi:\n{error}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Kayıt durumu göstergesi ----------
        private void UpdateRecordingState()
        {
            bool recording = _logger.IsRecording;

            lblStatus.Text = recording ? "● KAYIT AÇIK" : "KAYIT KAPALI";
            lblStatus.BackColor = recording ? Color.Firebrick : Color.Gray;

            btnStart.Enabled = !recording;   // Kayıt açıkken Başlat pasif
            btnStop.Enabled = recording;     // Kayıt kapalıyken Durdur pasif
        }

        // YENİ (Adım 7): İstatistik kutusunu günceller
        private void UpdateStats()
        {
            System.Text.StringBuilder text = new System.Text.StringBuilder();
            text.AppendLine("İSTATİSTİK");
            text.AppendLine();
            text.AppendLine($"Toplam tuş sayısı: {_logger.TotalKeyPresses}");
            text.AppendLine();
            text.AppendLine("En sık kullanılan tuşlar:");

            var topKeys = _logger.GetMostUsedKeys(5);
            if (topKeys.Count == 0)
            {
                text.AppendLine("(henüz kayıt yok)");
            }
            else
            {
                for (int i = 0; i < topKeys.Count; i++)
                {
                    text.AppendLine($"{i + 1}. {topKeys[i].Key}  -  {topKeys[i].Count}");
                }
            }

            lblStats.Text = text.ToString();
        }
    }
}