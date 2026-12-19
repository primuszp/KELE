using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Soap;
using ZedGraph;

namespace Kele
{

     public partial class MainForm : Form
    {
        const int delta = 20; //mm
        const int epsilon = 5;
        const int radius = 5;
        byte[] SerialData = new byte[10];
        int SerialTicks = 0;
        bool OnSign = true;
        int NSign = 0;
        int section = 0;

        public class Measure
        {
            private int t;
            private double x, y;

            public double X
            {
                get { return x; }
                set { x = value; }
            }

            public double Y
            {
                get { return y; }
                set { y = value; }
            }

            public int T
            {
                get { return t; }
                set { t = value; }
            }
        }

        public class Point
        {
            private double x, y;

            public double X
            {
                get { return x; }
                set { x = value; }
            }

            public double Y
            {
                get { return y; }
                set { y = value; }
            }
        }
        
        public class Cross_Section
        {
            private int section;

            public int Section
            {
                get { return section; }
                set { section = value; }
            }

            public List<Point> points = new List<Point>();

            public int Count
            {
                get { return points.Count; }
            }
        }
        
        [Serializable]
        public class Save_Section
        {
            private int section;

            public int Section
            {
                get { return section; }
                set { section = value; }
            }

            public double[,] points;
        }

        public class Road
        {
            private string name;

            public List<Cross_Section> sections = new List<Cross_Section>();

            public string Name
            {
                get { return name; }
                set { name = value; }
            }

            public int Count
            {
                get { return sections.Count; }
            }
        }


        public Road road = new Road();
        public Cross_Section crossSection = new Cross_Section();
        public Save_Section save = new Save_Section();
 
        public List<Measure> mList = new List<Measure>();
        public List<Measure> PointList = new List<Measure>();
        public List<Cross_Section> sections = new List<Cross_Section>();

        private static double Speed(double time, double distance)
        {
            return (distance / time);
        }

        private void Processing()
        {
            List<Measure> TempList = new List<Measure>();

            bool first = false;
            int count = 0;

            PointList.Clear();

            foreach (Measure i in mList)
            {
                if (i.Y > delta)
                {
                    first = true;
                    TempList.Add(i);
                }
                else if(first == true)
                {
                    //double Time = Math.Abs(TempList[TempList.Count-1].T - TempList[0].T);

                    //foreach (Measure ii in TempList)
                    //{
                    //    ii.T = ii.T - TempList[0].T;
                    //    ii.X = (ii.T * Speed(Time, 250)) + count * 250;
                    //    PointList.Add(ii);
                    //}

                    Measure MyMeasure;

                    for (int j = 0; j < TempList.Count; j++)
                    {
                        {
                            TempList[j].X = (500.0 / (TempList.Count - 1)) * j;
                        }

                        MyMeasure = new Measure();
                        MyMeasure.X = TempList[j].X + (count * 500);
                        MyMeasure.Y = TempList[j].Y;
                        PointList.Add(MyMeasure);
                    }
                    TempList.Clear();
                    first = false;
                    count++;
                }
            }

            mList.Clear();
        
            save.points = new double[PointList.Count, 2];
            for (int i = 0; i < PointList.Count; i++)
            {
                save.points[i, 0] = PointList[i].X;
                save.points[i, 1] = PointList[i].Y;
            }
            save.Section = section;

            IFormatter formatter = new SoapFormatter();
            Stream stream = new FileStream("C:\\Kele\\" + tSTB_Section.Text + ".xml", FileMode.Create, FileAccess.Write, FileShare.None);
            formatter.Serialize(stream, save);
            stream.Close();
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private void GraphDraw(List<Measure> pList)
        {
            GraphPane myPane = fGraph.GraphPane;
            PointPairList list = new PointPairList();

            list.Clear();
            foreach (Measure i in pList)
            {
                double x = i.X;
                double y = i.Y;
                list.Add(x, y);
            }

            myPane.CurveList.Clear();

            LineItem myCurve = null;

            if (myCurve != null)
            {
                myCurve.Clear();
            }

            myCurve = myPane.AddCurve("Távolság (mm)", list, Color.Red, SymbolType.None);

            myPane.Title.Text = "Keresztszelvény "+section.ToString("000+00");
            myPane.XAxis.Title.Text = "Távolság (X)";
            myPane.YAxis.Title.Text = "Távolság (Y)";

            myPane.XAxis.MajorGrid.IsVisible = true;
            myPane.YAxis.MajorGrid.IsVisible = true;

            myPane.YAxis.Scale.Align = AlignP.Inside;
            // Manually set the axis range
            //myPane.YAxis.Scale.Min = -10;
            //myPane.YAxis.Scale.Max = 30;

            myPane.Chart.Fill = new Fill(Color.White, Color.LightGray, 45.0f);

            fGraph.AxisChange();
            fGraph.Invalidate();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            tStrip.Renderer = new Renderers.WindowsVistaRenderer();
            sStrip.Renderer = new Renderers.WindowsVistaRenderer();
            section = 0;
            Section_Increase(0);
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            GraphDraw(PointList);
            Section_Increase(25);            
        }

        private void tSB_Start_Click(object sender, EventArgs e)
        {
            tSTB_Section.Text=section.ToString("000+00");

            SerialTicks = 0;
            try
            {
                serialPort1.Open();
            }
            catch
            {
            }
            OnSign = true;
            NSign = 0;
            timer_Start.Start();
        }

        private void serialPort1_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            for (int i = 0; i < SerialData.Length; i++)
            {
                try
                {
                    SerialData[i] = (byte)serialPort1.ReadByte();
                }
                catch
                {
                }
            }

        }

