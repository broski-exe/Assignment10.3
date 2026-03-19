using Assignment10._3.Data;
using Assignment10._3.Model;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Assignment10._3.Services
{
    public class CRUD
    {
        public void AddCar(Car car)
        {
            Records.context.Cars.Add(car);
            Records.context.SaveChanges(); //save to db
        }
        public List<Car> GetAllCars()
        {
            return Records.context.Cars.ToList();
        }

        public Car? GetCar(string VIN)
        {
            return Records.context.Cars.Find(VIN);
        }



        public void UpdateCars(string VIN, Car car)
        {
            var existingcar = Records.context.Cars.Find(VIN);
            if (existingcar != null)

            {
                
                existingcar.Make = car.Make;
                existingcar.Model = car.Model;
                existingcar.Year = car.Year;
                existingcar.Price = car.Price;
                Records.context.SaveChanges();
            }

        }

        public void DeleteCar(string VIN)
        {
            var car = Records.context.Cars.Find(VIN);
            if (car != null)
            {
                Records.context.Cars.Remove(car);
                Records.context.SaveChanges();
            }
        }






    }
}
