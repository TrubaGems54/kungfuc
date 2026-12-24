using Entities;
using DataLayer;

namespace BusinessLayer
{
    public class RentalService
    {
        private readonly RentalRepository _repository;

        public RentalService(RentalRepository repositoryRepository)
        {
            _repository = repositoryRepository;
        }
        public List<Rental> GetAllRental()
        {
            return _repository.GetAll();
        }
        public bool Delete(int id)
        {
            return _repository.Delete(id);
        }
        public decimal CalculateTotal(Rental r)
        {
            decimal total = r.Days * r.PricePerDay;
            if (r.Days>=7)
            {
                total = total - (total * 0.1M);//popust od 10% posle 7 dana M-vrednost je decimalna
            }
            return total;
        }

        public decimal CalculateRevenue(List<Rental> rentals)
        {
            decimal ukupno = 0;
            foreach (Rental r in rentals)
            {
                ukupno = ukupno + CalculateTotal(r);
            }
            return ukupno;
        }
        public bool AddRental(Rental r)
        {
            if (string.IsNullOrWhiteSpace(r.Customer))
                throw new ArgumentException("Kupac je obavezan");
            if (string.IsNullOrWhiteSpace(r.CarModel))
                throw new ArgumentException("Automobil je obavezan");
            if (r.Days < 1)
                throw new ArgumentException("Broj dana ne moze biti manji od 1");
            if (r.PricePerDay <= 0)
                throw new ArgumentException("Cena mora biti veća od nule");
            return _repository.Insert(r);
        }
    }
}
