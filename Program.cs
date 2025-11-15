using System;
using System.Data;
using System.Linq;
using SmartLibrary.Models;
using SmartLibrary.Services;

namespace SmartLibrary
{
    class Program
    {
        static void Main(string[] args)
        {
            var users = new UserManager();
            var inventory = new InventoryManager();
            var loans = new LoanManager(inventory, users);

            // demo podaci
            var admin = users.Register("Muhamed", "muhamed@gmail.com", Role.Administrator);
            var member = users.Register("Afan", "afan@gmail.com", Role.Member);
            var b1 = inventory.AddBook("Mali Princ", "Antoine de Saint-Exupéry", "Fikcija", 2);
            var b2 = inventory.AddBook("Stranac", "Albert Camus", "Filozofija", 1);

            while (true)
            {
                Console.WriteLine("\n--- SmartLibrary Menu ---");
                Console.WriteLine("1) Upravljanje korisnicima");
                Console.WriteLine("2) Inventar knjiga");
                Console.WriteLine("3) Sistem posudbe");
                Console.WriteLine("0) Izlaz");
                Console.Write("Odaberi: ");
                var opt = Console.ReadLine();
                if (opt == "0") break;

                try
                {
                    if (opt == "1") UserMenu(users);
                    else if (opt == "2") InventoryMenu(inventory);
                    else if (opt == "3") LoanMenu(users, inventory, loans);
                    else Console.WriteLine("Nepoznata opcija.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Greška: {ex.Message}");
                }
            }
        }

        static void UserMenu(UserManager users)
        {
            Console.WriteLine("\n-- Upravljanje korisnicima --");
            Console.WriteLine("a) Dodaj korisnika");
            Console.WriteLine("b) Ažuriraj korisnika (po emailu)");
            Console.WriteLine("c) Obriši korisnika (po emailu)");
            Console.WriteLine("d) Lista korisnika");
            Console.Write("Odaberi: ");
            var c = Console.ReadLine();
            if (c == "a")
            {
                Console.Write("Ime i prezime: "); var name = Console.ReadLine();
                Console.Write("Email: "); var email = Console.ReadLine();
                Console.Write("Uloga (Admin/Member): "); var r = Console.ReadLine();
                var role = r?.ToLower().StartsWith("a") == true ? Role.Administrator : Role.Member;
                var u = users.Register(name, email, role);
                Console.WriteLine($"Korisnik dodat: {u}");
            }
            else if (c == "b")
            {
                Console.Write("Email korisnika za update: "); var email = Console.ReadLine();
                var user = users.FindByEmail(email);
                if (user == null) { Console.WriteLine("Korisnik ne postoji"); return; }
                Console.Write("Novo ime (enter za skip): "); var nn = Console.ReadLine();
                Console.Write("Novi email (enter za skip): "); var ne = Console.ReadLine();
                Console.Write("Nova uloga (Admin/Member/enter skip): "); var ru = Console.ReadLine();
                Role? role = null;
                if (!string.IsNullOrWhiteSpace(ru)) role = ru.ToLower().StartsWith("a") ? Role.Administrator : Role.Member;
                users.Update(user.Id, nn, ne, role);
                Console.WriteLine("Ažurirano.");
            }
            else if (c == "c")
            {
                Console.Write("Email korisnika za brisanje: "); var email = Console.ReadLine();
                var user = users.FindByEmail(email);
                if (user == null) { Console.WriteLine("Korisnik ne postoji"); return; }
                users.Delete(user.Id);
                Console.WriteLine("Obrisano.");
            }
            else if (c == "d")
            {
                foreach (var u in users.GetAll()) Console.WriteLine(u);
            }
        }

