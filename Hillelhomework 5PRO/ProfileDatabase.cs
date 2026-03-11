using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_5PRO
{
    public class ProfileDatabase
    {
        private Dictionary<int, Student> _profiles = new Dictionary<int, Student>();

        public void Add(Student student)
        {
            if (_profiles.TryAdd(student.Id, student))
                Console.WriteLine($"Profile added: {student}");
            else
                Console.WriteLine($"Profile with Id={student.Id} already exists.");
        }

        public string GetFullName(int id)
        {
            if (_profiles.TryGetValue(id, out Student student))
                return student.FullName;

            return $"Student with Id={id} not found.";
        }

        public void PrintAll()
        {
            Console.WriteLine($"\nProfiles in database: {_profiles.Count}");
            foreach (KeyValuePair<int, Student> entry in _profiles)
                Console.WriteLine($"  Key={entry.Key} → {entry.Value}");
        }
    }
}
