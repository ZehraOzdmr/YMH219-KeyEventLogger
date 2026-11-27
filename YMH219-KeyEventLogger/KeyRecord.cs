namespace YMH219_KeyEventLogger;

/// <summary>Olay türü: tuşa basıldı mı, tuş bırakıldı mı?</summary>
public enum KeyEventType
{
    Pressed,    // KeyDown olayı: tuşa basıldı
    Released    // KeyUp olayı: tuş bırakıldı
}

/// <summary>
/// Bir klavye olayının kaydı: ne zaman, hangi tuş, basıldı mı bırakıldı mı.
/// </summary>
public class KeyRecord
{
    public DateTime Time { get; }
    public string KeyName { get; }
    public KeyEventType EventType { get; }

    public KeyRecord(DateTime time, string keyName, KeyEventType eventType)
    {
        Time = time;
        KeyName = keyName;
        EventType = eventType;
    }

    /// <summary>Listede ve dosyada görünecek tek satırlık metin.</summary>
    public override string ToString()
    {
        string action = EventType == KeyEventType.Pressed ? "Basıldı  " : "Bırakıldı";
        return $"{Time:dd.MM.yyyy HH:mm:ss.fff}  |  {action}  |  {KeyName}";
    }
}