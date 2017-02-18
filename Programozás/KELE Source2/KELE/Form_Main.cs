using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;

namespace KELE
{
    public partial class Form_Main : Form
    {
        string serialString = "";
        bool serialString_Changed = false;

        C_Project Project = new C_Project();
        C_Measurement tempMeasurement = new C_Measurement();

        List<int> angle_y_temp = new List<int>();
        
        public Form_Main()
        {
            InitializeComponent();
        }

        private void toolStripButton_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void toolStripButton_Command(object sender, EventArgs e)
        {
            if (sender.GetType() == typeof(ToolStripButton))
            {
                string CommandString = ((ToolStripButton)sender).Tag.ToString();

                switch(CommandString)
                {
                    case "Project_New":
                        break;
                    case "Project_Open":
                        break;
                    case "Project_Save":
                        break;
                    case "Measure_Scan":
                        break;
                    case "RefreshPorts":
                        RefreshPorts();
                        break;
                    default:
                        break;
                }
            }
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            toolStripComboBox_COMPorts.Items.Add("COM1");
            toolStripComboBox_COMPorts.Items.Add("COM2");
            toolStripComboBox_COMPorts.Items.Add("COM3");
            toolStripComboBox_COMPorts.SelectedIndex = 0;

            toolStripComboBox_BaudRate.Items.Add("4800");
            toolStripComboBox_BaudRate.Items.Add("9600");
            toolStripComboBox_BaudRate.Items.Add("19200");
            toolStripComboBox_BaudRate.Items.Add("38400");
            toolStripComboBox_BaudRate.Items.Add("57600");
            toolStripComboBox_BaudRate.Items.Add("115200");
            toolStripComboBox_BaudRate.SelectedIndex = 1;
        }

