using System.Collections;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Text.Encodings.Web;
using System.Xml.Schema;

==================================
----->>> LIBRARIES FOR C# <<<-----
==================================

==>> A. LIBRARIES FOR DATA STRUCTURES AND COLLECTIONS <<==

1. using System.Collections.Generic;       : Generic Containers (The Standard Library)
2. using System.Collections.Concurrent;    : Thread-Safe Collections (The Standard Library)
3. using System.Collections.ObjectModel;   : Read-Only and Observable Collections (The Standard Library)
4. using System.Collections.Specialized;   : Specialized Collections (The Standard Library)
5. using System.Collections;               : Non-Generic Collections (The Standard Library)

Affiliated Functions:
1.  List<T>                                             : dynamic array (resizable)
    Dictionary <TKey, TValue>                           : key-value pairs (hash table)
    HashSet<T>                                          : unordered unique elements (hash set)
    LinkedList<T>                                       : doubly linked list
    Stack<T>                                            : LIFO sturcture
    Queue<T>                                            : FIFO structure
    PriorityQueue <TextElementEnumerator, TPriority>    : heap-based queue (min-heap by default)
    ObservableCollection<T>                             : collection that provides notifications when items get added, removed, or when the whole list is refreshed.
    SortedDictionary<TKey, TValue>                      : key-value pairs sorted by keys (binary search tree)
    SortedSet<T>                                        : sorted unique elements (binary search tree)
    SortedList<TKey, TValue>                            : key-value pairs sorted by keys (array-based)
    
2.  ConcurrentDictionary<TKey, TValue>                  : thread-safe key-value pairs (hash table)
    ConcurrentBag<T>                                    : thread-safe unordered collection
    ConcurrentQueue<T>                                  : thread-safe FIFO structure
    ConcurrentStack<T>                                  : thread-safe LIFO structure
    BlockingCollection<T>                               : thread-safe collection with bounding and blocking capabilities for producer-consumer patterns

3.  ObservableCollection<T>                             : collection that provides notifications when items get added, removed, or when the whole list is refreshed.
    ReadOnlyCollection<T>                               : read-only wrapper around a generic list
    ReadOnlyDictionary<TKey, TValue>                    : read-only wrapper around a dictionary
    ReadOnlyObservableCollection<T>                     : read-only wrapper around an ObservableCollection<T>

    BitVector32                                         : structure that stores Boolean values and small integers in 32 bits
    NameValueCollection                                 : collection of associated String keys and String values that can be accessed either with the key or with the index
    StringCollection                                    : collection of specialized strings

4. ArrayList                                            : dynamic array (resizable) for non-generic objects
    Hashtable                                           : key-value pairs (hash table) for non-generic objects
    Queue                                               : FIFO structure for non-generic objects
    Stack                                               : LIFO structure for non-generic objects
    SortedList                                          : key-value pairs sorted by keys (array-based) for non-generic objects
    BitArray                                            : array of bits (Booleans) for non-generic objects



==>> B. ALGORITHMS FOR DATA STRUCTURES AND COLLECTIONS <<==

1. using System.Linq;               : The "Swiss Army Knife" of C# Algorithms, comparable to <algorithm> and <XmlSchemaNumericFacet>
2. using System;                    : Comparable to <functiona> and <cmath>
3. using System.Numerics;           : Advanced Mathematical Algorithms
4. using System.Threading.Tasks;    : Parallel and Asynchronous Algorithms



Affiliated Functions:

1. Sorting :             OrderBy()
                         OrderByDescending()
                         Reverse()
                         ThenBy() 
    
   Searching:            Where()
                         First()
                         FirstOrDefault()
                         Last()
                         LastOrDefault()
                         Single()
                         SingleOrDefault()
                         Any()
                         All()
                         Contains()

    Quantifiers:         Count()
                         LongCount()
                         Sum()
                         Min()
                         Max()
                         Average()
                         Any()
                         All()
                         Contains()

    Transformation:      Select()
                         SelectMany()
                         Cast<TResult>()
                         OfType<TResult>()
                         Zip()

    Numeric Operations:  Aggregate()
                         Sum()
                         Min()
                         Max()
                         Average()

2.  Math Class :    Math.Sqrt()
                    Math.Pow()
                    Math.Abs()
                    Math.Round()

    Delegates (Function Objects) :      Func<T, TResult>
                                        Action<T>
                                        Predicate<T>

3. Advanced Math : BigInteger   -> arbitrry-precision integers
                   Complex      -> complex number arithmethic

4. Parallel Algorithms :         Parallel.For()
                                 Parallel.ForEach()
                                 Parallel.Invoke()
   Asynchronous Algorithms : async and await keywords


==>> C. ITERATORS AND UTILITIES FOR DATA STRUCTURES AND COLLECTIONS <<==

