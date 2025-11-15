using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SmartLibrary.Models;

namespace SmartLibrary.Services
{
    public class UserManager
    {
        private readonly List<User> _users = new();

        public IEnumerable<User> GetAll() => _users;

        public User Register(string fullName, string email, Role role = Role.Member)
        {
         if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Potrebno je puno ime");

         if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                throw new ArgumentException("Potreban ispravan email");

         if (_users.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("Korisnik sa ovim emailom postoji");

          var u = new User
            {
                FullName = fullName.Trim(),
                Email = email.Trim(),
                Role = role
            };
           _users.Add(u);
           return u;
        }

        public void Update(Guid id, string fullName = null, string email = null, Role? role = null)
        {
            var u = _users.FirstOrDefault(x => x.Id == id)
                ?? throw new KeyNotFoundException("Korisnik nije pronadjen");

            if (!string.IsNullOrWhiteSpace(fullName))
                u.FullName = fullName.Trim();

            if (!string.IsNullOrWhiteSpace(email))
            {
                if (!IsValidEmail(email))
                    throw new ArgumentException("Potreban validan email");

                if (_users.Any(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && x.Id != id))
                    throw new InvalidOperationException("Email se vec koristi");

                u.Email = email.Trim();
            }

            if (role.HasValue)
                u.Role = role.Value;
        }

        public void Delete(Guid id)
        {
            var u = _users.FirstOrDefault(x => x.Id == id)
                ?? throw new KeyNotFoundException("Korisnik nije pronadjen");
            _users.Remove(u);
        }

        public User FindByEmail(string email) =>
            _users.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));


        private bool IsValidEmail(string email)
        {

            return Regex.IsMatch(email, @"^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$");
        }
    }
}