        private int Distance(byte[] measure)
        {
            int n = 3;
            int D = 0;
            int dist = 0;
            int j = -1;
            int flag = 0;

            for (int i = measure.Length - n; i < measure.Length; i++)
            {
                if (flag == 0)
                {
                    if ((measure[i] & 0x01) == 0)
                    {
                        D = (measure[i] & 0xFE) >> 1;
                        flag = 1;
                    }
                }
                else
                {
                    if ((measure[i] & 0x01) == 1)
                    {
                        D |= ((measure[i] & 0xFE) << 6);
                        flag = 0;
                        j++;
                        if (j <= 10)
                        {
                            dist = D;
                            D = 0;
                        }
                    }
                }
            }
            return dist;
        }         
         private void ReadNow()
        {
             int myDist;
             myDist = Distance(SerialData);
             label1.Text = (myDist / 10).ToString();
             SerialTicks++;

             if (myDist < 200)
             {
                 if (!OnSign)
                 {
                     OnSign = true;
                     NSign++;
                     System.Media.SystemSounds.Beep.Play();
                 }
             }
             else
             {
                 OnSign = false;
             }
             
             Measure MyMeasure = new Measure();
             
             MyMeasure.Y = (double)myDist / 10.0;
             MyMeasure.T = SerialTicks;

             mList.Add(MyMeasure);

             if (NSign == 7)
             {
                 tSB_Stop_Click(this, null);
             }
            
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            ReadNow();
            return;
        
            Measure MyMeasure = new Measure();
            Random myRandom = new Random();
            MyMeasure.Y = 200 + myRandom.NextDouble() * 50;
            
            MyMeasure.T = SerialTicks;
            mList.Add(MyMeasure);

            SerialTicks++;
            if (SerialTicks > 100)
            {
                System.Media.SystemSounds.Beep.Play();
                SerialTicks = 0;
                MyMeasure = new Measure();
                MyMeasure.Y = 12;
                mList.Add(MyMeasure);
                NSign++;
                if (NSign == 7)
                {
                    tSB_Stop_Click(this, null);
                }
            }


        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                serialPort1.Close();
            }
            catch
            {
            }
        }

        private void tSB_Stop_Click(object sender, EventArgs e)
        {
            try
            {
                serialPort1.Close();
            }
            catch
            {
            }
            timer1.Stop();
            Processing();
            toolStripButton1_Click(this, null);            
        }

        private void timer_Start_Tick(object sender, EventArgs e)
        {
            System.Media.SystemSounds.Beep.Play();
            timer1.Start();
            timer_Start.Stop();
        }

        private void Section_Increase(int section_delta)
        {
            section += section_delta;
            tSTB_Section.Text = section.ToString("000+00");
        }
        private void tSB_p_Click(object sender, EventArgs e)
        {
            Section_Increase(25);
        }

        private void tSB_m_Click(object sender, EventArgs e)
        {
            Section_Increase(-25);
        }
    }
}