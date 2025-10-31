using Extension;

int num1 = 5;
int num2 = 10;

Console.WriteLine(num1.isOdd());
Console.WriteLine(num2.isEven());

string text = "Hello123";
Console.WriteLine(text.HasDigit());

string password = "Qwerty12";
Console.WriteLine(password.ChechPassword());

string word = "sALaM";
Console.WriteLine(word.Capitalize());

string sentence = "Programmer";
Console.WriteLine(sentence.CustomSubstring(3));
Console.WriteLine(sentence.CustomSubstring(2, 4));

string text2 = "Hello World";
Console.WriteLine(text2.CustomContains("World"));
Console.WriteLine(text2.CustomContains('o'));
