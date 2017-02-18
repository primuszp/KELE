using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Windows.Forms;

namespace KELE
{
    class C_MeasuredPoint
    {
        int xpos = 0;           // Léptetőmotor pozíció. ~0.3 mm
        int laser_dist = 0;     // Lézer szenzor által mért ferde távolság, 0.1 mm dimenzióban.

        [A_FileAccess]
        public int XPos
        {
            get { return xpos; }
            set { xpos = value; }
        }

        [A_FileAccess]
        public int Laser_Dist
        {
            get { return laser_dist; }
            set { laser_dist = value; }
        }
    }

    class C_CalculatedPoint
    {
        double x = 0.0;         // X pozíció a 0 ponttól mérve, m-ben.
        double dz = 0.0;        // Z pozíció a 0 ponthoz képest, m-ben.

        public double X
        {
            get { return x; }
            set { x = value; }
        }
        public double DZ
        {
            get { return dz; }
            set { dz = value; }
        }
    }

    public enum Section_Format
    {
        None = 0,
        m = 1,
        Hm = 2,
        Km = 3,
    }

    class C_Measurement
    {
        int measurement_step = 0;
        int measurement_counter = 0;

        public int Measurement_Step
        {
            get { return measurement_step; }
            set { measurement_step = value; }
        }
        public int Measurement_Counter
        {
            get { return measurement_counter; }
            set { measurement_counter = value; }
        }
        
        double angle_Y = 0.0;
        double angle_X = 0.0;
        int angle_Y_measured = 0;
        int angle_X_measured = 0;

        int section = 0;
        double measuredlength = 3.5; //mérés hossza, m-ben
        Section_Format sectionformat = Section_Format.None;
        double h0 = 0.0;
        double x0 = 0.0;

        ArrayList measuredpoints = new ArrayList();
        ArrayList calculatedpoints_right = new ArrayList();
        ArrayList calculatedpoints_left = new ArrayList();

        /// <summary>
        /// Szelvényezési érték formátuma
        /// </summary>
        public Section_Format SectionFormat
        {
            get { return sectionformat; }
            set { sectionformat = value; }
        }
        /// <summary>
        /// Dőlésmérő Y adata, fokban (hosszirányú dőlés)
        /// </summary>
        [A_FileAccess]
        public double Angle_Y
        {
            get { return angle_Y; }
            set { angle_Y = value; }
        }
        /// <summary>
        /// Dőlésmérő X adata, fokban (keresztirányú dőlés)
        /// </summary>
        [A_FileAccess]
        public double Angle_X
        {
            get { return angle_X; }
            set { angle_X = value; }
        }
        /// <summary>
        /// Dőlésmérő Y adata, raw data (hosszirányú dőlés)
        /// </summary>
        [A_FileAccess]
        public int Angle_Y_Measured
        {
            get { return angle_Y_measured; }
            set { angle_Y_measured = value; }
        }
        /// <summary>
        /// Dőlésmérő X adata, raw data (keresztirányú dőlés)
        /// </summary>
        [A_FileAccess]
        public int Angle_X_Measured
        {
            get { return angle_X_measured; }
            set { angle_X_measured = value; }
        }
        /// <summary>
        /// Mérési pozíció szelvényértéke
        /// </summary>
        [A_FileAccess]
        public int Section
        {
            get { return section; }
            set { section = value; }
        }
        /// <summary>
        /// Szelvényérték formázva
        /// </summary>
        public string Section_Formatted
        {
            get
            {
                switch (sectionformat)
                {
                    case Section_Format.None:
                        return section.ToString("0.00");
                        break;
                    case Section_Format.m:
                        return section.ToString("0.00");
                        break;
                    case Section_Format.Hm:
                        return section.ToString("0+00.00");
                        break;
                    case Section_Format.Km:
                        return section.ToString("0+000.00");
                        break;
                    default:
                        return section.ToString("0.00");
                        break;
                }
            }
        }
        /// <summary>
        /// Mérőgerendán mért teljes hossz, m-ben
        /// </summary>
        public double MeasuredLength
        {
            get { return measuredlength; }
            set { measuredlength = value; }
        }
        /// <summary>
        /// Alátámasztás magassága m-ben
        /// </summary>
        public double H0
        {
            get { return h0; }
            set { h0 = value; }
        }
        /// <summary>
        /// Alátámasztás távolsága 0 ponttól m-ben
        /// </summary>
        public double X0
        {
            get { return x0; }
            set { x0 = value; }
        }

        [A_FileAccess]
        public ArrayList MeasuredPoints
        {
            get { return measuredpoints; }
            set { measuredpoints = value; }
        }

        [A_FileAccess]
        public ArrayList CalculatedPoints_Right
        {
            get { return calculatedpoints_right; }
            set { calculatedpoints_right = value; }
        }

        [A_FileAccess]
        public ArrayList CalculatedPoints_Left
        {
            get { return calculatedpoints_left; }
            set { calculatedpoints_left = value; }
        }

        public void CalculateMeasurements()
        {
            double alpha = angle_Y * Math.PI / 180.0;
            double f = 0.0; //ferde távolság)

            foreach (C_MeasuredPoint mP in MeasuredPoints)
            {
                C_CalculatedPoint cP = new C_CalculatedPoint();

            }

        }
    }
}
