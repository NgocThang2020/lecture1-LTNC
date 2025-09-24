using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class ArrayProcessor
{
    private int[] array; // []: mảng 1 chiều; [,]: mảng 2 chiều

    public void Input()
    {
        Console.Write("Nhap so phan tu cua mang: ");
        int n = int.Parse(Console.ReadLine());
        array = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Nhap phan tu array[{i + 1}]: ");
            array[i] = int.Parse(Console.ReadLine());
        }
    }

    public void Display()
    {
        Console.WriteLine(string.Join(" ", array)); // Join: nối các phần tử thành chuỗi, cách bởi dấu cách
    }

    public void BubbleSort()
    // Duyệt phần tử từ đầu đến cuối mảng, so sánh 2 phần tử liền kề nhau,
    // đúng thì giữ nguyên, sai thì đổi chỗ và cứ thế lặp lại, hết vòng lại lặp lại từ đầu mảng
    {
        for (int i = 0; i < array.Length - 1; i++)
        {
            for (int j = 0; j < array.Length - i - 1; j++)
            {
                if (array[j] > array[j + 1])
                {
                    int temp = array[j];
                    array[j] = array[j + 1];
                    array[j + 1] = temp;
                }
            }
        }
    }

    public void QuickSort(int left, int right)
    // Chọn chốt (pivot) là phần tử ở giữa mảng, duyệt bên trái chốt tìm phần tử lớn hơn chốt,
    // duyệt bên phải chốt tìm phần tử nhỏ hơn chốt, đổi chỗ 2 phần tử đó,
    // lặp lại đến khi i >= j thì dừng và chọn chốt mới, chia mảng thành 2 nửa bên trái và bên phải chốt,
    // tiếp tục thực hiện tương tự với 2 nửa mảng đó
    {
        int i = left, j = right;
        int chot = array[(left + right) / 2];

        while (i <= j)
        {
            while (array[i] < chot) i++;
            while (array[j] > chot) j--;
            if (i <= j)
            {
                int temp = array[i];
                array[i] = array[j];
                array[j] = temp;
                i++;
                j--;
            }
        }

        if (left < j) QuickSort(left, j);
        if (i < right) QuickSort(i, right);
    }

    public int LinearSearch(int key)
    // Tìm kiếm tuần tự, duyệt từng phần tử trong mảng để tìm phần tử cần tìm
    {
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] == key)
                return i; // Trả về chỉ số của phần tử tìm thấy
        }
        return -1; // Trả về -1 nếu không tìm thấy
    }

    public int BinarySearch(int key)
    {
        int left = 0;
        int right = array.Length - 1;
        while (left <= right)
        {
            int mid = left + (right - left) / 2;
            if (array[mid] == key)
                return mid; // Trả về chỉ số của phần tử tìm thấy
            else if (array[mid] < key)
                left = mid + 1; // Tìm kiếm bên phải
            else
                right = mid - 1; // Tìm kiếm bên trái
        }
        return -1; // Trả về -1 nếu không tìm thấy
    }

    public int Length() // Trả về độ dài của mảng
    // Những hàm gọi riêng mảng thì không cần truyền mảng vào
    {
        return array.Length;
    }
}


namespace bai2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayProcessor arr = new ArrayProcessor();
            arr.Input();
            Console.WriteLine("Mang ban dau la: ");
            arr.Display();

            arr.BubbleSort();
            Console.WriteLine("Mang sau khi sap xep noi bot la: ");
            arr.Display();

            arr.QuickSort(0, arr.Length() - 1); // Gọi hàm QuickSort với chỉ số đầu và cuối của mảng 
            Console.WriteLine("Mang sau khi sap xep nhanh la: ");
            arr.Display();

            Console.Write("Nhap phan tu can tim kiem: ");
            int key = int.Parse(Console.ReadLine());
            int linear = arr.LinearSearch(key);
            if (linear != -1)
            {
                Console.WriteLine($"Phan tu {key} duoc tim thay sau khi tim kiem tuan tu tai vi tri: {linear + 1}");
            }
            else
            {
                Console.WriteLine($"Khong tim thay phan tu {key} sau khi tim kiem tuan tu");
            }

            int binary = arr.BinarySearch(key);
            if (binary != -1)
            {
                Console.WriteLine($"Phan tu {key} duoc tim thay sau khi tim kiem nhi phan tai vi tri: {binary + 1}");
            }
            else
            {
                Console.WriteLine($"Khong tim thay phan tu {key} sau khi tim kiem nhi phan");
            }
        }
    }
}

