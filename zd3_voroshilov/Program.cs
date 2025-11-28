int n = Convert.ToInt32(Console.ReadLine());

string[] menInput = Console.ReadLine().Split(' ');

int m = Convert.ToInt32(Console.ReadLine());

string[] womenInput = Console.ReadLine().Split(' ');

List<int> men = new List<int>();
List<int> women = new List<int>();

for(int i = 0; i < n; i++)
{
    men.Add(Convert.ToInt32(menInput[i]));
}

for (int i = 0; i < m; i++)
{
    women.Add(Convert.ToInt32(womenInput[i]));
}

men.Sort();
women.Sort();
men.Reverse();
women.Reverse();

int count = 0;
int indexMen = 0;
int indexWomen = 0;
while (indexMen < men.Count)
{
    while(indexWomen < women.Count)
    {
        if (men[indexMen] > women[indexWomen])
        {
            men.RemoveAt(indexMen);
            women.RemoveAt(indexWomen);
            count++;
            indexMen--;
            break;
        }
        else indexWomen++;
    }
    indexMen++;
    indexWomen = 0;
}

Console.WriteLine(count);

