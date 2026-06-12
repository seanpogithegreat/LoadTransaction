using LoadTransactionAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LoadTransactionAPI.Data
{
    public class DataService
    {
        private readonly AppDbContext _context;

        public DataService(AppDbContext context)
        {
            _context = context;
        }

        public List<Load> GetAll() => _context.transjason.ToList();

        public Load? GetById(int id) => _context.transjason.FirstOrDefault(x => x.Id == id);

        public void Add(Load load)
        {
            _context.transjason.Add(load);
            _context.SaveChanges();
        }

        public void Update(int id, Load load)
        {
            var existing = GetById(id);
            if (existing == null) return;

            existing.MobileNumber = load.MobileNumber;
            existing.Network = load.Network;
            existing.Amount = load.Amount;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing == null) return;

            _context.transjason.Remove(existing);
            _context.SaveChanges();
        }
    }
}