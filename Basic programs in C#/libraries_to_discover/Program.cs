using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata;
using System.Security.Cryptography.X509Certificates;

NOTES FOR C#:

====== C# AVAILABLE LIBARIES ======

1. System

   - the core namespace that contains the most fundamental classes, value types, and base functionality for .NET programs.
 Includes the following:
 + Basic Data Types
    a. Boolean  - Represents a true or false value.
    b. Byte     - Represents an 8-bit unsigned integer.
    c. SByte    - Represents an 8-bit signed integer.
    d. Char     - Represents a single 16-bit Unicode character.
    e. Decimal  - Represents a 128-bit precise decimal value with 28-29 significant digits.       
    f. Double   - Represents a double-precision 64-bit floating point.
    g. Single   - Represents a single-precision 32-bit floating point.
    h. Int32    - Represents a 32-bit signed integer.
    i. UInt32   - Represents a 32-bit unsigned integer.
    j. Int16    - Represents a 16-bit signed integer.
    k. UInt16   - Represents a 16-bit unsigned integer.
    l. Int64    - Represents a 64-bit signed integer.
    m. UInt64   - Represents a 64-bit unsigned integer.
    n. String   - Represents a sequence of characters.
    o. Object   - The base type from which all other types derive.

+ Utility Classes
    a. Math        - Provides constants and static methods for mathematical functions.
                   - such as Math.Abs(), Math.Max(), Math.Min(), etc.
    b. Random      - Provides methods for generating random numbers.
    c. DateTime    - Represents an instant in time, typically expressed as a date and time of day.
    d. TimeSpan    - Represents a time interval.
    e. Convert     - Provides methods to convert types, such as Convert.ToInt32(), Convert.ToString(), etc.
    f. Environment - Provides information about the current environment and platform or a system, such as Environment.OSVersion, Environment.CurrentDirectory, etc.
    g. Guid        - Represents a globally unique identifier (GUID) or aunique ID.



    [a.Math]

        #Constants
            = Math.PI   - Represents the value of pi (π).
            = Math.E    - Represents the base of the natural logarithm (e).

        #BasicFunctions
            = Math.Abs(x)       - Returns the absolute value of x.
            = Math.Sign(x)      - Returns the sign of x (-1 if negatice, 0 if zero or none, or 1 if positive).
            = Math.Max(x, y)    - Returns the larger of two numbers.
            = Math.Min(x, y)    - Returns the smaller of two numbers.

        #Rounding
            = Math.Round(x)             - Rounds x to the nearest integer.
            = Math.Round(x, digits)     - Rounds x to the specified number of decimal places.
            = Math.Floor(x)             - Rounds x down to the nearest integer.
            = Math.Ceiling(x)           - Rounds x up to the nearest integer.
            = Math.Truncate(x)          - Removes the fractional part of x, returning the integer part.

        #PowersAndRoots
            = Math.Pow(x, y)    - Returns x raised to the power of y.
            = Math.Sqrt(x)      - Returns the square root of x.
            = Math.Cbrt(x)      - Returns the cube root of x.
        
        #LogarithmsAndExponentials                                                                                                     
            = Math.Exp(x)           - Returns e raised to the power of x (Euler's number).
            = Math.Log(x)           - Returns the natural logarithm (base e) of x.
            = Math.Log10(x)         - Returns the base 10 logarithm of x.
            = Math.Log(x, base)     - Logarithm with custom base.

        #Trigonometry(Radians)
            = Math.Sin(x)       - Returns the sine of x (x in radians).
            = Math.Cos(x)       - Returns the cosine of x (x in radians).
            = Math.Tan(x)       - Returns the tangent of x (x in radians).
            = Math.Asin(x)      - Returns the arcsine of x (result in radians).
            = Math.Acos(x)      - Returns the arccosine of x (result in radians).
            = Math.Atan(x)      - Returns the arctangent of x (result in radians).
            = Math.Atan2(y, x)  - Returns the angle whose tangent is the quotient of two specified numbers.
    
    # HyperbolicFunctions
            = Math.Sinh(x)      - Returns the hyperbolic sine of x (x in radians).
            = Math.Cosh(x)      - Returns the hyperbolic cosine of x(x in radians).
            = Math.Tanh(x)      - Returns the hyperbolic tangent of x(x in radians).


     #SpecialFunctions
            = Math.Clamp(value, min, max)       - Restricts a value to be within a specified range.
            = Math.Sign(x)                      - Returns the sign of x(-1 if negative, 0 if zero, or 1 if positive).
            = Math.CopySign(x, y)               - Returns x with the sign of y.
            = Math.IEEERemainder(x, y)          - Returns the remainder of x divided by y, following IEEE 754 rules.
            = Math.FusedMultiplyAdd(x, y, z)    - Computes(x* y) + z with a single rounding step for better precision.
            = Math.BigMul(x, y)                 - Returns the product of two 32-bit integers as a 64-bit integer.
            = Math.BigMul(x, y)                 - Returns the product of two 64-bit integers as a 128-bit integer.
            = Math.BigMul(x, y)                 - Returns the product of two 128-bit integers as a 256-bit integer.
            = Math.BigMul(x, y)                 - Returns the product of two 256-bit integers as a 512-bit integer.


    [b. Random]

        # Constructors
            = Random()              - Initializes a new instance of the Random class with a time-dependent default seed value.
            = Random(int seed)      - Initializes a new instance of the Random class with a specified seed value.
        
        # MainMethods
            = Next()                            - Returns a non-negative random integer.
            = Next(int maxValue)                - Returns a non-negative random integer that is less than the specified maximum value.
            = Next(int minValue, int maxValue)  - Returns a random integer that is within a specified range.
            = NextDouble()                      - Returns a random floating-point number between 0.0 and 1.0.
            = NextBytes(byte[] buffer)          - Fills the elements of a specified array of bytes with random numbers.
        
        # ProtectedMethod(advancedUse)
            = Sample()      - Protected virtual which returns double 0.0 <= x < 1.0, and is used internally by NextDouble().



    [c. DateTime]
        #Constructors
            = DateTime()    - Initializes a new instance of the DateTime structure to the current date and time.
       
        #StaticCreationMethods
            = FromBinary(long dateData)         - Creates a DateTime from a binary representation.
            = FromFileTime(long fileTime)       - Creates a DateTime from a Windows file time.
            = FromFileTimeUtc(long fileTime)    - Creates a DateTime from a Windows file time in UTC.
            = FromOADate(double d)              - Creates a DateTime from an OLE Automation date.
    
        #PropertyAccessories -> for retrieving parts of the date/time.
            = Year, Month, Day 
            = Hour, Minute, Second, Millisecond
            = DayOfWeek, DayOfYear
            = TimeOfDay (TimeSpan)
            = Kind (Local/UTC/Unspecified)
            = Ticks (long) 
            = static: Now, UtcNow, Today, MinValue, MaxValue, UnixEpoch (DateTime)

        #AdditionandSubtraction
            = Add(TimeSpan value)                       - Adds a specified time interval to the DateTime.
            = AddDays(double value)                     - Adds a specified number of days to the DateTime.          
            = AddHours(double value)                    - Adds a specified number of hours to the DateTime.
            = AddMinutes(double value)                  - Adds a specified number of minutes to the DateTime.
            = AddSeconds(double value)                  - Adds a specified number of seconds to the DateTime.
            = AddMilliseconds(double value)             - Adds a specified number of milliseconds to the DateTime.
            = AddMicroseconds(double milleiseconds)     - Adds a specified number of microseconds to the DateTime.
            = AddTicks(long value)                      - Adds a specified number of ticks to the DateTime.
            = AddMonths(int months)                     - Adds a specified number of months to the DateTime.
            = AddYears(int years)                       - Adds a specified number of years to the DateTime.
            = Subtract(DateTime value)                  - Subtracts a specified DateTime from the current DateTime, returning a TimeSpan.
            = Subtract(TimeSpan value)                  - Subtracts a specified TimeSpan from the current DateTime, returning a DateTime.

        #Comparison
            = CompareMethod(DateTime t1, DateTime t2)   - Compares two DateTime values and returns an integer indicating their relative order.
            = CompareTo(DateTime value)                 - Compares the current DateTime instance with another DateTime instance.
            = Equals(DateTime value)                    - Determines whether the current DateTime instance is equal to another DateTime instance.  
            = CompareTo(object value)                   - Compares the current DateTime instance with another object, returning an integer indicating their relative order.   
            = Equals(object value)                      - Determines whether the current DateTime instance is equal to another object.       
            
        #ConversionandFormatting
            = T.ToString()                                                  - Converts the DateTime to its string representation.
            = T.ToShortDateString()                                         - Converts the DateTime to a short date string representation.
            = T.ToShortTimeString()                                         - Converts the DateTime to a short time string representation.
            = T.ToLongDateString()                                          - Converts the DateTime to a long date string representation.
            = T.ToLongTimeString()                                          - Converts the DateTime to a long time string representation.
            = T.GetDateTimeFormats()                                        - Returns an array of strings representing the DateTime in various formats.
            = T.GetDateTimeFormats(char format)                             - Returns an array of strings representing the DateTime in a specified format.
            = T.GetDateTimeFormats(IFormatProvider provider)                - Returns an array of strings representing the DateTime in various formats using a specified format provider.
            = T.GetDataTimeFormats(char format, IFormatProvider provider)   - Returns an array of strings representing the DateTime in a specified format using a specified format provider.
            = T.ToBinary()                                                  - Converts the DateTime to a binary representation.
            = T.ToFileTime()                                                - Converts the DateTime to a Windows file time.
            = T.ToFileTimeUtc()                                             - Converts the DateTime to a Windows file time in UTC.
            = T.ToOADate()                                                  - Converts the DateTime to an OLE Automation date.
            = T.ToLocalTime() 
            = T.ToUniversalTime() 


        # ParsingandSafeParse
            = T.Parse(string a) - Parses a string representation of a date and time and returns a DateTime.
            = T.Parse(String a, IFormatProvider provider)                                                               - Parses a string representation of a date and time using a specified format provider.
            = T.Parse(string a, IFormatProvider provider, DateTimeStyles styles)                                        - Parses a string representation of a date and time using a specified format provider and styles.
            = T.Parse(ReadOnlySpan <char> a, IFormatProvider provider, DateTimeStyles styles)                           - Parses a read-only span of characters representing a date and time using a specified format provider and styles.
            = T.ParseExact(string a, string format, IFormatProvider provider)                                           - Parses a string representation of a date and time using a specified format and format provider.
            = T.ParseExact(string a, string format, IFormatProvider provider, DateTimeStyles styles)                    - Parses a string representation of a date and time using a specified format, format provider, and styles.
            = T.ParseExact(string a, string[] formats, IFormatProvider provider, DateTimeStyles styles)                 - Parses a string representation of a date and time using an array of specified formats, a format provider, and styles.
            = T.ParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, IFormatProvider provider, DateTimeStyles styles)
            = T.ParseExact(ReadOnlySpan<char> s, string[] formats, IFormatProvider provider, DateTimeStyles styles)
            = T.TryParse(string s, out DateTime result)
            = T.TryParse(string s, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
            = T.TryParse(ReadOnlySpan<char> s, out DateTime result)
            = T.TryParse(ReadOnlySpan<char> s, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
            = T.TryParseExact(string s, string format, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
            = T.TryParseExact(string s, string[] formats, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
            = T.TryParseExact(ReadOnlySpan<char> s, ReadOnlySpan<char> format, IFormatProvider provider, DateTimeStyles styles, out DateTime result)
            = T.TryParseExact(ReadOnlySpan<char> s, string[] formats, IFormatProvider provider, DateTimeStyles styles, out DateTime result)


            

        # UtilitiesandMiscellaneous
            = T.DaysInMonth(int year, int month) (static)
            = T.IsLeapYear(int year) (static)
            = T.IsDaylightSavingTime()
            = T.GetHashCode()
            = T.GetTypeCode()
            = T.Deconstruct(out DateOnly date, out TimeOnly time) (newer.NET)
            = T.Deconstruct(out int year, out int month, out int day)


    [d. TimeSpan]
        #Constructors  
            = TimeSpan()                            - Initializes a new instance of the TimeSpan structure to zero.
            = TimeSpan(long ticks)                - Initializes a new instance of the TimeSpan structure with a specified number of ticks.
            = TimeSpan(int days, int hours, int minutes, int seconds) - Initializes a new instance of the TimeSpan structure with specified days, hours, minutes, and seconds.
            = TimeSpan(int days, int hours, int minutes, int seconds, int milliseconds) - Initializes a new instance of the TimeSpan structure with specified days, hours, minutes, seconds, and milliseconds.
            = TimeSpan(int hours, int minutes, int seconds) - Initializes a new instance of the TimeSpan structure with specified hours, minutes, and seconds.
            = TimeSpan(int hours, int minutes, int seconds, int milliseconds) - Initializes a new instance of the TimeSpan structure with specified hours, minutes, seconds, and milliseconds.


        #StaticMethods 
            = TimeSpan.FromDays(double value) - Creates a TimeSpan from a specified number of days.
            = TimeSpan.FromHours(double value) - Creates a TimeSpan from a specified number of hours.   
            = TimeSpan.FromMinutes(double value) - Creates a TimeSpan from a specified number of minutes.
            = TimeSpan.FromSeconds(double value) - Creates a TimeSpan from a specified number of seconds.
            = TimeSpan.FromMilliseconds(double value) - Creates a TimeSpan from a specified number of milliseconds.

        #Fields
            = TimeSpan.Zero - Represents a TimeSpan with a value of zero.
            = TimeSpan.MaxValue - Represents the maximum value of a TimeSpan.
            = TimeSpan.MinValue - Represents the minimum value of a TimeSpan.   
            = TimeSpan.TicksPerDay - Represents the number of ticks in a day.
            = TimeSpan.TicksPerHour - Represents the number of ticks in an hour.
            = TimeSpan.TicksPerMinute - Represents the number of ticks in a minute. 
            = TimeSpan.TicksPerSecond - Represents the number of ticks in a second. 
            = TimeSpan.TicksPerMillisecond - Represents the number of ticks in a millisecond.   
            = TimeSpan.NanosecondsPerTick - Represents the number of nanoseconds in a tick. 


        #Properties
            = Days - Gets the number of whole days represented by the TimeSpan.
            = Hours - Gets the number of whole hours represented by the TimeSpan.
            = Minutes - Gets the number of whole minutes represented by the TimeSpan.
            = Seconds - Gets the number of whole seconds represented by the TimeSpan.
            = Milliseconds - Gets the number of whole milliseconds represented by the TimeSpan.
            = Ticks - Gets the total number of ticks represented by the TimeSpan.
            = TotalDays - Gets the total number of days represented by the TimeSpan, including fractional days.
            = TotalHours - Gets the total number of hours represented by the TimeSpan, including fractional hours.
            = TotalMinutes - Gets the total number of minutes represented by the TimeSpan, including fractional minutes.
            = TotalSeconds - Gets the total number of seconds represented by the TimeSpan, including fractional seconds.
            = TotalMilliseconds - Gets the total number of milliseconds represented by the TimeSpan, including fractional milliseconds.

        #Total (double)
            = TotalDays - Gets the total number of days represented by the TimeSpan, including fractional days.
            = TotalHours - Gets the total number of hours represented by the TimeSpan, including fractional hours.
            = TotalMinutes - Gets the total number of minutes represented by the TimeSpan, including fractional minutes.
            = TotalSeconds - Gets the total number of seconds represented by the TimeSpan, including fractional seconds.
            = TotalMilliseconds - Gets the total number of milliseconds represented by the TimeSpan, including fractional milliseconds.
            = TotalNanoseconds - Gets the total number of nanoseconds represented by the TimeSpan, including fractional nanoseconds.
            = TotalMicroseconds - Gets the total number of microseconds represented by the TimeSpan, including fractional microseconds.
            = TotalTicks - Gets the total number of ticks represented by the TimeSpan, including fractional ticks.
           
        #Methods
            = Add(TimeSpan)                - Adds a specified TimeSpan to the current TimeSpan, returning a new TimeSpan.
            = Subtract(TimeSpan)           - Subtracts a specified TimeSpan from the current TimeSpan, returning a new TimeSpan.
            = Negate()                     - Returns a new TimeSpan that represents the negation of the current TimeSpan.
            = Duration()                  - Returns a new TimeSpan that represents the absolute value of the current TimeSpan.
            = CompareInfo(TimeSpan t1, TimeSpan t2) - Compares two TimeSpan values and returns an integer indicating their relative order.
            = CompareTo(TimeSpan value) - Compares the current TimeSpan instance with another TimeSpan instance.
            = Equals(TimeSpan value) - Determines whether the current TimeSpan instance is equal to another TimeSpan instance.
            = GetHashCode() - Returns a hash code for the current TimeSpan instance.
            = Multiply (double) - Multiplies the current TimeSpan by a double value, returning a new TimeSpan.
            = Divide(double) - Divides the current TimeSpan by a double value, returning a new TimeSpan.
            = Divide(TimeSpan) - Divides the current TimeSpan by another TimeSpan, returning a double value.
            = Divide(double) - Divides the current TimeSpan by a double value, returning a new TimeSpan.

        #ParsingOrFormatting
            = ToString() - Converts the TimeSpan to its string representation.
            = ToString(string format) - Converts the TimeSpan to its string representation using a specified format.
            = ToString(IFormatProvider provider) - Converts the TimeSpan to its string representation using a specified format provider.
            = ToString(string, IFormatProvider provider) - Converts the TimeSpan to its string representation using a specified format and format provider.
            = TimeSpan.Parse(string s) - Parses a string representation of a TimeSpan and returns a TimeSpan.
            = TimeSpan.TryParse(String, out var) - Attempts to parse a string representation of a TimeSpan and returns a boolean indicating success or failure.
            = TimeSpan.ParseExact(string s, string format, IFormatProvider provider) - Parses a string representation of a TimeSpan using a specified format and format provider.
            = TimeSpan.TryParseExact(string s, string format, IFormatProvider provider, out TimeSpan result) - Attempts to parse a string representation of a TimeSpan using a specified format and format provider, returning a boolean indicating success or failure.













































+ Console I/O (Input or Output)
    a. Console.WrieLine()           - Writes a line of text to the console.
    b. Console.Write()              - Writes text to the console without a new line.
    c. Console.ReadLine()           - Reads a line of input from the console.
    d. Console.ReadKey()            - Reads a single key press from the console.
    e. Console.Clear()              - Clears the console window.
    f.  Console.ForegroundColor     - Gets or sets the foreground color of the console.
    g. Console.BackgroundColor      - Gets or sets the background color of the console.

+ Base Exceptions
    a. Exception                    - The base class for all exceptions in C#.
    b. SystemException              - The base class for predefined exceptions in the System namespace.
    c. IndexOutOfRangeException     - Thrown when an index is outside the bounds of an array or collection.
    d. NullReferenceException       - Thrown when trying to access a member on a null object reference.
    e. InvalidOperationException    - Thrown when a method call is invalid for the object's current state.
    f. ArgumentException            - Thrown when an argument provided to a method is not valid.
    g. ArgumentNullException        - Thrown when a null argument is passed to a method that does not accept it.
    h. ArgumentOutOfRangeException  - Thrown when an argument is outside the allowable range of values.
    i. FormatException              - Thrown when the format of an argument is invalid.
    j. DivideByZeroException        - Thrown when an attempt is made to divide by zero.
    k. OverflowException            - Thrown when an arithmetic operation exceeds the bounds of the data type.
    l. NotImplementedException      - Thrown when a requested method or operation is not implemented.
    m. NotSupportedException        - Thrown when a requested operation is not supported.
    n. IOException                  - The base class for exceptions that occur during input/output operations, such as file access errors.






 System.Collections.Generic   
   - 
    

    // System.Linq
    //    System.Text
    //    System.Threading.Tasks
    //    System.Threading
    //    System.IO
    
