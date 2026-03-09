using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace ClassDemoKaffeHandler
{
    public class Coffee
    {
        // instans felter
        private int _coffeeNumber;
        private string _sort;
        private string _origin;
        private string _roasting;
        private bool _isOrganic;
        private int _weight;
        private double _price;

        // konstruktører
        public Coffee()
        {
            _coffeeNumber = -1;
            _sort = "";
            _origin = "";
            _roasting = "";
            _isOrganic = false;
            _weight = 0;
            _price = 0;
        }

        public Coffee(int coffeeNumber, string sort, string origin, string roasting, bool isOrganic, int weight, double price)
        {
            _coffeeNumber = coffeeNumber;
            _sort = sort;
            _origin = origin;
            _roasting = roasting;
            _isOrganic = isOrganic;
            _weight = weight;
            _price = price;
        }

        // properties
        public int CoffeeNumber
        {
            get { return _coffeeNumber; }
            set { _coffeeNumber = value; } // burde nok ikke være der
        }
        public string Sort
        {
            get { return _sort; }
            set { _sort = value; }
        }
        public string Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        public string Roasting
        {
            get { return _roasting; }
            set { _roasting = value; }
        }
        public bool IsOrganic
        {
            get { return _isOrganic; }
            set { _isOrganic = value; }
        }
        public int Weight
        {
            get { return _weight; }
            set { _weight = value; }
        }
        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }

        public override string ToString()
        {
            return "Nummer= " + CoffeeNumber + ", kaffe sort= " + Sort + ", Land= " + Origin +
                ", Ristning= " + Roasting + ", øko= " + IsOrganic + ", Vægt= " + Weight + ", Pris= " + Price;
        }
    }
}
