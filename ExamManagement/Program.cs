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

do
{
    // Task 12 - Candidate registration
    string candidateName = ReadCandidateName();

    int locationChoice = ReadLocation();

    string location = GetLocationName(locationChoice);

    TimeZoneInfo candidateZone =
        GetCandidateZone(locationChoice);

    PrintLocalExamTimes(
        examStartUtc,
        examEndUtc,
        candidateZone);

    // Task 13 - Candidate login
    DateTime loginUtc = ReadLocalUtc(
        "Local login time (yyyy-MM-dd HH:mm):",
        candidateZone);

    string loginDecision = GetLoginDecision(
        loginUtc,
        examStartUtc,
        examEndUtc,
        loginOpensUtc,
        loginClosesUtc,
        out bool accepted);

    Console.WriteLine(loginDecision);

    DateTime candidateStartUtc =
        loginUtc < examStartUtc
            ? examStartUtc
            : loginUtc;

    if (accepted)
    {
        int availableMinutes = (int)(
            examEndUtc - candidateStartUtc).TotalMinutes;

        Console.WriteLine(
            "Available exam time: "
            + availableMinutes + " minutes");
    }

    // TASK 18 ADMISSION COUNTERS GO HERE

    // TASKS 14-16 GO HERE

    // TASK 18 DAILY LIST ENTRY GOES HERE

} while (ReadYesNo("Process another candidate? (Y/N):"));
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

// ========================================
// Task 12 - Candidate registration
// ========================================

static string ReadCandidateName()
{
    while (true)
    {
        string input = ReadText("Candidate full name:");

        string? cleanName = NormalizeName(input);

        if (cleanName != null
            && cleanName.Contains(' '))
        {
            return cleanName;
        }

        Console.WriteLine(
            "Invalid name. Enter first and last name, letters only.");
    }
}

static string? NormalizeName(string input)
{
    StringBuilder builder = new StringBuilder();

    bool newWord = true;

    for (int i = 0; i < input.Length; i++)
    {
        char character = input[i];

        if (character == ' ')
        {
            newWord = true;
            continue;
        }

        if (!char.IsLetter(character))
        {
            return null;
        }

        if (newWord && builder.Length > 0)
        {
            builder.Append(' ');
        }

        builder.Append(
            newWord
                ? char.ToUpperInvariant(character)
                : char.ToLowerInvariant(character));

        newWord = false;
    }

    return builder.Length == 0
        ? null
        : builder.ToString();
}

static int ReadLocation()
{
    while (true)
    {
        string input = ReadText(
            "Location (1 Germany, 2 Egypt, 3 UAE, 4 New York):");

        if (int.TryParse(
                input,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out int choice)
            && choice >= 1
            && choice <= 4)
        {
            return choice;
        }

        Console.WriteLine(
            "Invalid location. Enter a number from 1 to 4.");
    }
}

static string GetLocationName(int choice)
{
    return choice switch
    {
        1 => "Germany",
        2 => "Egypt",
        3 => "UAE",
        4 => "New York",
        _ => throw new ArgumentException("Invalid location.")
    };
}

static TimeZoneInfo GetCandidateZone(int choice)
{
    string zoneId = choice switch
    {
        1 => "Europe/Berlin",
        2 => "Africa/Cairo",
        3 => "Asia/Dubai",
        4 => "America/New_York",
        _ => throw new ArgumentException("Invalid location.")
    };

    return TimeZoneInfo.FindSystemTimeZoneById(zoneId);
}

static void PrintLocalExamTimes(
    DateTime examStartUtc,
    DateTime examEndUtc,
    TimeZoneInfo candidateZone)
{
    DateTimeOffset localStart = TimeZoneInfo.ConvertTime(
        new DateTimeOffset(examStartUtc),
        candidateZone);

    DateTimeOffset localEnd = TimeZoneInfo.ConvertTime(
        new DateTimeOffset(examEndUtc),
        candidateZone);

    Console.WriteLine(
        "Local exam start".PadRight(16)
        + ": "
        + localStart.ToString(
            "yyyy-MM-dd HH:mm zzz",
            CultureInfo.InvariantCulture));

    Console.WriteLine(
        "Local exam end".PadRight(16)
        + ": "
        + localEnd.ToString(
            "yyyy-MM-dd HH:mm zzz",
            CultureInfo.InvariantCulture));
}

// ========================================
// Task 13 - Login validation
// ========================================

static DateTime ReadLocalUtc(
    string prompt,
    TimeZoneInfo zone)
{
    while (true)
    {
        string input = ReadText(prompt);

        if (TryLocalDateTime(
                input,
                zone,
                out _,
                out DateTime utcTime))
        {
            return utcTime;
        }
    }
}

static string GetLoginDecision(
    DateTime loginUtc,
    DateTime examStartUtc,
    DateTime examEndUtc,
    DateTime loginOpensUtc,
    DateTime loginClosesUtc,
    out bool accepted)
{
    accepted = false;

    if (loginUtc < loginOpensUtc)
    {
        return "Rejected: too early";
    }

    if (loginUtc > loginClosesUtc
        || loginUtc > examEndUtc)
    {
        return "Rejected: too late";
    }

    accepted = true;

    if (loginUtc < examStartUtc)
    {
        int waitMinutes =
            (int)(examStartUtc - loginUtc).TotalMinutes;

        return "Accepted, wait "
            + waitMinutes + " minutes";
    }

    if (loginUtc == examStartUtc)
    {
        return "Accepted on time";
    }

    int lateMinutes =
        (int)(loginUtc - examStartUtc).TotalMinutes;

    return "Accepted late by "
        + lateMinutes + " minutes";
}


// ========================================
// Shared Y/N input helper
// ========================================

static bool ReadYesNo(string prompt)
{
    while (true)
    {
        string input =
            ReadText(prompt).ToUpperInvariant();

        if (input == "Y")
        {
            return true;
        }

        if (input == "N")
        {
            return false;
        }

        Console.WriteLine("Invalid choice. Enter Y or N.");
    }
}