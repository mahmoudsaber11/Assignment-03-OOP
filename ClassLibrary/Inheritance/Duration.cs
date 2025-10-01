using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassLibrary.Inheritance
{
    public class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        public Duration (int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;
        }

        public Duration (int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            int remaining = totalSeconds % 3600;

            Minutes = remaining / 60;
            Seconds = remaining % 60;
        }
        public override string ToString()
        {
            return $"Hours : {Hours}, Minutes : {Minutes} ,Seconds : {Seconds}";

        }
        public static Duration operator + (Duration d1, Duration d2)
        {
            return new Duration(d1.TotalSeconds() + d2.TotalSeconds());
        }
        public static Duration operator +(Duration d, int seconds )
        {
            return new Duration(d.TotalSeconds() + seconds);
        }

        public static Duration operator + (int seconds , Duration d)
        {
            return new Duration(seconds + d.TotalSeconds());
        }
        public static Duration operator ++ (Duration d)
        {
            return new Duration(d.TotalSeconds() + 1);
        }
        public static Duration operator --(Duration d)
        {
            return new Duration(d.TotalSeconds() - 1);
        }
        public static Duration operator - (Duration d1 , Duration d2)
        {
            return new Duration (d1.TotalSeconds() - d2.TotalSeconds());
        }
        public static bool operator >(Duration d1, Duration d2)
        {
            return d1.TotalSeconds() > d2.TotalSeconds();
        }
        public static bool operator <(Duration d1, Duration d2)
        {
            return d1.TotalSeconds() < d2.TotalSeconds();
        }



        private int TotalSeconds()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;

        }

    }
}
