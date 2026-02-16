

using Liberar;

string path = @"mytext.txt";

using (var writer =  new Writer(path))
{
    writer.Write("1");
}

using (var writer2 = new Writer(path))
{
    writer2.Write("2");
}

//var writer2 = new Writer(path);


