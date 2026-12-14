using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class City : BaseEntity
    {
        private string cityName;

        public string CityName
        {
            get { return cityName; }
            set { cityName = value; }
        }

        public City() { }
    }

}
