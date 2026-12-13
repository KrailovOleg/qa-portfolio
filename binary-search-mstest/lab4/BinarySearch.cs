using System;

namespace lab4
{
    public class BinarySearch
    {
        public static int Search(int[] M, int Key, out int iterations)
        {
           if (M == null)
                throw new ArgumentNullException(nameof(M), "Массив не может быть null");

           if (M.Length == 0)
                throw new ArgumentException("Массив не может быть пустым", nameof(M));

            // для того,чтобы массив должен был отсортирован перед поиском
            Array.Sort(M);

            int left = 0;
            int right = M.Length - 1;
            iterations = 0;

            while (left <= right)
            {
                iterations++;
                int mid = left + (right - left) / 2;

                if (M[mid] == Key)
                {
                   return mid;
                }
                else if (M[mid] < Key)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return -1;
        }

        public static int Search(int[] m, int key)
        {
            return Search(m, key, out _);
        }
    }
}