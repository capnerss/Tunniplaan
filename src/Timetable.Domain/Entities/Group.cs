using System;
using System.Collections.Generic;
using System.Text;

namespace Timetable.Domain.Entities
{
    public class Group
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int? StudentCount { get; private set; }

        private Group() { 
        
            Name = string.Empty;
        }
        public Group(int id, string name, int? studentCount)
        {
            Validate(name, studentCount);

            Id = id;
            Name = name;
            StudentCount = studentCount;
        }
        public void Update(string name, int? studentCount)
        {
            Validate(name, studentCount);
            Name = name.Trim();
            StudentCount = studentCount;
        }
        private static void Validate(string name, int? studentCount)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Group name cannot be empty.");
            if (studentCount.HasValue && studentCount.Value < 0)
                throw new ArgumentException("Student count cannot be negative.");
        }
    }

}
