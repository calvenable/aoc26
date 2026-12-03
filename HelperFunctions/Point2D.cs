using System;
using System.Collections.Generic;
using System.Text;

namespace HelperFunctions
{
    public class Point2D
    {
        public int x, y;

        public Point2D(int x = 0, int y = 0)
        {
            this.x = x;
            this.y = y;
        }

        public Point2D Add(Point2D other)
        {
            return new Point2D(this.x + other.x, this.y + other.y);
        }

        public Point2D Subtract(Point2D other)
        {
            return new Point2D(this.x - other.x, this.y - other.y);
        }

        public Point2D Multiply(Point2D other)
        {
            return new Point2D(this.x * other.x, this.y * other.y);
        }

        public Point2D Flip()
        {
            return new Point2D(this.y, this.x);
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Point2D);
        }

        public bool Equals(Point2D? obj)
        {
            return obj != null && obj.x == x && obj.y == y;
        }

        public override int GetHashCode()
        {
            return x.GetHashCode() ^ y.GetHashCode();
        }

        public override string ToString()
        {
            return "(" + x + "," + y + ")";
        }
    }
}
