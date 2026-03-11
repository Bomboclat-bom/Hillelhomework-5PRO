using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_5PRO
{
    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; }

        public Student(int id, string fullName)
        {
            Id = id;
            FullName = fullName;
        }

        public override int GetHashCode() => HashCode.Combine(Id);

        public override bool Equals(object obj)
        {
            if (obj is Student other)
                return Id == other.Id;
            return false;
        }

        public override string ToString() => $"[{Id}] {FullName}";
    }
}