        static void InventoryMenu(InventoryManager inv)
        {
            Console.WriteLine("\n-- Inventar knjiga --");
            Console.WriteLine("a) Dodaj knjigu");
            Console.WriteLine("b) Ažuriraj knjigu (po title)");
            Console.WriteLine("c) Obriši knjigu (po title)");
            Console.WriteLine("d) Pretraga");
            Console.WriteLine("e) Lista knjiga");
            Console.Write("Odaberi: ");
            var c = Console.ReadLine();
            if (c == "a")
            {
                Console.Write("Naslov: "); var t = Console.ReadLine();
                Console.Write("Autor: "); var a = Console.ReadLine();
                Console.Write("Žanr: "); var g = Console.ReadLine();
                Console.Write("Broj kopija: "); var cp = int.Parse(Console.ReadLine() ?? "1");
                var b = inv.AddBook(t, a, g, cp);
                Console.WriteLine($"Dodata: {b}");
            }
            else if (c == "b")
            {
                Console.Write("Unesi naslov knjige za update: "); var title = Console.ReadLine();
                var book = inv.Search(title: title).FirstOrDefault();
                if (book == null) { Console.WriteLine("Knjiga ne postoji"); return; }
                Console.Write("Novi naslov (enter skip): "); var nt = Console.ReadLine();
                Console.Write("Novi autor (enter skip): "); var na = Console.ReadLine();
                Console.Write("Novi žanr (enter skip): "); var ng = Console.ReadLine();
                Console.Write("Nove kopije (enter skip): "); var nc = Console.ReadLine();
                inv.UpdateBook(book.Id, nt, na, ng, string.IsNullOrWhiteSpace(nc) ? null : int.Parse(nc));
                Console.WriteLine("Ažurirano.");
            }
            else if (c == "c")
            {
                Console.Write("Naslov knjige za brisanje: "); var title = Console.ReadLine();
                var book = inv.Search(title: title).FirstOrDefault();
                if (book == null) { Console.WriteLine("Knjiga ne postoji"); return; }
                inv.DeleteBook(book.Id);
                Console.WriteLine("Obrisano.");
            }
            else if (c == "d")
            {
                Console.Write("Pretraži po naslovu (enter za skip): "); var t = Console.ReadLine();
                Console.Write("Po autoru (enter skip): "); var a = Console.ReadLine();
                Console.Write("Po žanru (enter skip): "); var g = Console.ReadLine();
                var res = inv.Search(t, a, g);
                foreach (var b in res) Console.WriteLine(b);
            }
            else if (c == "e")
            {
                foreach (var b in inv.GetAll()) Console.WriteLine(b);
            }
        }

        static void LoanMenu(UserManager users, InventoryManager inventory, LoanManager loans)
        {
            Console.WriteLine("\n-- Sistem posudbe --");
            Console.WriteLine("a) Posudi knjigu");
            Console.WriteLine("b) Vrati knjigu");
            Console.WriteLine("c) Lista posudbi");
            Console.Write("Odaberi: ");
            var c = Console.ReadLine();
            if (c == "a")
            {
                Console.Write("Email korisnika: "); var email = Console.ReadLine();
                var user = users.FindByEmail(email);
                if (user == null) { Console.WriteLine("Korisnik ne postoji"); return; }
                Console.Write("Naslov knjige: "); var title = Console.ReadLine();
                var book = inventory.Search(title: title).FirstOrDefault();
                if (book == null) { Console.WriteLine("Knjiga ne postoji"); return; }
                var rec = loans.Borrow(user.Id, book.Id);
                Console.WriteLine($"Posuđeno. LoanId: {rec.Id} Due: {rec.DueDate}");
            }
            else if (c == "b")
            {
                Console.Write("Unesi LoanId: "); var s = Console.ReadLine();
                if (!Guid.TryParse(s, out var id)) { Console.WriteLine("Nepravilan id"); return; }
                loans.ReturnBook(id);
                Console.WriteLine("Vraćeno.");
            }
            else if (c == "c")
            {
                foreach (var l in loans.GetAll()) Console.WriteLine(l);
            }
        }
    }
}
