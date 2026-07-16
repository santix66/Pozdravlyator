using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Pozdravlyator
{
    public class BirthdayService
    {
        private readonly AppDbContext _context;

        public BirthdayService()
        {
            _context = new AppDbContext();
            _context.Database.EnsureCreated();
        }

        public List<Birthday> GetAllBirthdays()
        {
            var birthdays = _context.Birthdays.ToList();
            return birthdays.OrderBy(b => b.NextBirthday).ToList();
        }

        public List<Birthday> GetUpcomingBirthdays(int days = 7)
        {
            var today = DateTime.Today;
            var allBirthdays = _context.Birthdays.ToList();
            
            var upcoming = allBirthdays
                .Where(b => 
                {
                    var nextBirthday = b.NextBirthday;
                    var daysUntil = (nextBirthday - today).Days;
                    return daysUntil >= 0 && daysUntil <= days;
                })
                .OrderBy(b => b.DaysUntilNextBirthday)
                .ToList();
            
            return upcoming;
        }

        public List<Birthday> GetTodayBirthdays()
        {
            var today = DateTime.Today;
            var allBirthdays = _context.Birthdays.ToList();
            
            return allBirthdays
                .Where(b => b.BirthDate.Month == today.Month && b.BirthDate.Day == today.Day)
                .ToList();
        }

        public void AddBirthday(Birthday birthday)
        {
            birthday.CreatedAt = DateTime.Now;
            birthday.UpdatedAt = DateTime.Now;
            _context.Birthdays.Add(birthday);
            _context.SaveChanges();
        }

        public bool DeleteBirthday(int id)
        {
            var birthday = _context.Birthdays.Find(id);
            if (birthday == null)
                return false;

            _context.Birthdays.Remove(birthday);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateBirthday(Birthday updatedBirthday)
        {
            var existing = _context.Birthdays.Find(updatedBirthday.Id);
            if (existing == null)
                return false;

            existing.FirstName = updatedBirthday.FirstName;
            existing.LastName = updatedBirthday.LastName;
            existing.BirthDate = updatedBirthday.BirthDate;
            existing.PhoneNumber = updatedBirthday.PhoneNumber;
            existing.Email = updatedBirthday.Email;
            existing.Notes = updatedBirthday.Notes;
            existing.UpdatedAt = DateTime.Now;

            _context.SaveChanges();
            return true;
        }

        public Birthday GetBirthdayById(int id)
        {
            return _context.Birthdays.Find(id);
        }

        public List<Birthday> SearchBirthdays(string searchTerm)
        {
            return _context.Birthdays
                .Where(b => b.FirstName.Contains(searchTerm) || 
                           b.LastName.Contains(searchTerm))
                .ToList();
        }
    }
}