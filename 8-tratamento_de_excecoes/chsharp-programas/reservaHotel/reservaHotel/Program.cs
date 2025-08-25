using System;
using reservaHotel.Entities;
using reservaHotel.Entities.Exceptions;

namespace reservaHotel
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                Console.Write("Romm number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Check-in date: ");
                DateTime checkIn = DateTime.Parse(Console.ReadLine());

                Console.Write("Check-out date: ");
                DateTime checkOut = DateTime.Parse(Console.ReadLine());

                Reservation reservation = new Reservation(number, checkIn, checkOut);
                Console.WriteLine("Reservation: " + reservation);

                Console.WriteLine();
                Console.WriteLine("Enter dataa to update the reservation: ");

                Console.Write("Check-in date: ");
                checkIn = DateTime.Parse(Console.ReadLine());

                Console.Write("Check-out date: ");
                checkOut = DateTime.Parse(Console.ReadLine());

                reservation.UpdateDates(checkIn, checkOut);

                Console.WriteLine("Reservation: " + reservation);
            }
            catch (DomainException e)
            {
                Console.WriteLine("Error in reservation: " + e.Message);
            }
            catch(FormatException e) {
                Console.WriteLine("Formar error: " + e.Message);
            }
            catch (Exception e)
            {
                Console.WriteLine("Unexpected error: " + e.Message);
            }
        }

    }
}