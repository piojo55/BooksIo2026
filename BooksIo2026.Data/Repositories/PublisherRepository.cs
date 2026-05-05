using BooksIo2026.Data.Interfaces;
using BooksIo2026.Entities;
using Microsoft.EntityFrameworkCore;

namespace BooksIo2026.Data.Repositories
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly BooksDbContext _context;

        public PublisherRepository(BooksDbContext context)
        {
            _context = context;
        }

        public void Add(Publisher publisher)
        {
            _context.Publisher.Add(publisher);
        }

        public void Delete(int id)
        {
            var publisher = _context.Publisher.Find(id);
            if (publisher == null) return;

            _context.Publisher.Remove(publisher);
        }

        public bool Exist(string name, int? publisherId = null)
        {
            Publisher? publisher;

            if (publisherId == null)
            {
                publisher = _context.Publisher.FirstOrDefault(p => p.Name == name);
            }
            else
            {
                publisher = _context.Publisher.FirstOrDefault(p =>
                    p.Name == name && p.PublisherId != publisherId);
            }

            return publisher != null;
        }

        public List<Publisher> GetAll()
        {
            return _context.Publisher
                .AsNoTracking()
                .ToList();
        }

        public Publisher? GetById(int id)
        {
            return _context.Publisher.Find(id);
        }

        public void Update(Publisher publisher)
        {
            _context.Publisher.Update(publisher);
        }
    }
}
