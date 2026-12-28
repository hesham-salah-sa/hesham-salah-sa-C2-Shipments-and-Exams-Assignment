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

    // Task 05 - Calculate dispatch
    DateTime dispatchLocal = CalculateDispatch(
        registrationLocal, origin);

    DateTime dispatchUtc = TimeZoneInfo.ConvertTimeToUtc(
        dispatchLocal, originZone);

    DateTime destinationDispatchLocal =
        TimeZoneInfo.ConvertTimeFromUtc(
            dispatchUtc, destinationZone);

    // Task 06 - Calculate delivery deadline
    DateTime deadlineLocal = CalculateDeadline(
        destinationDispatchLocal, destination, category);

    DateTime deadlineUtc = TimeZoneInfo.ConvertTimeToUtc(
        deadlineLocal, destinationZone);

    // Task 07 - Shipment status and trip time
    DateTime currentUtc = new DateTime(
        2026, 12, 24, 15, 0, 0, DateTimeKind.Utc);

    bool delivered = ReadYesNo("Delivered? (Y/N):");

    DateTime actualDeliveryLocal = default;
    DateTime actualDeliveryUtc = default;

    TimeSpan tripTime = TimeSpan.Zero;

    if (delivered)
    {
        actualDeliveryUtc = ReadActualDelivery(
            destinationZone,
            dispatchUtc,
            currentUtc,
            out actualDeliveryLocal);

        tripTime = actualDeliveryUtc - dispatchUtc;
    }

    string status = GetShipmentStatus(
        delivered,
        currentUtc,
        dispatchUtc,
        deadlineUtc,
        actualDeliveryUtc);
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

// ========================================
// Task 05 - Dispatch calculation
// ========================================

static bool IsWorkingDay(string center, DayOfWeek day)
{
    return center switch
    {
        "Berlin" => day != DayOfWeek.Saturday
                 && day != DayOfWeek.Sunday,

        "Cairo" => day != DayOfWeek.Friday
                && day != DayOfWeek.Saturday,

        "Dubai" => day != DayOfWeek.Sunday,

        _ => false
    };
}

static TimeSpan GetOpeningTime(string center)
{
    return center switch
    {
        "Berlin" => TimeSpan.FromHours(8),
        "Cairo" => TimeSpan.FromHours(9),
        "Dubai" => TimeSpan.FromHours(8),
        _ => throw new ArgumentException("Unknown center.")
    };
}

static TimeSpan GetCutoffTime(string center)
{
    return center switch
    {
        "Berlin" => TimeSpan.FromHours(15),
        "Cairo" => TimeSpan.FromHours(14),
        "Dubai" => TimeSpan.FromHours(16),
        _ => throw new ArgumentException("Unknown center.")
    };
}

static TimeSpan GetClosingTime(string center)
{
    return center switch
    {
        "Berlin" => TimeSpan.FromHours(17),
        "Cairo" => TimeSpan.FromHours(16),
        "Dubai" => TimeSpan.FromHours(18),
        _ => throw new ArgumentException("Unknown center.")
    };
}

static DateTime GetNextWorkingDate(
    DateTime date,
    string center)
{
    DateTime nextDate = date.Date.AddDays(1);

    while (!IsWorkingDay(center, nextDate.DayOfWeek))
    {
        nextDate = nextDate.AddDays(1);
    }

    return nextDate;
}

static DateTime CalculateDispatch(
    DateTime registrationLocal,
    string origin)
{
    TimeSpan opening = GetOpeningTime(origin);
    TimeSpan cutoff = GetCutoffTime(origin);

    if (IsWorkingDay(origin, registrationLocal.DayOfWeek))
    {
        if (registrationLocal.TimeOfDay < opening)
        {
            return registrationLocal.Date.Add(opening);
        }

        if (registrationLocal.TimeOfDay <= cutoff)
        {
            return registrationLocal;
        }
    }

    DateTime nextWorkingDate = GetNextWorkingDate(
        registrationLocal, origin);

    return nextWorkingDate.Add(opening);
}


// ========================================
// Task 06 - Delivery deadline
// ========================================

static int GetRequiredWorkingDays(string category)
{
    return category switch
    {
        "Express" => 1,
        "Standard" => 3,
        "Heavy Cargo" => 5,
        _ => throw new ArgumentException("Unknown category.")
    };
}

static DateTime CalculateDeadline(
    DateTime destinationDispatchLocal,
    string destination,
    string category)
{
    int requiredDays = GetRequiredWorkingDays(category);

    DateTime deadlineDate = destinationDispatchLocal.Date;

    for (int i = 0; i < requiredDays; i++)
    {
        deadlineDate = GetNextWorkingDate(
            deadlineDate, destination);
    }

    return deadlineDate.Add(GetClosingTime(destination));
}


// ========================================
// Task 07 - Delivery validation and status
// ========================================

static DateTime ReadActualDelivery(
    TimeZoneInfo destinationZone,
    DateTime dispatchUtc,
    DateTime currentUtc,
    out DateTime deliveryLocal)
{
    while (true)
    {
        string input = ReadText(
            "Actual delivery (yyyy-MM-dd HH:mm):");

        if (!TryLocalDateTime(
                input,
                destinationZone,
                out deliveryLocal,
                out DateTime deliveryUtc))
        {
            continue;
        }

        if (deliveryUtc < dispatchUtc
            || deliveryUtc > currentUtc)
        {
            Console.WriteLine(
                "Delivery time is not possible.");

            continue;
        }

        return deliveryUtc;
    }
}

static string GetShipmentStatus(
    bool delivered,
    DateTime currentUtc,
    DateTime dispatchUtc,
    DateTime deadlineUtc,
    DateTime actualDeliveryUtc)
{
    if (delivered)
    {
        return actualDeliveryUtc <= deadlineUtc
            ? "Delivered on Time"
            : "Delivered Late";
    }

    if (currentUtc < dispatchUtc)
    {
        return "Scheduled";
    }

    if (currentUtc <= deadlineUtc)
    {
        return "In Transit";
    }

    return "Overdue";
}