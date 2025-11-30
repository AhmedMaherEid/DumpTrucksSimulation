internal class Program
{
    public static int[] NextEvent(List<int[]> list)
    {

        int[] min = list[0];
        for (int i = 0; i < list.Count; i++)
        {
            int[] temp = list[i];
            if (min[1] > temp[1])
            {
                min = temp;
            }
        }
        list.Remove(min);
        return min;
    }

    static void Main(string[] args)
    {
        Console.Write("Enter number of trucks: ");
        int trucks = int.Parse(Console.ReadLine());
        Console.Write("Enter the truck capacity: ");
        int truckCapacity = int.Parse(Console.ReadLine());
        Console.Write("Enter number of loaders: ");
        int loaders = int.Parse(Console.ReadLine());
        Console.Write("Enter number of scalers: ");
        int scalres = int.Parse(Console.ReadLine());
        Console.Write("Enter sand amount: ");
        int sandAmount = int.Parse(Console.ReadLine());
        Console.WriteLine("===============================================");
        Console.Write("Enter truck cost/work day: ");
        int truckUnitCost = int.Parse(Console.ReadLine());
        Console.Write("Enter loader cost/work day: ");
        int loaderUnitCost = int.Parse(Console.ReadLine());
        Console.Write("Enter scaler cost/work day: ");
        int scalerUnitCost = int.Parse(Console.ReadLine());
        Console.Write("Enter duration (days): ");
        int duration = int.Parse(Console.ReadLine());
        Console.Write("Enter fine/day: ");
        int finePerDay = int.Parse(Console.ReadLine());

        int loadingQueue = trucks;
        int clock = 0;
        int scalingQueue = 0;
        int busyLoaders = 0;
        int busyScalers = 0;
        int travellingTrucks = 0;
        const double minToDays = 480;
        int Days = 0;
        int totalFine = 0;


        Random random = new Random();
        int rand;

        List<int[]> Events = new List<int[]>();

        while (busyLoaders < loaders && sandAmount > 0 && loadingQueue > 0)
        {
            loadingQueue--;
            busyLoaders++;
            sandAmount -= truckCapacity;

            rand = random.Next(1, 11);
            if (rand >= 1 && rand <= 3) Events.Add(new int[] { 1, 5 + clock });
            else if (rand >= 4 && rand <= 8) Events.Add(new int[] { 1, 10 + clock });
            else Events.Add(new int[] { 1, 15 + clock });
        }


        while (loadingQueue < trucks)
        {

            while (busyScalers < scalres && scalingQueue > 0)
            {
                busyScalers++;
                scalingQueue--;
                rand = random.Next(1, 11);

                if (rand >= 1 && rand <= 7) Events.Add(new int[] { 2, 12 + clock });
                else Events.Add(new int[] { 2, 16 + clock });
            }

            int[] minTimeEvent = NextEvent(Events);
            clock = minTimeEvent[1];

            switch (minTimeEvent[0])
            {
                case 1:
                    busyLoaders--;
                    if (busyScalers == scalres) scalingQueue++;
                    else
                    {
                        busyScalers++;
                        rand = random.Next(1, 11);
                        if (rand >= 1 && rand <= 7) Events.Add(new int[] { 2, 12 + clock });
                        else Events.Add(new int[] { 2, 16 + clock });
                    }
                    break;
                case 2:
                    busyScalers--;
                    travellingTrucks++;
                    rand = random.Next(1, 11);
                    if (rand >= 1 && rand <= 4) Events.Add(new int[] { 3, 40 + clock });
                    else if (rand >= 5 && rand <= 7) Events.Add(new int[] { 3, 60 + clock });
                    else if (rand >= 8 && rand <= 9) Events.Add(new int[] { 3, 80 + clock });
                    else Events.Add(new int[] { 3, 100 + clock });
                    break;
                case 3:
                    travellingTrucks--;
                    if (busyLoaders == loaders || sandAmount <= 0) loadingQueue++;
                    else
                    {
                        busyLoaders++;
                        sandAmount -= truckCapacity;
                        rand = random.Next(1, 11);
                        if (rand >= 1 && rand <= 3) Events.Add(new int[] { 1, 5 + clock });
                        else if (rand >= 4 && rand <= 8) Events.Add(new int[] { 1, 10 + clock });
                        else Events.Add(new int[] { 1, 15 + clock });
                    }
                    break;
            }

            Console.WriteLine($"Clock: {clock}\n" +
                              $"Loading Queue: {loadingQueue}\n" +
                              $"Busy Loaders: {busyLoaders}\n" +
                              $"Scaling Queue: {scalingQueue}\n" +
                              $"Busy Scalers: {busyScalers}\n" +
                              $"Travelling Trucks: {travellingTrucks}\n" +
                              $"Remainig Sand: {sandAmount}\n");
            Console.WriteLine("===========================================\n");
        }

        Days = (int)Math.Ceiling(clock / minToDays);
        if (Days > duration) { totalFine = (Days - duration) * finePerDay; }

        Console.WriteLine($"Total time: {Days} days\n" +
                          $"Total cost of Truck: {Days * truckUnitCost}\n" +
                          $"Total cost for loaders: {Days * loaderUnitCost}\n" +
                          $"Total cost for scalers: {Days * scalerUnitCost}\n" +
                          $"Total fine: {totalFine}\n" +
                          $"Total cost: {Days * (truckUnitCost + loaderUnitCost + scalerUnitCost) + totalFine}\n");
    }
}