using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Reflection;
using System.Windows.Forms;

namespace KELE
{
    class C_Project
    {
        public bool Demo = false;

        string filename = "";
        public string FileName
        {
            get { return filename; }
            set { filename = value; }
        }

        string projectpath = "";
        public string ProjectPath
        {
            get { return projectpath; }
            set { projectpath = value; }
        }

        ArrayList measurements = new ArrayList();

        string roadname = "Próba út";
        int sectiondistance = 25;

        [A_FileAccess]
        public string RoadName
        {
            get { return roadname; }
            set { roadname = value; }
        }

        [A_FileAccess]
        public int SectionDistance
        {
            get { return sectiondistance; }
            set { sectiondistance = value; }
        }

        [A_FileAccess]
        public ArrayList Measurements
        {
            get { return measurements; }
            set { measurements = value; }
        }

        public bool Save()
        {
            if (!File.Exists(FileName))
            {
                return false;
            }

            string _bakfilename = Path.GetFileNameWithoutExtension(FileName) + ".bak";

            File.Copy(FileName, _bakfilename, true);
            StreamWriter Writer;

            try
            {
                Writer = new StreamWriter(FileName, false, Encoding.Default);
            }
            catch
            {
                return false;
            }

            Writer.WriteLine("Project");
            Writer.WriteLine("{");
            CLASS.WriteToFile(Writer, this, 1);
            Writer.WriteLine("}");

            //foreach (C_Measurement myMeasurement in Measurements)
            //{
            //    Writer.WriteLine("Measurement");
            //    Writer.WriteLine("{");
            //    CLASS.WriteToFile(Writer, myMeasurement, 1);
            //    Writer.WriteLine("}");
            //}

            Writer.Close();
            
            return true;
        }

        public bool SaveAs()
        {
            SaveFileDialog _Dialog = new SaveFileDialog();

            if (Directory.Exists(ProjectPath))
                _Dialog.InitialDirectory = ProjectPath;
            else
                _Dialog.InitialDirectory = Application.StartupPath;

            _Dialog.RestoreDirectory = true;
            _Dialog.OverwritePrompt = true;
            _Dialog.Title = "Project mentése másként";
            _Dialog.AutoUpgradeEnabled = true;
            _Dialog.AddExtension = true;
            _Dialog.DefaultExt = "kele";
            _Dialog.Filter = "Kele project (*.kele) | *.kele";

            DialogResult _Result = _Dialog.ShowDialog();

            if (_Result == DialogResult.OK)
            {
                ProjectPath = Path.GetDirectoryName(_Dialog.FileName);
                FileName = _Dialog.FileName;

                StreamWriter _writer = new StreamWriter(FileName, false, Encoding.Default);
                _writer.WriteLine("KELE Project");
                _writer.Close();
                return Save();
            }
            else
            {
                return false;
            }
        }

        public bool Open()
        {
            if (!File.Exists(FileName))
            {
                return false;
            }

            StreamReader Reader;
            try
            {
                Reader = new StreamReader(FileName, Encoding.Default);
            }
            catch
            {
                return false;
            }

            string rText = "";  //beolvasott sor
            string rData = "";  //adat típusa
            string rValue = ""; //adat értéke

            while ((rText = Reader.ReadLine()) != null)
            {
                rText = rText.Replace("\t", "");
                rText = rText.Replace(" ", "");

                //if (rText == "PointGroup")
                //{
                //    C_PointGroup newPointGroup = new C_PointGroup();
                //    CLASS.ReadFromFile(Reader, newPointGroup);
                //    PointGroupList.Add(newPointGroup);
                //}
                //else
                switch (rText)
                {
                    case "Project":
                        CLASS.ReadFromFile(Reader, this);
                        break;
                }
            }

            return true;
        }

        public bool OpenAs()
        {
            OpenFileDialog _Dialog = new OpenFileDialog();

            if (Directory.Exists(ProjectPath))
                _Dialog.InitialDirectory = ProjectPath;
            else
                _Dialog.InitialDirectory = Application.StartupPath;

            _Dialog.RestoreDirectory = true;
            _Dialog.Title = "KELE Project megnyitása";
            _Dialog.AutoUpgradeEnabled = true;
            _Dialog.DefaultExt = "kele";
            _Dialog.Filter = "KELE Project (*.kele) | *.kele";

            DialogResult _Result = _Dialog.ShowDialog();

            if (_Result == DialogResult.OK)
            {
                ProjectPath = Path.GetDirectoryName(_Dialog.FileName);
                FileName = _Dialog.FileName;
                return Open();
            }

            return false;
        }
    }
}
