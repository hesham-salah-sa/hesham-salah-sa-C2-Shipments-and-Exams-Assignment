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

// Task 18 - Daily candidate statistics

StringBuilder candidateList = new StringBuilder();

int candidateCount = 0;

int acceptedCount = 0;
int rejectedCount = 0;

int passedCount = 0;
int failedCount = 0;

int invalidSubmissionCount = 0;
int scoredCount = 0;

double totalScore = 0;
double highestScore = 0;

// Task 17 - Certificate counter
int certificateCounter = 0;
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

    // Task 18 - Count candidate admission

    candidateCount++;

    if (accepted)
    {
        acceptedCount++;
    }
    else
    {
        rejectedCount++;
    }
    string candidateOutcome = loginDecision;

    if (accepted)
    {
        // Task 14 - Submission validation
        DateTime submissionUtc = ReadLocalUtc(
            "Local submission time (yyyy-MM-dd HH:mm):",
            candidateZone);

        if (submissionUtc < candidateStartUtc
            || submissionUtc > examEndUtc)
        {
            candidateOutcome =
                "Submission rejected: outside the allowed time";

            Console.WriteLine(candidateOutcome);

            invalidSubmissionCount++;
        }
        else
        {
            string answers = ReadAnswers(questionCount);

            // Task 15 - Marking answers
            int correctAnswers = MarkAnswers(
                answerKey,
                answers,
                out string marking);

            double score =
                correctAnswers * 100.0 / questionCount;

            string grade = GetGrade(score);

            int usedMinutes = (int)(
                submissionUtc - candidateStartUtc)
                .TotalMinutes;

            // Task 16 - Exam result
            PrintExamResult(
                candidateName,
                examTitle,
                location,
                usedMinutes,
                answerKey,
                answers,
                marking,
                correctAnswers,
                questionCount,
                score,
                grade);

            candidateOutcome =
                grade + " " + FormatScore(score);

            // Task 18 - Record valid scores

            scoredCount++;

            totalScore += score;

            if (score > highestScore)
            {
                highestScore = score;
            }

            if (score >= 60)
            {
                passedCount++;

                // Task 17 - Certificate
                certificateCounter++;

                PrintCertificate(
                    candidateName,
                    examTitle,
                    grade,
                    submissionUtc,
                    germanyZone,
                    certificateCounter);
            }
            else
            {
                failedCount++;
            }
        }
    }
    // Task 18 - Add candidate to daily list

    candidateList
        .Append(candidateCount)
        .Append(". ")
        .Append(candidateName)
        .Append(" | ")
        .Append(location)
        .Append(" | ")
        .AppendLine(candidateOutcome);
} while (ReadYesNo("Process another candidate? (Y/N):"));
// Task 18 - End-of-day candidate summary

candidateList.Insert(
    0,
    "CANDIDATES TODAY: "
    + candidateCount
    + Environment.NewLine);

candidateList.AppendLine();

AppendField(candidateList, "Accepted",
    acceptedCount.ToString(), 19);

AppendField(candidateList, "Rejected",
    rejectedCount.ToString(), 19);

AppendField(candidateList, "Passed",
    passedCount.ToString(), 19);

AppendField(candidateList, "Failed",
    failedCount.ToString(), 19);

AppendField(candidateList, "Invalid submission",
    invalidSubmissionCount.ToString(), 19);

string averageText = scoredCount == 0
    ? "N/A"
    : FormatScore(totalScore / scoredCount);

string highestText = scoredCount == 0
    ? "N/A"
    : FormatScore(highestScore);

AppendField(candidateList, "Average score",
    averageText, 19);

AppendField(candidateList, "Highest score",
    highestText, 19);

Console.WriteLine(candidateList.ToString());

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

// ========================================
// Task 14 - Answer validation
// ========================================

static string ReadAnswers(int questionCount)
{
    while (true)
    {
        string answers = ReadText(
            "Answers (A-D, - for blank):")
            .Replace(" ", "")
            .ToUpperInvariant();

        bool valid = answers.Length == questionCount;

        if (valid)
        {
            for (int i = 0; i < answers.Length; i++)
            {
                char answer = answers[i];

                bool isAllowed =
                    (answer >= 'A' && answer <= 'D')
                    || answer == '-';

                if (!isAllowed)
                {
                    valid = false;
                    break;
                }
            }
        }

        if (valid)
        {
            return answers;
        }

        Console.WriteLine(
            "Invalid answers. Use A to D, or - for a blank.");
    }
}

