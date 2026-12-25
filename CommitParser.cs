static class CommitParser
{
    // Условие: README.md, пункт 1.
    public static Commit? ParseLine(string line)
    {
      if (string.IsNullOrWhiteSpace(line))
            return null;

        // Ограничиваем разбиение 3 частями, чтобы символы '|' внутри сообщения сохранялись
        string[] parts = line.Split('|', 3);
        if (parts.Length < 3)
            return null;

        string author = parts[0].Trim();
        string dateTimePart = parts[1].Trim();
        string message = parts[2];

        if (string.IsNullOrEmpty(author) || string.IsNullOrEmpty(dateTimePart))
        return null;

        string[] dtParts = dateTimePart.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (dtParts.Length < 2)
            return null;

        string date = dtParts[0].Trim();
        string timePart = dtParts[1].Trim();

        string[] timeParts = timePart.Split(':');
        if (timeParts.Length < 2)
            return null;

        if (!int.TryParse(timeParts[0], out int hour) || hour < 0 || hour > 23)
            return null;

        if (!int.TryParse(timeParts[1], out int minute) || minute < 0 || minute > 59)
            return null;

        return new Commit(author, date, hour, message);
    }
}
