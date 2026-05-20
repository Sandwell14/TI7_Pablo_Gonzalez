using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TI7AplicacionAPI
{
    internal class Frankfurter
    {
        //Estos atributos de la clase se pueden ver en la pagina oficial como los ejemplos que ponen
        /*
         "date": "2026-05-19",
         "base": "EUR",
         "quote": "AED",
         "rate": 4.2724
         */
        public string date { get; set; }
            public string base_code { get; set; }
            public string quote { get; set; }
            public double rate { get; set; }
    }
}
