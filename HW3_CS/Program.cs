using System;
using System.Data.SqlTypes;
using System.IO;
using System.Net;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace HW3_CS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1
            square(10, "*");
            Console.WriteLine();


            //2
            Console.WriteLine(palindrom(34443));
            Console.WriteLine();

            //3
            int[] original = { 1, 2, 6, -1, 88, 7, 6 };
            int[] filter = { 6, 88, 7 };
            int[] result = arrFilter(original, filter);
            Console.WriteLine("Оригинальный массив: " + string.Join(" ", original));
            Console.WriteLine("Массив для фильтрации: " + string.Join(" ", filter));
            Console.WriteLine("Результат: " + string.Join(" ", result));
            Console.WriteLine();


            //4
            WebSite site = new WebSite("гугл", "https://гугл.com", "поисковик", "122:274:756");
            //site.InputData();
            Console.WriteLine("\nВведенные данные:");
            site.Print();

            site.Name="Google";
            Console.WriteLine($"Обновленное название: {site.Name}");
            Console.WriteLine();


            //5
            Magazine magazine = new Magazine { Name = "VOGUE", FoundationYear = 2009, Description = "VOGUE MODEL JOURNAl", EMail = "vogue@gmail.com", Number = "+3909653543" };
            Console.WriteLine(magazine);
            Console.WriteLine();

            //6
            Store store = new Store("АТБ", "Героев Обороны, 52", "продуктовый магазин","+3809876543", "atb@gmail.com");
            store.Print();
            Console.WriteLine();

            //7
            Tank r1 = new Tank(100);
            Tank r2 = new Tank(200, "вода");
            Tank r3 = new Tank(50, "ртуть", true);

            r1.Print();
            r2.Print();
            r3.Print();

            Console.WriteLine("\nТест заполнения:");
            r1.Filling(30);
            r1.Empty(20);

            r1.Print();

        }

        //1
        public static void square(int width, string symbol)
        {
            for (int i = 0; i < width; i++)
            {
                for(int j = 0; j < width; j++)
                {
                    Console.Write("{0,-2}", symbol);
                }
                Console.WriteLine();
            }
        }

        //2
        public static bool palindrom(int number)
        {
            string reversed = new string(number.ToString().Reverse().ToArray());
            int result =int.Parse(reversed);
            if (number == result)
            {
                return true;
            }
            else
                return false;
        }

        //3
        public static int[] arrFilter(int[] original, int[]filter)
        {
            int count = 0;

            for (int i = 0; i < original.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < filter.Length; j++)
                {
                    if (original[i] == filter[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    count++;
                }
            }

            int[] result = new int[count];
            int index = 0;

            for (int i = 0; i < original.Length; i++)
            {
                bool found = false;

                for (int j = 0; j < filter.Length; j++)
                {
                    if (original[i] == filter[j])
                    {
                        found = true;
                        break;
                    }
                }
                if (!found)
                {
                    result[index] = original[i];
                    index++;
                }
            }
            original = result;
            return original;
        }
    }


    //4
    class WebSite
    {
        string _name;
        string _path;
        string _description;
        string _ipAddress;

        public WebSite() { }

        public WebSite(string name,
        string path,
        string description,
        string ipAdress)
        {
            _name = name;
            _path = path;   
            _description = description;
            _ipAddress = ipAdress;
        }

        public void InputData()
        {
            Console.Write("Введите название сайта: ");
            _name = Console.ReadLine();
            Console.Write("Введите путь до сайта: ");
            _path = Console.ReadLine();
            Console.Write("Введите описание сайта: ");
            _description = Console.ReadLine();
            Console.Write("Введите IP-Адрес сайта: ");
            _ipAddress = Console.ReadLine();
        }

        public string Name { get; set; }
        public string Path { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }

        public override string ToString()
        {
            return $"Название: {Name}, Путь: {Path}\nОписание: {Description}, Ip-Адрес: {IpAddress}";
        }

        public void Print()
        {
            Console.WriteLine($"Название: {_name}, Путь: {_path}\nОписание: {_description}, Ip-Адрес: {_ipAddress}");
        }

        
    }


    //5
    class Magazine
    {
        string _name;
        int _foundationYear;
        string _description;
        string _number;
        string _eMail;

        public Magazine() { }

        public Magazine(string name,
        int foundationYear,
        string description,
        string number,
        string email)
        {
            _name = name;
            _foundationYear = foundationYear;
            _description = description;
            _number = number;
            _eMail = email;

        }

        public void InputData()
        {
            Console.Write("Введите название журнала: ");
            _name = Console.ReadLine();
            Console.Write("Введите год основания журнала: ");
            _foundationYear = int.Parse(Console.ReadLine());
            Console.Write("Введите описание журнала: ");
            _description = Console.ReadLine();
            Console.Write("Введите контактный номер телефона журнала: ");
            _number = Console.ReadLine();
            Console.Write("Введите контактный email журнала: ");
            _eMail = Console.ReadLine();
        }

        public string Name { get; set; }
        public int FoundationYear { get; set; }
        public string Description { get; set; }
        public string Number { get; set; }
        public string EMail { get; set; }

        public override string ToString()
        {
            return $"Название: {Name}, Год основания: {FoundationYear},\nОписание: {Description}, Номер телефона: {Number}, E-Mail: {EMail}";
        }
        public void Print()
        {
            Console.WriteLine($"Название: {_name}, Год основания: {_foundationYear},\nОписание: {_description}, Номер телефона: {_number}, E-Mail: {_eMail}");
        }

    }


    //6
    class Store
    {
        string _name;
        string _address;
        string _description;
        string _number;
        string _eMail;

        public Store() {}

        public Store(string name,
        string address,
        string description,
        string number,
        string email)
        {
            _name = name;
            _address = address;
            _description = description;
            _number = number;
            _eMail = email;

        }

        public void InputData()
        {
            Console.Write("Введите название магазина: ");
            _name = Console.ReadLine();
            Console.Write("Введите адрес магазина: ");
            _address = Console.ReadLine();
            Console.Write("Введите описание профиля магазина: ");
            _description = Console.ReadLine();
            Console.Write("Введите контактный номер телефона магазина: ");
            _number = Console.ReadLine();
            Console.Write("Введите контактный email магазина: ");
            _eMail = Console.ReadLine();
        }

        public string Name { get; set; }
        public string Address { get; set; }
        public string Description { get; set; }
        public string Number { get; set; } 
        public string EMail { get; set; }

        public override string ToString()
        {
            return $"Название: {Name}, Адрес: {Address},\nОписание: {Description}, Номер телефона: {Number}, E-Mail: {EMail}";
        }
        public void Print()
        {
            Console.WriteLine($"Название: {_name}, Адрес: {_address},\nОписание: {_description}, Номер телефона: {_number}, E-Mail: {_eMail}");
        }

    }


    //7
    class Tank
    {
        double _volume;
        string _material;
        double _currentLevel;
        public Tank() { }
        public Tank(double volume)
        {
            _volume = volume;
            _material = "unknown";
            _currentLevel = 0;
        }
        public Tank(double volume, string material)
        {
            _volume = volume;
            _material = material;
            _currentLevel = 0;
        }

        public Tank(double volume, string material, bool isFull)
        {
            _volume = volume;
            _material = material;
            _currentLevel = isFull ? volume : 0;
        }

        public double Volume { get; set; }
        public string Material { get; set; }
        public double CurrentLevel { get; set; }

        public void Filling(double amount)
        {
            if (_currentLevel + amount > _volume)
            {
                Console.WriteLine($"Нельзя добавить {amount} л. Произодет переполнение!");
            }
            else
            {
                _currentLevel += amount;
                Console.WriteLine($"Добавлено {amount} л. Текущий уровень: {_currentLevel} л.");
            }
        }

        public void Empty(double amount)
        {
            if (_currentLevel - amount < 0)
            {
                Console.WriteLine($"Недостаточно материла для извлечения. Текущий уровень: {_currentLevel} л.");
            }
            else
            {
                _currentLevel -= amount;
                Console.WriteLine($"Вылито {amount} л. материала. Текущий уровень: {_currentLevel} л.");
            }
        }
        public override string ToString()
        {
            return $"Объем: {Volume} л., Материал: {Material}, Текущий уровень: {CurrentLevel} л.";
        }
        public void Print()
        {
            Console.WriteLine($"Объем: {_volume} л., Материал: {_material}, Текущий уровень: {_currentLevel} л.");
        }

    }
}

