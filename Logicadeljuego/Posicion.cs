using System;
using System.Collections.Generic;
using System.Text;

namespace Logicadeljuego
{
    public class Posicion //casilla en el tablero
    {
        public int Row {  get; }

        public int Column { get; }

        public Posicion(int row, int column)
        {
            Row = row;
            Column = column;
        }

        public Player SquareColor()
        {
            if ((Row + Column) % 2 == 0)
            {
                return Player.blanco;
            }

            return Player.negro;
        }

        public override bool Equals(object obj)
        {
            return obj is Posicion posicion &&
                   Row == posicion.Row &&
                   Column == posicion.Column;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Row, Column);
        }

        public static bool operator ==(Posicion left, Posicion right) // comparar posiciones
        {
            return EqualityComparer<Posicion>.Default.Equals(left, right);
        }

        public static bool operator !=(Posicion left, Posicion right) //comparar posiciones
        {
            return !(left == right);
        }

    }
}
