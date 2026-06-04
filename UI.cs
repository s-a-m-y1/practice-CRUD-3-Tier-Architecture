using Class_LabraryBase_Business_Layer;
using DataAccess_leyar;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace UI_Leyar
{
    internal class UI
    {

        static void Test_Find(int Id)
        {
            busines newFind = busines.Find(Id);
            if (newFind != null)
            {
                Console.WriteLine($"ID :{Id} ");
                Console.WriteLine($"FirstName :{newFind.FirstName} ");
                Console.WriteLine($"LastName :{newFind.LastName} ");
                Console.WriteLine($"Email :{newFind.Email} ");
                Console.WriteLine($"Phone :{newFind.Phone} ");
                Console.WriteLine($"Adderss :{newFind.Adderss} ");
                Console.WriteLine($"DateTime :{newFind.DateTime} ");
                Console.WriteLine($"CountryID :{newFind.CountryID} ");
                Console.WriteLine($"ImgPath :{newFind.ImgPath} ");


            }

            else
            {
                Console.WriteLine($"Not Found :) >> {Id}");

            }
        }

        static void testAdd()
        {

            busines add =new busines();
            add.FirstName = "samy";
            add.LastName = "dandn";
            add.Email = "sam858y@gmail.com";
            add.Phone = "2525444444";
            add.Adderss = "777dsd";
            add.DateTime = DateTime.Now;
            add.ImgPath = "c:fdfd/fdf/fdfd/dgg/koko";
            add.CountryID =6;
            if (add.Save())
            {
                Console.WriteLine($"Susess::{add.ID}");
            }
            else
            {

                Console.WriteLine("eRROIR");
            }
        }
        static void Test_UPdate(int ID)
        {
            busines Up =  busines.Find(ID);
            if(Up!=null)
            {
                Up.FirstName = "samsemo";
                Up.LastName = "FF";
                Up.Email = "dsadad";
                Up.Phone = "12545150";
                Up.Adderss = "dfsdfdsf5245";
                Up.DateTime = DateTime.Now;
                Up.CountryID = 6;
                Up.ImgPath = "fdffd/fd/gdfg/dfg/fdg/fgf/gd/gf/ddg/dg/df/gfd/h";


            }
         
          
            if(Up.Save())
            {
                Console.WriteLine($"Sucsess");
            }
            else
            {
                Console.WriteLine(">>>>>>>>>>>>>>>>>>>");
            }


        }
        static void Test_delecte(int ID)
        {
           if (busines. Dleecte_Contact(ID))
            {
                Console.WriteLine("GGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGGG))))))))))))))))))");
            }
           else
            {
                Console.WriteLine("HBBH");
            }
        }

       static void TestGetAllData()
        {
            DataTable DD = busines.GetAll();
            if (DD != null)
            {

                foreach (DataRow FF in DD.Rows)// htis is show data row by row 
                {

                 Console.WriteLine ( $"{FF ["ContactID"]} { FF["FirstName"]} {FF["LastName"]}");
                 

                }

            }
        }
        static void Check(int Id)
        {


            if (busines. IS_Found(Id))
            {
                Console.WriteLine("lllllllllllll");
            }
            else
            {
                Console.WriteLine("df");
            }
        }
        static void test_Find_Name(string name   )
        {

            Countries NewCountry = Countries.FindbyName(name);

           if (NewCountry != null) 
            {
                Console.WriteLine($"Name:{NewCountry.Countre_Name} ID {NewCountry.ID_Countre}");
            }
            else
            {

                Console.WriteLine("Error!");
            }

        }

        static void TestFindID(int Id)
        {
            Countries NewCountry = Countries.FindbyID(Id);

            if (NewCountry != null)
            {
                Console.WriteLine($"Name:{NewCountry.Countre_Name} ID {NewCountry.ID_Countre}");
            }
            else
            {

                Console.WriteLine("Error!");
            }
        }

        static void tetsdelete(int ID)
        {

            if(Countries.Delete_Country(ID))
            {
                Console.WriteLine("Done");
            }
            else
            {
                Console.WriteLine("ERROR:");
            }


        }
       static void testExist(int ID )
        {
            if(Countries. Check_ExistbyID(ID))
            {
                Console.WriteLine("Done");
            }
            else
            {
                Console.WriteLine("ERRRRRRRP");
            }
        }
        static void TestAdd(string Name)
        {

            Countries NewAdd = new Countries();
            NewAdd.Countre_Name = Name;
          if(  NewAdd.Save())
            {
                Console.WriteLine("Done");
            }
          else
            {
                Console.WriteLine("RRR");
            }
        }
        static void FindBYID(int ID)
        {
            Countries Find = Countries.FindbyID(ID);
            if (Find != null)
            {
                Console.WriteLine(Find.ID_Countre);
                Console.WriteLine(Find.Countre_Name);
            }
            else
            {
                Console.WriteLine("ERRRRR");
            }

        }
        static void Updatein(string Name)
        {

            Countries NewUpdate =  Countries.FindbyName(Name);

            if (NewUpdate != null)
            {
                NewUpdate.Countre_Name = "JKJ";
                if(NewUpdate.Save())
                {
                    Console.WriteLine("orrect<><><><>");
                }
            }
            else
            {
                Console.WriteLine("ddddddd");
            }

        }
        static void TEstAll ( )
        {
            ///Countries All = new Countries();
             DataTable AllT = Countries.GetAllData();
            if (AllT != null)
            {
                foreach (DataRow RO in AllT.Rows)
                {

                    Console.WriteLine($"{RO["CountryID"]} {RO["CountryName"]}");

                }
            }

        }


        static void Main(string[] args)
        {

           // test_Find_Name("Egypt");
            tetsdelete(1);
           // testExist(6);
          //  TestAdd("Nusland");
          //  FindBYID(7);
         //   Updatein("Nusland");
         //   TEstAll();

            // TestFindID(1);
            //  testAdd();

            //Test_Find(2);

            //  Test_UPdate(1);

            //Test_delecte(1);

            //  TestGetAllData();
            // Check(6); 
//        Name: Egypt ID 6
//ERROR:
//            Done
//            RRR
//ERRRRR
//ddddddd
//1 United States
//2 United Kingdom
//3 Canada
//4 Australia
//5 Germany
//6 Egypt


        }
    }
}
