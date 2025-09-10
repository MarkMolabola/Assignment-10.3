using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assignment_10._3.Data;
using Assignment_10._3.Models;

namespace Assignment_10._3.Services
{
    public class CRUD
    {
        public void AddCar(Cars car)
        {
            Records.context.Cars.Add(car);
            Records.context.SaveChanges();
        }
        public List<Cars> GetCars()
        {
            return Records.context.Cars.ToList();

        }
        public Cars GetCarbyID(string id)
        {
            return Records.context.Cars.Find(id);
        }

        public void DeleteCar(string id)
        {
            var car = Records.context.Cars.Find(id);
            if (car != null)
            {
                Records.context.Cars.Remove(car);
                Records.context.SaveChanges();
            }

        }
        public void UpdateCar(string Id, Cars car)
        {
            Cars existingCar = Records.context.Cars.Find(Id);
            if (existingCar != null)
            {
                existingCar.VIN = car.VIN;
                existingCar.MakeID = car.MakeID;
                existingCar.Model = car.Model;
                existingCar.Price = car.Price;
                Records.context.SaveChanges();
            }
        }

    }
    
}
