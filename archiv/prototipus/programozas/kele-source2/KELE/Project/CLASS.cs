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
    public interface I_CloneableItem
    {
        object NewObject();
    }

    public class A_CanClone : Attribute
    {
    }

    public class A_FileAccess : Attribute
    {
    }
    
    public static class CLASS
    {
        public static object GetNewObject(string ObjectType)
        {
            //if (ObjectType == "C_Layer") return new C_Layer();
            //if (ObjectType == "C_Layer_TIN") return new C_Layer_TIN();
            //if (ObjectType == "C_SubLayer_Point") return new C_SubLayer_Point(null);
            //if (ObjectType == "C_SubLayer_Line") return new C_SubLayer_Line(null);
            //if (ObjectType == "C_SubLayer_Triangle") return new C_SubLayer_Triangle(null);
            //if (ObjectType == "C_Point_3Dex") return new C_Point_3Dex();

            return null;
        }

        public static bool WriteToFile(StreamWriter Writer, object Target, int Level)
        {
            if (Target == null) return false;

            PropertyInfo[] PropertyInfoList;
            Type TargetType = Target.GetType();

            PropertyInfoList = TargetType.GetProperties();

            foreach (PropertyInfo myPropertyInfo in PropertyInfoList)
            {
                string wText = "";  //kiírandó sor
                string wData = "";  //adat típusa
                string wValue = ""; //adat értéke

                object[] CAttrib = myPropertyInfo.GetCustomAttributes(true);

                bool GoForIt = false;
                foreach (object myAttrib in CAttrib)
                {
                    if (myAttrib.GetType() == typeof(A_FileAccess))
                    {
                        GoForIt = true;
                        break;
                    }
                }

                if (GoForIt)
                {
                    if (myPropertyInfo.PropertyType.Name == "ArrayList")
                    {
                        ArrayList myList = (ArrayList)myPropertyInfo.GetValue(Target, null);
                        for (int i = 0; i < myList.Count; i++)
                        {
                            wData = myList[i].GetType().Name;
                            wValue = myPropertyInfo.Name;
                            for (int ii = 0; ii < Level; ii++)
                            {
                                Writer.Write("\t");
                            }
                            wText = wData + " : " + wValue;
                            Writer.WriteLine(wText);
                            for (int ii = 0; ii < Level; ii++)
                            {
                                Writer.Write("\t");
                            }
                            Writer.WriteLine("{");

                            WriteToFile(Writer, myList[i], Level + 1);
                            
                            for (int ii = 0; ii < Level; ii++)
                            {
                                Writer.Write("\t");
                            }
                            Writer.WriteLine("}");
                        }
                    }
                    else
                    {
                        wData = myPropertyInfo.Name;
                        if (myPropertyInfo.PropertyType == typeof(double))
                        {
                            double v = (double)myPropertyInfo.GetValue(Target, null);
                            wValue = v.ToString("0.00");
                        }
                        else
                        {
                            wValue = myPropertyInfo.GetValue(Target, null).ToString();
                        }
                        wText = wData + " = " + wValue;
                        for (int i = 0; i < Level; i++)
                        {
                            Writer.Write("\t");
                        }
                        Writer.WriteLine(wText);
                        ;
                    }
                }
            }

            return true;
        }

        public static bool ReadFromFile(StreamReader Reader, object Target)
        {
            if (Target == null) return false;

            PropertyInfo[] PropertyInfoList;
            Type TargetType = Target.GetType();

            PropertyInfoList = TargetType.GetProperties();

            string rText = "";  //beolvasott sor
            string rData = "";  //adat típusa
            string rValue = ""; //adat értéke
            byte space_enabled = 0;

            while ((rText = Reader.ReadLine()) != null)
            {
                rText = rText.TrimStart(' ', '\t');

                string nText = "";
                for (int i = 0; i < rText.Length; i++)
                {
                    switch (rText[i])
                    {
                        case '=':
                            nText += '=';
                            space_enabled = 1;
                            break;
                        case '\t':
                            break;
                        case ' ':
                            if (space_enabled == 1)
                            {
                                space_enabled = 2;
                            }
                            else if (space_enabled == 2)
                            {
                                nText += ' ';
                            }
                            break;
                        case '.':
                        case ',':
                            nText += System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;
                            break;
                        default:
                            nText += rText[i];
                            break;
                    }
                }

                //Ha nem megjegyzéssor és nem a blokk eleje
                if (nText.StartsWith("//") == false && nText != "{")
                {
                    //Ha }-t olvasok be, vége az objektumnak
                    if (nText == "}")
                    {
                        return true;
                    }

                    //Ha a beolvasott sor tartalmaz :-ot, akkor ArrayList lesz
                    if (nText.Contains(":"))
                    {
                        string rType = "";
                        string rArray = "";
                        
                        bool bArray = false;
                        for (int i = 0; i < nText.Length; i++)
                        {
                            switch (nText[i])
                            {
                                case ':':
                                    bArray = true;
                                    break;
                                default:
                                    if (bArray) rArray += nText[i];
                                    else rType += nText[i];
                                    break;
                            }
                        }

                        //Kikeresem a megfelelő adattagot (tulajdonságot)
                        foreach (PropertyInfo myPropertyInfo in PropertyInfoList)
                        {
                            if (myPropertyInfo.Name == rArray && myPropertyInfo.PropertyType.Name == "ArrayList") //Megvan az elmentett tulajdonság
                            {
                                ArrayList newArray = null;
                                if (myPropertyInfo.GetValue(Target, null) == null)
                                {
                                    newArray = new ArrayList();
                                    myPropertyInfo.SetValue(Target, newArray, null);
                                }
                                else
                                {
                                    newArray = (ArrayList)myPropertyInfo.GetValue(Target, null);
                                }

                                object newItem = GetNewObject(rType);

                                if (newItem != null)
                                {
                                    ReadFromFile(Reader, newItem);
                                    newArray.Add(newItem);
                                }
                            }
                        }
                    }
                    else if (nText.Contains("=")) //Ha nincs :, de van =, akkor egyszerű tulajdonság
                    {
                        rData = "";
                        rValue = "";
                        bool bValue = false;
                        for (int i = 0; i < nText.Length; i++)
                        {
                            switch (nText[i])
                            {
                                case '=':
                                    bValue = true;
                                    break;
                                default:
                                    if (bValue) rValue += nText[i];
                                    else rData += nText[i];
                                    break;
                            }
                        }

                        //Kikeresem a megfelelő adattagot (tulajdonságot)
                        foreach (PropertyInfo myPropertyInfo in PropertyInfoList)
                        {
                            if (myPropertyInfo.Name == rData) //Megvan az elmentett tulajdonság
                            {
                                if (myPropertyInfo.PropertyType == typeof(Boolean))
                                {
                                }
                                else if (myPropertyInfo.PropertyType == typeof(Byte))
                                {
                                    myPropertyInfo.SetValue(Target, Convert.ToByte(rValue), null);
                                }
                                else if (myPropertyInfo.PropertyType == typeof(double))
                                {
                                    myPropertyInfo.SetValue(Target, Convert.ToDouble(rValue), null);
                                }
                                else if (myPropertyInfo.PropertyType == typeof(int))
                                {
                                    myPropertyInfo.SetValue(Target, Convert.ToInt32(rValue), null);
                                }
                                else if (myPropertyInfo.PropertyType == typeof(string))
                                {
                                    myPropertyInfo.SetValue(Target, rValue, null);
                                }
                                break;
                            }
                        }
                    }
                }
            }
            return true;
        }


        public static bool Clone(object ClassFrom, object ClassTo)
        {
            PropertyInfo[] PropertyInfoFrom;
            PropertyInfo[] PropertyInfoTo;
            Type TypeFrom = ClassFrom.GetType();
            Type TypeTo = ClassTo.GetType();

            if (ClassFrom == null || ClassTo == null || ClassFrom == ClassTo)
            {
                return false;
            }

            PropertyInfoFrom = TypeFrom.GetProperties();
            PropertyInfoTo = TypeTo.GetProperties();

            foreach (PropertyInfo myPropertyInfoFrom in PropertyInfoFrom)
            {
                object[] CAttribFrom = myPropertyInfoFrom.GetCustomAttributes(true);

                bool GoForIt = false;
                foreach (object myAttrib in CAttribFrom)
                {
                    if (myAttrib.GetType() == typeof(A_CanClone))
                    {
                        GoForIt = true;
                        break;
                    }
                }
                
                if (GoForIt)
                {
                    foreach (PropertyInfo myPropertyInfoTo in PropertyInfoTo)
                    {
                        if (myPropertyInfoFrom.Name == myPropertyInfoTo.Name)
                        {
                            if (myPropertyInfoFrom.PropertyType.Name == "ArrayList")
                            {
                                ArrayList ptr_Array = myPropertyInfoFrom.GetValue(ClassFrom, null) as ArrayList;
                                ArrayList newArray = new ArrayList();
                                myPropertyInfoTo.SetValue(ClassTo, newArray, null);
                                for (int i = 0; i < ptr_Array.Count; i++)
                                {
                                    object newItem = ((I_CloneableItem)ptr_Array[i]).NewObject();
                                    CLASS.Clone(ptr_Array[i], newItem);
                                    newArray.Add(newItem);
                                }
                            }
                            else
                            {
                                myPropertyInfoTo.SetValue(ClassTo, myPropertyInfoFrom.GetValue(ClassFrom, null), null);
                            }
                        }
                    }
                }
            }
            return true;
        }
        public static int getint(string hex)
        {
            int a = 0; double n = 0.0; int j = -1;
            for (int i = hex.Length - 1; i >= 0; i--)
            {
                j++;
                switch (hex[i])
                {
                    case '0':
                        n = 0.0;
                        break;
                    case '1':
                        n = 1.0;
                        break;
                    case '2':
                        n = 2.0;
                        break;
                    case '3':
                        n = 3.0;
                        break;
                    case '4':
                        n = 4.0;
                        break;
                    case '5':
                        n = 5.0;
                        break;
                    case '6':
                        n = 6.0;
                        break;
                    case '7':
                        n = 7.0;
                        break;
                    case '8':
                        n = 8.0;
                        break;
                    case '9':
                        n = 9.0;
                        break;
                    case 'A':
                        n = 10.0;
                        break;
                    case 'B':
                        n = 11.0;
                        break;
                    case 'C':
                        n = 12.0;
                        break;
                    case 'D':
                        n = 13.0;
                        break;
                    case 'E':
                        n = 14.0;
                        break;
                    case 'F':
                        n = 15.0;
                        break;
                    default:
                        return -1;
                }
                a += (int)(n * Math.Pow(16.0, j));
            }
            return a;
        }

    }
}
