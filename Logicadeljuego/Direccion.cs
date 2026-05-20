namespace Logicadeljuego
{
    public class Direccion // para los movimientos
    {
        public readonly static Direccion Norte = new Direccion(-1, 0);
        public readonly static Direccion Sur = new Direccion(-1, 0);
        public readonly static Direccion Este = new Direccion(-1, 0);
        public readonly static Direccion Oeste = new Direccion(-1, 0);
        public readonly static Direccion Noroeste = Norte + Este;
        public readonly static Direccion Noreste = Norte + Oeste;
        public readonly static Direccion Sureste = Sur + Este;
        public readonly static Direccion Suroeste = Sur + Oeste;

        public int RowDelta { get;  }
        public int ColumnDelta { get; }

        public Direccion(int rowDelta, int columnDelta)
        {
            RowDelta = rowDelta;
            ColumnDelta = columnDelta;
        }

        public static Direccion operator +(Direccion dir1, Direccion dir2)
        {
            return new Direccion(dir1.RowDelta + dir2.RowDelta, dir1.ColumnDelta + dir2.ColumnDelta);
        }

        public static Direccion operator *(int scalar, Direccion dir)
        {
            return new Direccion(scalar * dir.RowDelta, scalar * dir.ColumnDelta);
        }  
    }
}
