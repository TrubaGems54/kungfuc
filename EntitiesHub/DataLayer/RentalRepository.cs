using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataLayer
{
    public class RentalRepository
    {
        const string ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=RentHubDB;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
        public List<Rental> GetAll()
        {
            List<Rental> lista = new List<Rental>();
            using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "SELECT * FROM Rentals order by StartDate";
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    Rental rental = new Rental();
                    rental.IdRental = sqlDataReader.GetInt32(0);
                    rental.Customer = sqlDataReader.GetString(1);
                    rental.CarModel = sqlDataReader.GetString(2);
                    rental.StartDate = sqlDataReader.GetDateTime(3);
                    rental.Days = sqlDataReader.GetInt32(4);
                    rental.PricePerDay = sqlDataReader.GetDecimal(5);

                    lista.Add(rental);
                }
            }
            return lista;
        }
        public bool Insert(Rental rental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "INSERT INTO Rentals(Customer, CarModel, StartDate, Days, PricePerDay) " +
                    "values(@Customer, @CarModel, @StartDate, @Days, @PricePerDay)";
                sqlCommand.Parameters.AddWithValue("@Customer", rental.Customer);
                sqlCommand.Parameters.AddWithValue("@CarModel", rental.CarModel);
                sqlCommand.Parameters.AddWithValue("@StartDate", rental.StartDate);
                sqlCommand.Parameters.AddWithValue("@Days", rental.Days);
                sqlCommand.Parameters.AddWithValue("@PricePerDay", rental.PricePerDay);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

        public bool Update(Rental rental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "UPDATE Rentals SET Customer=@Customer, CarModel=@CarModel, StartDate=@StartDate, Days=@Days, @PricePerDay=PricePerDay WHERE IdRental=@IdRental";
                sqlCommand.Parameters.AddWithValue("@Customer", rental.Customer);
                sqlCommand.Parameters.AddWithValue("@CarModel", rental.CarModel);
                sqlCommand.Parameters.AddWithValue("@StartDate", rental.StartDate);
                sqlCommand.Parameters.AddWithValue("@Days", rental.Days);
                sqlCommand.Parameters.AddWithValue("@PricePerDay", rental.PricePerDay);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

        public bool Delete(int idRental)
        {
            using (SqlConnection sqlConnection = new SqlConnection(ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = sqlConnection.CreateCommand();
                sqlCommand.CommandText = "DELETE FROM Rentals WHERE IdRental=@IdRental";
                sqlCommand.Parameters.AddWithValue("@IdRental", idRental);

                int res = sqlCommand.ExecuteNonQuery();
                return res > 0;
            }
        }

    }
}
