using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_MauricioOsorio_04
{
    internal class Circulo : Metodos
    {

        //creamos los atributos de la clase

        private double radio;


        //constructor

        public Circulo(double radio)
        {
            this.radio = radio;
        }
        //heredamos los metodos de la clase metodos

        public override double Area()
        {
            double area = 3.1416 * (radio * radio);
            return area;
        }
        
        public override string Descripcion()
        {
            //nos da una descripcion del tipo de figura

            return "La figura es un circulo";
        }
    }
}
