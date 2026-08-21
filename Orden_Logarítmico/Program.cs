internal class Program
{
    private static void Main(string[] args)
    {
        int[] numbers =
        {
            3, 7, 12, 18, 21, 25, 31, 36, 40, 44,
            49, 53, 58, 61, 67, 72, 78, 81, 85, 90,
            96, 101, 107, 112, 118, 123, 129, 134, 140, 145,
            151, 156, 162, 168, 173, 179, 184, 190, 195, 201,
            207, 212, 218, 223, 229, 235, 240, 246, 251, 257,
            263, 268, 274, 279, 285, 291, 296, 302, 307, 313,
            319, 324, 330, 335, 341, 347, 352, 358, 363, 369,
            375, 380, 386, 391, 397, 403, 408, 414, 419, 425,
            431, 436, 442, 447, 453, 459, 464, 470, 475, 481,
            487, 492, 498, 503, 509, 515, 520, 526, 531, 537
        };

        BinarySearch(numbers, 520);
    }

    private static void BinarySearch(int[] arr, int target)
    {
        int loops = 1;
        bool found = false;

        int middle = 0;
        int firstIndex = 0;
        int lastIndex = arr.Length - 1;

        while (!found)
        {
            middle = ((lastIndex - firstIndex) / 2) + firstIndex;

            if (arr[middle] == target)
            {
                Console.WriteLine($"Encontré el {arr[middle]} en el índice {middle} en la vuelta #{loops}.");
                found = true;
            }

            if (target < arr[middle])
                lastIndex = middle;
            else
                firstIndex = middle + 1;

            if (lastIndex < firstIndex)
            {
                Console.WriteLine("No se encuentra en la lista.");
                break;
            }

            loops++;
        }
    }
}