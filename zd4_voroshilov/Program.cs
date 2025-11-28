string[] inputs = Console.ReadLine().Split(' ');

int s = Convert.ToInt32(inputs[0]);
int n = Convert.ToInt32(inputs[1]);

int countRooms = 0;
List<int> rooms = new List<int>();

Dictionary<int, int> dopPatrons = new Dictionary<int, int>();

bool isCompleted = true;

for (int i = 0; i < n; i++)
{
    string[] room = Console.ReadLine().Split(' ');

    if (isCompleted == true)
    {
        if (s >= Convert.ToInt32(room[0]))
        {
            s -= Convert.ToInt32(room[0]);
        }
        else
        {
            isCompleted = false;

            int[] dopPatronsValues = dopPatrons.Values.ToArray();
            Array.Sort(dopPatronsValues);
            Array.Reverse(dopPatronsValues);

            for (int j = 0; j < dopPatrons.Count; j++)
            {
                countRooms++;
                s += dopPatronsValues[j];

                foreach (var dp in dopPatrons)
                {
                    if (dopPatronsValues[j] == dp.Value)
                    {
                        rooms.Add(dp.Key);
                        break;
                    }
                }

                dopPatrons[rooms[rooms.Count - 1]] = 0;

                if (s >= Convert.ToInt32(room[0]))
                {
                    s -= Convert.ToInt32(room[0]);
                    isCompleted = true;
                    break;
                }
            }
        }
    }
    dopPatrons.Add(i+1,Convert.ToInt32(room[1]));
}

if (!isCompleted) Console.WriteLine(-1);
else
{
    Console.WriteLine(countRooms);

    foreach(var room in rooms)
    {
        Console.Write(room + " ");
    }
}
