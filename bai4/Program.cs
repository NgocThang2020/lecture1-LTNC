using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bai4
{
    class BaseConverter
    {
        static void Main()
        {
            while (true)
            {
                Console.OutputEncoding = Encoding.UTF8;

                Console.WriteLine("Chọn hệ cơ số đầu vào:");
                Console.WriteLine("1. Nhị phân (2)");
                Console.WriteLine("2. Thập phân (10)");
                Console.WriteLine("3. Thập lục phân (16)");
                Console.Write("Lựa chọn của bạn: ");
                int inputChoice = int.Parse(Console.ReadLine());

                Console.WriteLine("Chọn hệ cơ số đầu ra:");
                Console.WriteLine("1. Nhị phân (2)");
                Console.WriteLine("2. Thập phân (10)");
                Console.WriteLine("3. Thập lục phân (16)");
                Console.Write("Lựa chọn của bạn: ");
                int outputChoice = int.Parse(Console.ReadLine());

                Console.Write("Nhập giá trị đầu vào: ");
                string inputValue = Console.ReadLine();

                try
                {
                    int inputBase = GetBase(inputChoice);
                    int decimalValue = Convert.ToInt32(inputValue, inputBase);
                    int outputBase = GetBase(outputChoice);
                    string outputValue = Convert.ToString(decimalValue, outputBase);
                    if (outputBase == 16)
                        outputValue = outputValue.ToUpper();

                    Console.WriteLine($"Kết quả: {outputValue}");
                }
                catch
                {
                    Console.WriteLine("Giá trị nhập không hợp lệ với hệ cơ số đã chọn!");
                }

                Console.Write("\nBạn có muốn tiếp tục không? (y/n): ");
                string cont = Console.ReadLine();
                if (cont.ToLower() != "y")
                    break;
            }
        }
        static int GetBase(int choice)
        {
            if (choice == 1) return 2;
            if (choice == 2) return 10;
            if (choice == 3) return 16;
            throw new Exception("Lựa chọn không hợp lệ!");
        }
    }
}
