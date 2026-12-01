string key, alfa = "", fraInChi, fraCif;
int j = 0;
bool con = false;

Console.WriteLine("Inserire la chiave:");
key = Console.ReadLine().ToUpper();

for (int i = 0; i < key.Length; i++)
{
    while (j < alfa.Length && con != true && i != 0)
    {
        if (key[i] == alfa[j])
        {
            con = true;
        }
        j++;
    }

    if(con == false && key[i] > 64 && key[i] < 91)
    {
        alfa += key[i];
    }

    con = false;
    j = 0;
}

for(int k = 0; k < 26; k++)
{
    while (j < alfa.Length && con != true)
    {
        if (alfa[j] == (char)(k + 65))
        {
            con = true;
        }
        j++;
    }

    if (con == false)
    {
        alfa += (char)(k + 65);
    }

    con = false;
    j = 0;
}

Console.WriteLine(alfa);