        private void toolStripButton_Connect_Click(object sender, EventArgs e)
        {
            if (serialPort_Main.IsOpen)
            {
                serialPort_Main.Close();
                return;
            }

            try
            {
                serialPort_Main.PortName = toolStripComboBox_COMPorts.SelectedItem.ToString();
            }
            catch
            {
                MessageBox.Show("Port neve nem megfelelő!", "KELE hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                serialPort_Main.BaudRate = Convert.ToInt32(toolStripComboBox_BaudRate.Text);
            }
            catch
            {
                MessageBox.Show("Baud Rate értéke nem megfelelő!", "KELE hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                serialPort_Main.NewLine = "\n";
                serialPort_Main.Open();
            }
            catch
            {
                MessageBox.Show("Soros port megnyitási hiba!", "KELE hiba", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            toolStripButton_Connect.Image = Properties.Resources.USB_Connected;

        }

        private void toolStripComboBox_BaudRate_TextUpdate(object sender, EventArgs e)
        {
        }

        private void toolStripComboBox_BaudRate_Leave(object sender, EventArgs e)
        {
        }

        private void toolStripButton_Project_Save_Click(object sender, EventArgs e)
        {
            if (Project.Save())
            {
            }
            else
            {
                Project.SaveAs();
            }
        }

        private void toolStripButton_Project_SaveAs_Click(object sender, EventArgs e)
        {
            Project.SaveAs();
        }

        private void toolStripComboBox_BaudRate_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        private void toolStripButton__Project_Open_Click(object sender, EventArgs e)
        {
            Project.OpenAs();
            TextBox_RoadName.Text = Project.RoadName;
            toolStripButton_SectionDistance.Text = "Szelvénytáv: " + Project.SectionDistance.ToString() + " m";
            toolStripComboBox_Section.Items.Clear();
            foreach (C_Measurement myMeasurement in Project.Measurements)
            {
                toolStripComboBox_Section.Items.Add(myMeasurement.Section_Formatted);
            }
        }

        private void toolStripButton_SectionDistance_Click(object sender, EventArgs e)
        {
            Form_SectionDistance dialogForm = new Form_SectionDistance(Project.SectionDistance);
            dialogForm.StartPosition = FormStartPosition.Manual;
            Point newPos = new Point(MousePosition.X - dialogForm.Width / 2, MousePosition.Y - dialogForm.Height / 2);
            dialogForm.Location = newPos;

            if (dialogForm.ShowDialog() == DialogResult.OK)
            {
                Project.SectionDistance = dialogForm.SectionDistance;
                toolStripButton_SectionDistance.Text = "Szelvénytáv: " + Project.SectionDistance.ToString() + " m";
            }
        }

        private void TextBox_RoadName_TextChanged(object sender, EventArgs e)
        {
            Project.RoadName = TextBox_RoadName.Text;
        }

        private void tabPage_Settings_Enter(object sender, EventArgs e)
        {
            
        }

        private void RefreshPorts()
        {
            if (serialPort_Main.IsOpen)
            {
                serialPort_Main.Close();
            }

            string[] portnames = SerialPort.GetPortNames();
            toolStripComboBox_COMPorts.Items.Clear();
            foreach (string portname in portnames)
            {
                toolStripComboBox_COMPorts.Items.Add(portname);
            }

            if (toolStripComboBox_COMPorts.Items.Count > 0) toolStripComboBox_COMPorts.SelectedIndex = 0;

            toolStripButton_Connect.Image = Properties.Resources.USB;

        }

        private void serialPort_Main_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            string s = serialPort_Main.ReadLine();
            serialString_Changed = true;
            serialString = s;

            C_MeasuredPoint newPoint = null;

            if (s[0] == '#')
            {
                if (tempMeasurement.Measurement_Step == 7)
                {
                    newPoint = new C_MeasuredPoint();
                    for (int i = 0; i < s.Length; i++)
                    {
                        if (s[i] == 'X')
                        {
                            string Hex = s.Substring(i + 1, 4);
                            int x = CLASS.getint(Hex);
                            newPoint.XPos = x;
                        }
                        if (s[i] == 'L')
                        {
                            string H_Hex = s.Substring(i + 1, 2);
                            string L_Hex = s.Substring(i + 3, 2);
                            byte High = (byte)CLASS.getint(H_Hex);
                            byte Low = (byte)CLASS.getint(L_Hex);
                            int Laser = 0;
                            bool Div = false;

                            High >>= 1;
                            Low >>= 1;

                            if ((High & 0x01) == 1)
                            {
                                Div = true;
                            }
                            else
                            {
                                Div = false;
                            }

                            High >>= 1;

                            if (Div)
                            {
                                Low += 128;
                            }

                            Laser = High;
                            Laser <<= 8;
                            Laser += Low;
                            
                            newPoint.Laser_Dist = Laser;
                            if (Laser > 110) tempMeasurement.MeasuredPoints.Add(newPoint);
                            ;
                        }
                    }
                }

                if (tempMeasurement.Measurement_Step == 3)
                {
                    for (int i = 0; i < s.Length; i++)
                    {
                        if (s[i] == 'I')
                        {
                            string Hex = s.Substring(i + 1, 4);
                            int angley = CLASS.getint(Hex);
                            angle_y_temp.Add(angley);
                            if (angle_y_temp.Count >= 20)
                            {
                                tempMeasurement.Measurement_Step = 4;
                            }
                        }
                    }
                }

            }
            else if (s == "END")
            {
                tempMeasurement.Measurement_Step = 8;
            }
        }

        private void toolStripButton_Section_New_Click(object sender, EventArgs e)
        {
            tempMeasurement = new C_Measurement();
            tempMeasurement.SectionFormat = Section_Format.Hm;

            if (Project.Measurements.Count > 0)
            {
                C_Measurement myMeasurement = Project.Measurements[Project.Measurements.Count - 1] as C_Measurement;
                tempMeasurement.Section = myMeasurement.Section + Project.SectionDistance;
            }
            else
            {
                tempMeasurement.Section = 0;
            }

            toolStripComboBox_Section.Text = tempMeasurement.Section_Formatted;
        }

        private void timer_Measurement_Tick(object sender, EventArgs e)
        {
            byte[] b = new byte[1];

            if (tempMeasurement.Measurement_Step > 0)
            {
                if (progressBar_Scan.Value < progressBar_Scan.Maximum)
                {
                    progressBar_Scan.Value++;
                }
            }

            switch (tempMeasurement.Measurement_Step)
            {
                case 0:
                    progressBar_Scan.Value = 0;
                    progressBar_Scan.Visible = true;
                    timer_Measurement.Interval = 1000;
                    tempMeasurement.Measurement_Step = 1;
                    break;
                case 1: //Dőlésmérő bekapcsol
                    if (!serialPort_Main.IsOpen) serialPort_Main.Open();
                    toolStripLabel_Inclinometer.Text = "Dőlés: ----";
                    b[0] = 3;
                    serialPort_Main.Write(b, 0, 1);
                    tempMeasurement.Measurement_Step = 2;
                    break;
                case 2: //Dőlésmérő kiolvas
                    if (!serialPort_Main.IsOpen) serialPort_Main.Open();
                    b[0] = 6;
                    serialPort_Main.Write(b, 0, 1);
                    tempMeasurement.Measurement_Step = 3;
                    break;
                case 3: //Várakozás dőlésmérés befejezésére
                    break;
                case 4: //Dőlésmérő kikapcsol
                    b[0] = 4;
                    serialPort_Main.Write(b, 0, 1);
                    int mean = 0;
                    for (int i = 0; i < angle_y_temp.Count; i++)
                    {
                        mean += angle_y_temp[i];
                    }
                    if (angle_y_temp.Count > 0)
                    {
                        mean /= (angle_y_temp.Count);
                    }
                    tempMeasurement.Angle_Y_Measured = mean;
                    angle_y_temp.Clear();
                    toolStripLabel_Inclinometer.Text = "Dőlés: " + tempMeasurement.Angle_Y_Measured.ToString();
                    tempMeasurement.Measurement_Step = 5;
                    break;
                case 5: //Távmérő bekapcsol
                    b[0] = 1;
                    serialPort_Main.Write(b, 0, 1);
                    tempMeasurement.Measurement_Step = 6;
                    break;
                case 6: //SCAN indít
                    b[0] = 100;
                    serialPort_Main.Write(b, 0, 1);
                    tempMeasurement.Measurement_Step = 7;
                    break;
                case 7: //Várakozás SCAN végére
                    break;
                case 8: //Vége
                    timer_Measurement.Stop();
                    toolStripButton_Measure_Ok.Enabled = true;
                    toolStripButton_Measure_Cancel.Enabled = true;
                    progressBar_Scan.Visible = false;
                    Graph_Refresh();
                    break;
                default:
                    break;
            }
        }

        private void toolStripButton_Measure_Ok_Click(object sender, EventArgs e)
        {
            Project.Measurements.Add(tempMeasurement);
            ;
            toolStripButton_Measure_Ok.Enabled = false;
            toolStripButton_Measure_Cancel.Enabled = false;
        }

        private void Combo_Section_Refresh()
        {
            toolStripComboBox_Section.Items.Clear();
            foreach (C_Measurement myMeasurement in Project.Measurements)
            {
                toolStripComboBox_Section.Items.Add(myMeasurement.Section_Formatted);
            }
        }

        private void toolStripButton_Measure_Cancel_Click(object sender, EventArgs e)
        {
            toolStripButton_Measure_Ok.Enabled = false;
            toolStripButton_Measure_Cancel.Enabled = false;
        }

        private void toolStripButton_Measure_Scan_Click(object sender, EventArgs e)
        {
            tempMeasurement.Measurement_Counter = 0;
            tempMeasurement.Measurement_Step = 0;
            tempMeasurement.MeasuredPoints.Clear();
            timer_Measurement.Start();
        }

        void Graph_Refresh()
        {
            if (tempMeasurement != null && tempMeasurement.MeasuredPoints.Count > 0)
            {
                graph_Section.GraphPane.CurveList.Clear();
                int n = tempMeasurement.MeasuredPoints.Count;
                double[] X = new double[n];
                double[] Y = new double[n];
                double xmax = 0.0;

                int i = 0;
                foreach (C_MeasuredPoint myPoint in tempMeasurement.MeasuredPoints)
                {
                    X[i] = (double)myPoint.XPos;
                    Y[i] = (double)myPoint.Laser_Dist;
                    xmax = X[i];
                    i++;
                }

                graph_Section.GraphPane.AddCurve("Mérés", X, Y, Color.Red, ZedGraph.SymbolType.None);
                graph_Section.GraphPane.XAxis.Scale.Min = 0;
                graph_Section.GraphPane.XAxis.Scale.Max = xmax;
                graph_Section.GraphPane.XAxis.Scale.MinAuto = false;
                graph_Section.GraphPane.XAxis.Scale.MaxAuto = false;
                graph_Section.GraphPane.YAxis.Scale.IsReverse = true;
                graph_Section.GraphPane.YAxis.Scale.Min = 0;
                graph_Section.GraphPane.YAxis.Scale.Max = 4000;
                graph_Section.GraphPane.YAxis.Scale.MinAuto = false;
                graph_Section.GraphPane.YAxis.Scale.MaxAuto = false;

                graph_Section.GraphPane.AxisChange();
                graph_Section.Refresh();

            }
        }

        private void toolStripButton_MoveToStart_Click(object sender, EventArgs e)
        {
            byte[] b = new byte[1];
            b[0] = 101;
            serialPort_Main.Write(b, 0, 1);
        }

        private void timer_SerialReader_Tick(object sender, EventArgs e)
        {
            if (serialString_Changed)
            {
                serialString_Changed = false;
                toolStripLabel_SerialString.Text = serialString;
            }
        }

        private void toolStripButton_ChangeSection_Click(object sender, EventArgs e)
        {
            if (tempMeasurement == null) return;

            Form_Section myDialog = new Form_Section();
            myDialog.Section = tempMeasurement.Section;
            if (myDialog.ShowDialog() == DialogResult.OK)
            {
                tempMeasurement.Section = myDialog.Section;
                toolStripComboBox_Section.Text = tempMeasurement.Section_Formatted;
            }
        }
    }
}
