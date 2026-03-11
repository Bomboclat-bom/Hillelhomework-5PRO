using Hillelhomework_5PRO;

Console.WriteLine("1. Lecture Registration (HashSet) ");

LectureTracker tracker = new LectureTracker();
tracker.Register(new Student(1, "Alice Smith"));
tracker.Register(new Student(2, "Bob Johnson"));
tracker.Register(new Student(1, "Alice Smith"));
tracker.PrintAll();

Console.WriteLine("\n2. Profile Database (Dictionary) ");

ProfileDatabase db = new ProfileDatabase();
db.Add(new Student(1, "Alice Smith"));
db.Add(new Student(2, "Bob Johnson"));
db.Add(new Student(3, "Carol White"));
db.PrintAll();

Console.WriteLine($"\nLooking up Id=2: {db.GetFullName(2)}");
Console.WriteLine($"Looking up Id=99: {db.GetFullName(99)}");

Console.WriteLine("\n3. Grade Journal (SortedDictionary) ");

GradeJournal journal = new GradeJournal();
journal.AddGrade(new DateTime(2026, 3, 10, 14, 0, 0), 85);
journal.AddGrade(new DateTime(2026, 1, 5, 9, 30, 0), 72);
journal.AddGrade(new DateTime(2026, 2, 20, 11, 0, 0), 90);
journal.AddGrade(new DateTime(2025, 12, 1, 16, 0, 0), 60);
journal.PrintHistory("Alice Smith");

Console.WriteLine("\n4. Lost Object Experiment");

HashSet<Student> set = new HashSet<Student>();
Student student = new Student(10, "Dave Brown");
set.Add(student);
Console.WriteLine($"Contains before change: {set.Contains(student)}");

student.Id = 999;
Console.WriteLine($"Contains after change: {set.Contains(student)}");