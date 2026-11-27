namespace YMH219_KeyEventLogger;

/// <summary>
/// Kayıt işini yönetir: kayıt açık mı, hangi olaylar kaydedildi, istatistikler.
/// Arayüzden bağımsızdır; Form sadece bu sınıfı çağırır.
/// </summary>
public class KeyLogger
{
    private readonly List<KeyRecord> _records = new List<KeyRecord>();
    private readonly HashSet<string> _heldKeys = new HashSet<string>();   // Şu an basılı tutulan tuşlar

    /// <summary>Kayıt açık mı? Sadece Start() ve Stop() değiştirebilir.</summary>
    public bool IsRecording { get; private set; }

    /// <summary>Kayıtlar dışarıdan sadece okunabilir.</summary>
    public IReadOnlyList<KeyRecord> Records => _records;

    /// <summary>Toplam tuşa basış sayısı (bırakma olayları sayılmaz).</summary>
    public int TotalKeyPresses => _records.Count(r => r.EventType == KeyEventType.Pressed);

    public void Start()
    {
        _heldKeys.Clear();
        IsRecording = true;
    }

    public void Stop()
    {
        IsRecording = false;
        _heldKeys.Clear();
    }

    public void Clear()
    {
        _records.Clear();
    }

    /// <summary>
    /// Bir klavye olayını kaydeder. Kayıt kapalıysa veya olay tekrarsa null döner,
    /// kaydedildiyse oluşturulan kaydı döndürür.
    /// </summary>
    public KeyRecord? Record(string keyName, KeyEventType eventType)
    {
        if (!IsRecording)
        {
            return null;
        }

        if (eventType == KeyEventType.Pressed)
        {
            // Tuş basılı tutulunca Windows KeyDown olayını tekrar tekrar gönderir.
            // Sadece ilk basışı kaydediyoruz.
            if (!_heldKeys.Add(keyName))
            {
                return null;
            }
        }
        else
        {
            _heldKeys.Remove(keyName);
        }

        KeyRecord record = new KeyRecord(DateTime.Now, keyName, eventType);
        _records.Add(record);
        return record;
    }

    /// <summary>
    /// Pencere aktifliğini kaybedince çağrılır: tuş bırakma olayı başka pencereye gideceği için
    /// "basılı" listesini sıfırlıyoruz, yoksa o tuşun sonraki basışı yok sayılırdı.
    /// </summary>
    public void ResetHeldKeys()
    {
        _heldKeys.Clear();
    }

    /// <summary>En sık basılan tuşları ve basılma sayılarını döndürür.</summary>
    public IReadOnlyList<(string Key, int Count)> GetMostUsedKeys(int top)
    {
        return _records
            .Where(r => r.EventType == KeyEventType.Pressed)
            .GroupBy(r => r.KeyName)
            .Select(g => (Key: g.Key, Count: g.Count()))
            .OrderByDescending(x => x.Count)
            .ThenBy(x => x.Key)
            .Take(top)
            .ToList();
    }
}