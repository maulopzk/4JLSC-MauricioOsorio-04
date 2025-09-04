using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_MauricioOsorio_04
{
    internal class Cuadrilatero : Metodos
    {
        //creamos los atributos del objeto cuadrilatero

        private double altura;
        private double baseCuadrilatero;



        public Cuadrilatero(double altura, double baseCuadrilatero)
        {
            this.altura = altura;
            this.baseCuadrilatero = baseCuadrilatero;

        }

        //heredamos los metodos 

        public override string Descripcion()
        {

            return "La figura es un cuadrilatero";

        }

        public override double Area()

        {
            double areaFigura = baseCuadrilatero * altura;
            return areaFigura;
        }
        



    }
}
