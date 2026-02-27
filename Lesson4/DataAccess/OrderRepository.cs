using Lesson4.Domain.Abstraction;
using Lesson4.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lesson4.DataAccess
{
    public class OrderRepository : IOrderRepository
    {
        private readonly FluentDbContext _context;

        public OrderRepository(FluentDbContext context)
        {
            _context = context;
        }

        public void AddData(Order data)
        {
            throw new NotImplementedException();
        }

        public void DeleteData(Order data)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<Order> GetAll()
        {
            throw new NotImplementedException();
        }

        public Order GetData(int id)
        {
            throw new NotImplementedException();
        }

        public bool SaveChanges()
        {
            throw new NotImplementedException();
        }

        public void UpdateData(Order data)
        {
            throw new NotImplementedException();
        }
    }
}
