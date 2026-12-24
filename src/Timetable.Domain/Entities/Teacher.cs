using System;
using System.Collections.Generic;
using System.Text;

namespace Timetable.Domain.Entities
{
    public class Teacher
    {
        public int Id { get; private set; }
        public string Name { get; private set; }

        private readonly List<int> _unavailableSlotIds = new();
        public IReadOnlyCollection<int> UnavailableSlotIds => _unavailableSlotIds.AsReadOnly();

        private Teacher() {
            Name = string.Empty;
        }
        public Teacher(int id, string name, IEnumerable<int>? unavailableSlotIds = null)
        {
            Validate(name);

            Id = id;
            Name = name.Trim();

            if (unavailableSlotIds is not null)
                SetUnavailableSlots(unavailableSlotIds);
        }

        public void Update(string name, IEnumerable<int>? unavailableSlotIds = null)
        {
            Validate(name);

            Name = name.Trim();

            if (unavailableSlotIds is not null)
                SetUnavailableSlots(unavailableSlotIds);
        }

        public void SetUnavailableSlots(IEnumerable<int> slotIds)
        {
            _unavailableSlotIds.Clear();
            _unavailableSlotIds.AddRange(slotIds.Where(id => id > 0).Distinct());
        }

        public bool IsAvailable(int timeSlotId) => !_unavailableSlotIds.Contains(timeSlotId);

        private static void Validate(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Teacher name cannot be empty.", nameof(name));
        }
    }
}
