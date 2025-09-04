using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4JLSC_MauricioOsorio_04
{
    internal class Triangulo : Metodos
    {
        private double altura;
        private double baseTriangulo;

        //asignamos valores mediante el constructor

        public Triangulo(double altura,double baseTriangulo)
        {
            this.altura = altura;
            this.baseTriangulo = baseTriangulo;

        }


        //heredamos los metodos 


        public override string Descripcion()
        {

            return "La figura es un triangulo";

        }

        public override double Area()

        {
            double areaFigura = (baseTriangulo * altura) / 2;
            return areaFigura;
        }

    }
}
