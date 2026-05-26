// List<decimal> preco = new List<decimal>();

// preco.Add(80);
// preco.Add(70);
// preco.Add(60);
// preco.Add(45);
// preco.Add(89);
// preco.Add(100);

// for (Int32 i = 0; i< preco.Count; i++)
// {
//     Console.WriteLine(" "+ preco[i]);    
// }
// Console.ReadLine();
// Console.WriteLine("New list");
// Console.ReadLine();
List<string> prod = new List<string>();

prod.Add("cadeira");
prod.Add("mesa");
prod.Add("faca");
prod.Add("prato");
prod.Add("sofa");
prod.Add("guarda-roupa");

for(int i = 0; i < prod.Count; i++)
{
    Console.WriteLine(" "+ prod[i]);
}
prod.Remove("Faca");

Console.ReadLine();
Console.WriteLine("New list");
Console.ReadLine();

for(int i = 0; i < prod.Count; i++)
{
    Console.WriteLine(" "+ prod[i]);
}