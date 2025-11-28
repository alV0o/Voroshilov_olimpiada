string[] inputs = Console.ReadLine().Split(' ');

double countFirst = Math.Ceiling(Convert.ToDouble(inputs[0]) / Convert.ToDouble(inputs[1]));
double countSecond = Math.Ceiling(Convert.ToDouble(inputs[0]) / Convert.ToDouble(inputs[3]));

if (countFirst > countSecond) Console.WriteLine(countFirst * Convert.ToInt32(inputs[2]));
else Console.WriteLine(countSecond * Convert.ToInt32(inputs[4]));