// ========================================
// Task 15 - Mark answers and calculate grade
// ========================================

static int MarkAnswers(
    string answerKey,
    string answers,
    out string marking)
{
    StringBuilder markingBuilder = new StringBuilder();

    int correctCount = 0;

    for (int i = 0; i < answerKey.Length; i++)
    {
        if (answers[i] == '-')
        {
            markingBuilder.Append('-');
        }
        else if (answers[i] == answerKey[i])
        {
            markingBuilder.Append('+');
            correctCount++;
        }
        else
        {
            markingBuilder.Append('x');
        }
    }

    marking = markingBuilder.ToString();

    return correctCount;
}

static string GetGrade(double score)
{
    if (score >= 90)
    {
        return "Excellent";
    }

    if (score >= 80)
    {
        return "Very Good";
    }

    if (score >= 70)
    {
        return "Good";
    }

    if (score >= 60)
    {
        return "Pass";
    }

    return "Fail";
}

static string FormatScore(double score)
{
    return score.ToString(
        "F2",
        CultureInfo.InvariantCulture) + "%";
}

// ========================================
// Task 16 - Exam result report
// ========================================

static void PrintExamResult(
    string candidateName,
    string examTitle,
    string location,
    int usedMinutes,
    string answerKey,
    string answers,
    string marking,
    int correctAnswers,
    int questionCount,
    double score,
    string grade)
{
    StringBuilder result = new StringBuilder();

    string separator = new string('=', 40);

    result.AppendLine(separator);

    string title = "EXAM RESULT";

    result.AppendLine(
        title.PadLeft((40 + title.Length) / 2));

    result.AppendLine(separator);

    const int width = 14;

    AppendField(result, "Candidate",
        candidateName, width);

    AppendField(result, "Exam",
        examTitle, width);

    AppendField(result, "Location",
        location, width);

    AppendField(result, "Used time",
        usedMinutes + " minutes", width);

    result.AppendLine();

    AppendField(result, "Answer key",
        answerKey, width);

    AppendField(result, "Your answers",
        answers, width);

    AppendField(result, "Marking",
        marking, width);

    AppendField(result, "Correct",
        correctAnswers + " of " + questionCount, width);

    AppendField(result, "Score",
        FormatScore(score), width);

    AppendField(result, "Grade",
        grade, width);

    result.AppendLine(separator);

    Console.WriteLine(result.ToString());
}

// ========================================
// Task 17 - Candidate certificate
// ========================================

static void PrintCertificate(
    string candidateName,
    string examTitle,
    string grade,
    DateTime submissionUtc,
    TimeZoneInfo germanyZone,
    int certificateCounter)
{
    DateTime submissionGermany =
        TimeZoneInfo.ConvertTimeFromUtc(
            submissionUtc, germanyZone);

    DateTime certificateDate = submissionGermany.Date;

    DateTime expiryDate = certificateDate.AddYears(2);

    char firstInitial =
        char.ToUpperInvariant(candidateName[0]);

    int lastNameStart =
        candidateName.LastIndexOf(' ') + 1;

    char lastInitial =
        char.ToUpperInvariant(
            candidateName[lastNameStart]);

    string certificateNumber =
        "CERT-"
        + certificateDate.ToString(
            "yyyyMMdd",
            CultureInfo.InvariantCulture)
        + "-"
        + firstInitial
        + lastInitial
        + "-"
        + certificateCounter.ToString(
            "D4",
            CultureInfo.InvariantCulture);

    StringBuilder certificate = new StringBuilder();

    certificate.AppendLine("Certificate {NUMBER}");

    certificate.AppendLine(
        "This certifies that {NAME} passed {EXAM}");

    certificate.AppendLine(
        "with grade {GRADE} on {DATE}. Valid until {EXPIRY}.");

    certificate.Replace(
        "{NUMBER}", certificateNumber);

    certificate.Replace(
        "{NAME}", candidateName);

    certificate.Replace(
        "{GRADE}", grade);

    certificate.Replace(
        "{DATE}",
        certificateDate.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture));

    certificate.Replace(
        "{EXPIRY}",
        expiryDate.ToString(
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture));

    certificate.Replace("{EXAM}", examTitle);

    Console.WriteLine(certificate.ToString());
}