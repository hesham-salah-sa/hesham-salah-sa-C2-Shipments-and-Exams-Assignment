using System;
using System.Globalization;
using System.Text;

// DAILY COUNTERS GO HERE

do
{
    // Task 01 - Shipment reference
    string reference = ReadReference();

    // Task 02 - Customer name
    string customerName = ReadCustomerName();

    // Task 03 - Route and category
    string origin = ReadCenter("Origin:");
    string destination = ReadCenter("Destination:", origin);
    string category = ReadCategory();

    TimeZoneInfo originZone = GetCenterZone(origin);
    TimeZoneInfo destinationZone = GetCenterZone(destination);

    // Task 04 - Registration date and time
    DateTime registrationLocal = ReadRegistration(originZone);

    // TASKS 05-07 GO HERE

    // TASKS 08-09 GO HERE

} while (ReadYesNo("Process another shipment? (Y/N):"));

// DAILY SUMMARY GOES HERE


// ========================================
// Task 01 - Shipment reference
// ========================================

static string ReadReference()
{
    while (true)
    {
        string reference = ReadText("Shipment reference:")
            .ToUpperInvariant();

        bool isValid = reference.Length == 7
            && reference.StartsWith("SH-", StringComparison.Ordinal);

        if (isValid)
        {
            for (int i = 3; i < reference.Length; i++)
            {
                if (reference[i] < '0' || reference[i] > '9')
                {
                    isValid = false;
                    break;
                }
            }
        }

        if (isValid)
        {
            return reference;
        }

        Console.WriteLine(
            "Invalid reference. Use SH- and 4 digits.");
    }
}


// ========================================
// Task 02 - Customer name
// ========================================

static string ReadCustomerName()
{
    while (true)
    {
        string input = ReadText("Customer name:");
        string? cleanName = NormalizeName(input);

        if (cleanName != null)
        {
            return cleanName;
        }

        Console.WriteLine(
            "Invalid name. Use letters and spaces only.");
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


// ========================================
// Task 03 - Route and category
// ========================================

static string ReadCenter(
    string prompt,
    string excludedCenter = "")
{
    while (true)
    {
        string input = ReadText(prompt).ToLowerInvariant();

        string center = input switch
        {
            "berlin" => "Berlin",
            "cairo" => "Cairo",
            "dubai" => "Dubai",
            _ => ""
        };

        if (center == "")
        {
            Console.WriteLine(
                "Unknown center. Enter Berlin, Cairo or Dubai.");

            continue;
        }

        if (center == excludedCenter)
        {
            Console.WriteLine(
                "Destination must be different from origin.");

            continue;
        }

        return center;
    }
}

static string ReadCategory()
{
    while (true)
    {
        string input = ReadText(
            "Category (Express / Standard / Heavy Cargo):")
            .ToLowerInvariant();

        string category = input switch
        {
            "express" => "Express",
            "standard" => "Standard",
            "heavy cargo" => "Heavy Cargo",
            _ => ""
        };

        if (category != "")
        {
            return category;
        }

        Console.WriteLine("Unknown category.");
    }
}

static TimeZoneInfo GetCenterZone(string center)
{
    string zoneId = center switch
    {
        "Berlin" => "Europe/Berlin",
        "Cairo" => "Africa/Cairo",
        "Dubai" => "Asia/Dubai",
        _ => throw new ArgumentException("Unknown center.")
    };

    return TimeZoneInfo.FindSystemTimeZoneById(zoneId);
}


// ========================================
// Task 04 - Registration time
// ========================================

static DateTime ReadRegistration(TimeZoneInfo originZone)
{
    while (true)
    {
        string date = ReadText(
            "Registration date (yyyy-MM-dd):");

        string time = ReadText(
            "Registration time (HH:mm):");

        if (TryLocalDateTime(
                date + " " + time,
                originZone,
                out DateTime localTime,
                out _))
        {
            return localTime;
        }
    }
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


// ========================================
// Shared input helpers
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

static bool ReadYesNo(string prompt)
{
    while (true)
    {
        string input = ReadText(prompt).ToUpperInvariant();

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