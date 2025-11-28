string[] inputs = new string[3];

for(int i = 0; i < 3; i++)
{
    inputs[i] = Console.ReadLine();
}

string output = "";
for(int i = 0; i < inputs[0].Length; i++)
{
    if (inputs[0][i] >= inputs[1][i] && inputs[0][i] >= inputs[2][i]) output += inputs[0][i];
    else if (inputs[1][i] >= inputs[0][i] && inputs[1][i] >= inputs[2][i]) output += inputs[1][i];
    else output += inputs[2][i];
}

Console.WriteLine(output);