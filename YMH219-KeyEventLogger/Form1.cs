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

            KeyDown += Form1_KeyDown;          // Tuşa basılınca
            KeyUp += Form1_KeyUp;              // Tuş bırakılınca
            Deactivate += Form1_Deactivate;    // Pencere arka plana geçince

            UpdateRecordingState();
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
    }
}