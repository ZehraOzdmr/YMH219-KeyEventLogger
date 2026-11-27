namespace YMH219_KeyEventLogger;

/// <summary>
/// Kayıtları .txt dosyasına yazar. Hataları yakalar, program çökmez.
/// </summary>
public static class LogStorage
{
    /// <summary>
    /// Kayıtları dosyaya satır satır yazar. Başarılıysa true döner.
    /// Başarısızsa false döner ve nedeni errorMessage içine yazar.
    /// </summary>
    public static bool TrySave(string filePath, IEnumerable<KeyRecord> records, out string errorMessage)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("# Key Event Logger kaydı - " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));

                foreach (KeyRecord record in records)
                {
                    writer.WriteLine(record.ToString());
                }
            }

            errorMessage = string.Empty;
            return true;
        }
        catch (Exception ex) when (ex is IOException
                                   or UnauthorizedAccessException
                                   or ArgumentException
                                   or NotSupportedException)
        {
            // Yol geçersiz, dosya kilitli, yazma izni yok, disk dolu gibi durumlar
            errorMessage = ex.Message;
            return false;
        }
    }
}