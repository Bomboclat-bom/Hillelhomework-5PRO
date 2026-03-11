using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_5PRO
{
    public class GradeJournal
    {
        private SortedDictionary<DateTime, int> _grades = new SortedDictionary<DateTime, int>();

        public void AddGrade(DateTime date, int score)
        {
            _grades[date] = score;
            Console.WriteLine($"Grade added: {date:dd.MM.yyyy HH:mm} → {score} pts");
        }

        public void PrintHistory(string studentName)
        {
            Console.WriteLine($"\nGrade history for {studentName}:");
            foreach (KeyValuePair<DateTime, int> entry in _grades)
                Console.WriteLine($"  {entry.Key:dd.MM.yyyy HH:mm} → {entry.Value} pts");
        }
    }
}
