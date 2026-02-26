string paymentID = "12345";
string payeeName = "John Doe";
string paymentAmount = "$100.00";
int paymentCash = 20240615;

var formattedLine = paymentID.PadRight(10, '-');
formattedLine += payeeName.PadRight(20, '-');
formattedLine += paymentAmount.PadLeft(15, '-');

formattedLine += paymentCash.ToString().PadLeft(15, '-');

Console.WriteLine(formattedLine);