1. using System.CollectionsMarshal; & using System.Collections.GenericAce;  : comparable to <iterator>
2. using System;                                                            : comparable to <utility>, <tuple>, <optional>, and <random>
3. using System.Collections;                                                : comparable to <bitset>
4. using System.dynamic;                                                    : comparable to <any> or <variant>
5. using System.Buffers;                                                    : advanced memory utilities


Affiliated Functions:

1.  IEnumator<T>                    : the interface for iterating (MoveNext, Current)
    IEnumerable<T>                  : the interface that makes a class usable in a foreach loop

2.  Tuple<T1, T2,...>               : groups multiply values (reference type)
    ValueTuple<T1, T2, ...>         : Newer, more efficient version of Tuple (Value type). Syntax: (int, string).
    Nullable<T>                     : Value that may or may not be present (Syntax: int?).
    Random                          : Random number generator class.
    Guid                            : Global Unique Identifier (often used like a unique hash or ID).
    BitConverter                    : Converts base data types to/from byte arrays.
    Lazy<T>                         : Defers creation of a large object until it is actually used.

3.  BitArray                        : Efficient handling of an array of bits (booleans).

4.  ExpandoObject                   : Allows adding properties to an object at runtime.
    dynamic                         : Keyword that bypasses compile-time type checking (acts like a variant).

5.  ArrayPool<T>                    : efficient recycling of array memory (reduces garbage collection).
    Memory<T> / Span<T>             : Safe pointer-like access to contiguous memory (very C++-like).




==>> D. STRINGS AND STREAMS FOR DATA STRUCTURES AND COLLECTIONS <<==

1. using System;                            : for string
2. using System.Text;                       : complex string operations 
3. using System.Text.RegularExpressions;    : advanced string pattern matching
4. using System.IO;                         : for file handling
5. using System.IO.Compression;             : specialized streams

Affiliated Functions:

1.  String                          : The basic immutable text class. (Note: In C#, string is an alias for System.String).
    Char                            : Character structure and utility methods (IsDigit, IsLetter, ToUpper).

2.  StringBuilder                   : Mutable string buffer. Crucial for performance when modifying strings in loops (avoids creating garbage memory).
    Encoding                        : Handles character encodings (UTF-8, ASCII, Unicode) when converting bytes to strings.

3.  Regex                           : Powerful engine for parsing, finding, and replacing text based on patterns.

4.  File / Directory                : Static utility classes for quick operations (Create, Delete, Exists, ReadAllText).
    Path                            : Utility for safely combining file paths and extensions across different OSs.
    StreamReader / StreamWriter     : Helpers for reading/writing text (characters/strings) to streams.
    FileStream                      : Low-level stream for reading/writing raw bytes to a file.
    MemoryStream                    : Stream that creates a buffer in RAM (useful for temporary data manipulation).
    BinaryReader / BinaryWriter     : Helpers for reading/writing primitive data types (int, float) in binary format.
    StringReader / StringWriter     : Adapters that treat a string like a stream (similar to stringstream).

5.  GZipStream                      : Compresses data to GZip format on the fly.
    ZipArchive                      : Handles reading and writing .zip files.




==>> E. ANOTHER USEFUL LIBRARIES FOR C# <<==

1. using System;                            : the usual standard
2. using System.Diagnostics;                : for high precision
3. using System.Reflection;                 : for runtime type info
4. using System.Runtime.InteropService;     : for C-Style interactions
5. using Sytem.GC;                          : for smart pointers 

Affiliated Functions:

1.  Time & Date

    DateTime                                : Represents an instant in time (Date + Time).
    TimeSpan                                : Represents a duration or time interval.
    DateTimeOffset                          : Like DateTime but includes TimeZone info (Best for databases).


    Numeric Limits

    int.MaxValue / int.MinValue             : (Comparable to INT_MAX)
    double.PositiveInfinity / double.NaN


    Character Checks

    Char.IsDigit(c)
    Char.IsLetter(c)
    Char.IsWhiteSpace(c)
    Char.ToUpper(c)
    Char.ToLower(c)


    Random

    Random                                  : The standard random number generator. (Syntax: var rng = new Random(); rng.Next(1, 100);)


2.  Stopwatch                       : High-precision timer for measuring code performance (essential for benchmarks).
    Debug                           : Debugging tools that only run in Debug mode.
    Debug.Assert(condition)         : Checks if logic is correct.
    Debug.WriteLine(message)        : Prints to the Output window (not Console).
    Process                         : Start or stop external programs/processes.


3.  Type                            : Holds metadata about a class/struct.
    MethodInfo / PropertyInfo       : Inspects methods and properties of a class at runtime.
    Keywords                        : typeof(int), obj.GetType().


4.  Marshal                         : Allocates unmanaged memory, copies bytes manually, and interacts with C++ DLLs.

5.  GC                              : Controls the Garbage Collector manually (e.g., GC.Collect()).
    WeakReference                   : Holds a reference to an object but allows it to be collected if memory is low.