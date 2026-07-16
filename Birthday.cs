using System;

namespace Pozdravlyator
{
    public class Birthday
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Эти свойства НЕ сохраняются в базе данных
        // Они вычисляются на лету
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        public DateTime NextBirthday
        {
            get
            {
                var today = DateTime.Today;
                var nextBirthday = new DateTime(today.Year, BirthDate.Month, BirthDate.Day);
                if (nextBirthday < today)
                    nextBirthday = nextBirthday.AddYears(1);
                return nextBirthday;
            }
        }

        public int DaysUntilNextBirthday
        {
            get
            {
                var today = DateTime.Today;
                return (NextBirthday - today).Days;
            }
        }
    }
}