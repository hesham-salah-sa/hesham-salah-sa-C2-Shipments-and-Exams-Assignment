using System;
using System.Globalization;
using System.Text;

// ========================================
// Task 10 - Exam configuration
// ========================================

TimeZoneInfo germanyZone =
    TimeZoneInfo.FindSystemTimeZoneById("Europe/Berlin");

string examTitle = ReadExamTitle();

DateTime examStartUtc = ReadExamStart(germanyZone);

int durationMinutes = ReadDuration();

DateTime examEndUtc =
    examStartUtc.AddMinutes(durationMinutes);

DateTime loginOpensUtc =
    examStartUtc.AddMinutes(-30);

DateTime loginClosesUtc =
    examStartUtc.AddMinutes(15);

DateTime germanyStart =
    TimeZoneInfo.ConvertTimeFromUtc(
        examStartUtc, germanyZone);

DateTime germanyEnd =
    TimeZoneInfo.ConvertTimeFromUtc(
        examEndUtc, germanyZone);

StringBuilder examInfo = new StringBuilder();

AppendField(examInfo, "Exam", examTitle, 13);

AppendField(examInfo, "Germany",
    FormatDateTime(germanyStart)
    + " to "
    + FormatDateTime(germanyEnd), 13);

AppendField(examInfo, "UTC",
    FormatDateTime(examStartUtc)
    + " to "
    + FormatDateTime(examEndUtc), 13);

AppendField(examInfo, "Login opens",
    FormatDateTime(loginOpensUtc) + " UTC", 13);

AppendField(examInfo, "Login closes",
    FormatDateTime(loginClosesUtc) + " UTC", 13);

Console.WriteLine(examInfo.ToString());

// Task 11 - Answer key
string answerKey = ReadAnswerKey();

int questionCount = answerKey.Length;

// DAILY CANDIDATE COUNTERS GO HERE

// CANDIDATE LOOP GOES HERE

// DAILY CANDIDATE SUMMARY GOES HERE


// ========================================
// Task 10 - Exam configuration functions
// ========================================

static string ReadExamTitle()
{
    while (true)
    {
        string title = ReadText("Exam title:");

        if (title.Length > 0)
        {
            return title;
        }

        Console.WriteLine("Title cannot be empty.");
    }
}

static DateTime ReadExamStart(TimeZoneInfo germanyZone)
{
    while (true)
    {
        string date = ReadText(
            "Exam date in Germany (yyyy-MM-dd):");

        string time = ReadText(
            "Exam time in Germany (HH:mm):");

        if (TryLocalDateTime(
                date + " " + time,
                germanyZone,
                out DateTime localTime,
                out DateTime utcTime))
        {
            // Leave room for the certificate's
            // two-year validity period.
            if (localTime.Year > 9997
                || (localTime.Year == 9997
                    && localTime.Month == 12
                    && localTime.Day == 31))
            {
                Console.WriteLine("Invalid date or time.");
                continue;
            }

            return utcTime;
        }
    }
}

static int ReadDuration()
{
    while (true)
    {
        string input = ReadText(
            "Duration in minutes (1-480):");

        if (int.TryParse(
                input,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int duration)
            && duration >= 1
            && duration <= 480)
        {
            return duration;
        }

        Console.WriteLine("Invalid duration.");
    }
}


// ========================================
// Task 11 - Answer key
// ========================================

static string ReadAnswerKey()
{
    while (true)
    {
        string key = ReadText("Answer key:")
            .Replace(" ", "")
            .ToUpperInvariant();

        bool valid = key.Length > 0;

        for (int i = 0; i < key.Length; i++)
        {
            if (key[i] < 'A' || key[i] > 'D')
            {
                valid = false;
                break;
            }
        }

        if (valid)
        {
            return key;
        }

        Console.WriteLine(
            "Invalid answer key. Use the letters A to D only.");
    }
}


// ========================================
// Shared input and date helpers
// ========================================

static string ReadText(string prompt)
{
    Console.WriteLine(prompt);

    string? input = Console.ReadLine();

    if (input == null)
    {
        Environment.Exit(0);
    }

    return (input ?? "").Trim();
}

static bool TryLocalDateTime(
    string input,
    TimeZoneInfo zone,
    out DateTime localTime,
    out DateTime utcTime)
{
    utcTime = default;

    if (!DateTime.TryParseExact(
            input,
            "yyyy-MM-dd HH:mm",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out localTime)
        || localTime.Year < 2
        || localTime.Year > 9998)
    {
        Console.WriteLine("Invalid date or time.");
        return false;
    }

    localTime = DateTime.SpecifyKind(
        localTime, DateTimeKind.Unspecified);

    if (zone.IsInvalidTime(localTime))
    {
        Console.WriteLine(
            "This time does not exist. Enter another time.");

        return false;
    }

    if (zone.IsAmbiguousTime(localTime))
    {
        Console.WriteLine(
            "This time happens twice. Enter another time.");

        return false;
    }

    utcTime = TimeZoneInfo.ConvertTimeToUtc(
        localTime, zone);

    return true;
}

static string FormatDateTime(DateTime dateTime)
{
    return dateTime.ToString(
        "yyyy-MM-dd HH:mm",
        CultureInfo.InvariantCulture);
}

static void AppendField(
    StringBuilder builder,
    string label,
    string value,
    int width)
{
    builder
        .Append(label.PadRight(width))
        .Append(" : ")
        .AppendLine(value);
}