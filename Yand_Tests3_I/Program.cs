string InTxt = Console.ReadLine();
InTxt = InTxt.Trim();
InTxt = InTxt.Replace("  ", " ");
int[] NandK = Array.ConvertAll(InTxt.Split(' '), int.Parse);
int N=NandK[0];
int K=NandK[1];

InTxt = Console.ReadLine();
InTxt = InTxt.Trim();
InTxt = InTxt.Replace("  ", " ");
int[] Trees = Array.ConvertAll(InTxt.Split(' '), int.Parse);

Dictionary<int, int> Dict = new Dictionary<int, int>();

for(int i = 1; i < K+1;i++)
{
    Dict.Add(i, 0);
}

int counter = 0;

int pos1 = 1;
int pos2 = N;
int dist = pos2 - pos1;


int j = 0;
for (int i = 0; i < N; i++)
{
    Dict[Trees[i]]++;
    if (Dict[Trees[i]] == 1)
    {
        counter++;
        if (counter == NandK[1])
        {
            while (true)
            {
                Dict[Trees[j]]--;
                j++;
                if (Dict[Trees[j-1]] == 0)
                {
                    int newdist = (i - j) + 1;
                    if (newdist < dist)
                    {
                        pos1 = j;
                        pos2 = i+1;
                        dist = newdist;
                    }
                    counter--;

                    break;
                }


            }
        }
        if (dist == K-1)
        { 
            break;
        }
    }
}
Console.WriteLine(pos1+" "+pos2);