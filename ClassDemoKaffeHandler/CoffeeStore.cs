using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoKaffeHandler
{
    public class CoffeeStore
    {
        // instans felter
        private List<Coffee> _coffees;

        //konstruktør
        public CoffeeStore()
        {
            _coffees = new List<Coffee>();
        }

        public CoffeeStore(List<Coffee> coffees)
        {
            _coffees = coffees;
        }

        // properties -- obs her ingen 

        // metoder

        public void Add(Coffee coffe)
        {
            _coffees.Add(coffe);
        }
        public Coffee GetCoffeeByNumber(int id)
        {
            foreach(Coffee coffee in _coffees)
            {
                if (coffee.CoffeeNumber == id)
                {
                    return coffee;
                }
            }

            // ikke fundet - returnere null
            return null;
        }
        public Coffee GetBestOffer()
        {
            Coffee bestOffer = _coffees[0];
            foreach(Coffee coffee in _coffees)
            {
                if (coffee.Price < bestOffer.Price)
                {
                    bestOffer = coffee;
                }
            }
            return bestOffer;
        }
        public List<Coffee> AllOrganic()
        {
            List<Coffee> organicCoffees = new List<Coffee>();
            foreach(Coffee coffee in _coffees)
            {
                if (coffee.IsOrganic)
                {
                    organicCoffees.Add(coffee);
                }
            }
            return organicCoffees;
        }
        public List<Coffee> AllRoatsted(string roasting)
        {
            List<Coffee> coffees = new List<Coffee>();
            foreach (Coffee coffee in _coffees)
            {
                if (coffee.Roasting.ToLower() == roasting.ToLower())
                {
                    coffees.Add(coffee);
                }
            }
            return coffees;
        }

        public Coffee GetBestOfferRelative()
        {
            Coffee bestOffer = _coffees[0];
            foreach (Coffee coffee in _coffees)
            {
                if (coffee.Price/coffee.Weight < bestOffer.Price/bestOffer.Weight)
                {
                    bestOffer = coffee;
                }
            }
            return bestOffer;
        }

        public override string ToString()
        {
            string coffeeList = "[ ";
            foreach(Coffee coffee in _coffees)
            {
                coffeeList = coffeeList + coffee + ",";
            }
            coffeeList = coffeeList + " ]";

            return coffeeList;
        }
    }
}
