using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_5PRO
{
    public class LectureTracker
    {
        private HashSet<Student> _attendees = new HashSet<Student>();

        public void Register(Student student)
        {
            bool added = _attendees.Add(student);

            if (added)
                Console.WriteLine($"Registered: {student}");
            else
                Console.WriteLine($"Already registered (duplicate ignored): {student}");
        }

        public void PrintAll()
        {
            Console.WriteLine($"\nTotal unique attendees: {_attendees.Count}");
            foreach (Student s in _attendees)
                Console.WriteLine($"  {s}");
        }

        public HashSet<Student> GetAttendees() => _attendees;
    }
}
