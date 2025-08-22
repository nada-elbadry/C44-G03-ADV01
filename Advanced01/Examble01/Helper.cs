using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced01.Examble01
{
    internal static class Helper<T> where T : IEquatable<T>, IComparable<T>
    {
        public static void BubbleSort(T[] Arr)
        {
            if (Arr is not null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                    {
                        if (Arr[j].CompareTo(Arr[j + 1]) > 0) // +ve Caller > obj
                            Helper<T>.Swap(ref Arr[j], ref Arr[j + 1]);
                    }
                }
            }
        }
        public static void BubbleSort(T[] Arr, IComparer<T> comparer)
        {
            if (Arr is not null)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    for (int j = 0; j < Arr.Length - 1 - i; j++)
                    {
                        if (comparer.Compare(Arr[j], Arr[j + 1]) > 0)
                            Helper<T>.Swap(ref Arr[j], ref Arr[j + 1]);
                    }
                }
            }
        }
        public static int LinearSearch(T[] Arr, T value, IEqualityComparer<T> comparer)
        {
            if (Arr?.Length > 0 && value is not null)
                for (int i = 0; i < Arr.Length; i++)
                    if (comparer.Equals(Arr[i], value))
                        return i;
            return -1;
        }


        //public static int LinearSearch(T[] Arr, T value)
        //{
        //    if (Arr?.Length > 0 && value is not null)
        //    {
        //        for (int i = 0; i < Arr.Length; i++)
        //        {
        //            if (value.Equals(Arr[i]))
        //                return i;
        //        }
        //    }
        //    return -1;
        //}
       
        // Generic Method
        // As Generic Type <T> Is Defined ON Method Level
        // The compiler can automatically Detect the type of T based on the types of the passed Parameters

        public static void Swap(ref T X, ref T Y)
        {
            T temp = X;
            X = Y;
            Y = temp;
        }

        //public static void Swap(ref decimal X, ref decimal Y)
        //{
        //    decimal temp = X;
        //    X = Y;
        //    Y = temp;
        //}
        //public static void Swap(ref Point X, ref Point Y)
        //{
        //	Point temp = X;
        //	X = Y;
        //	Y = temp;
        //}

    }
}
