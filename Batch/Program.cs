using Batch.Common;

internal class Program
{
    private static void Main(string[] args)
    {
        string category = args[0];  //処理区分
        string start = args[1];  //開始年月
        string end = args[2];  //終了年月

        try
        {
            //店舗売上データ送信
            if (category == "1")
            {
                var sender = new SendSalesData();
                sender.Execute(start, end);

                Console.WriteLine("売上データの送信が完了しました。");
                Environment.Exit(0);
            }
            //店舗マスタ受信
            else if (category == "2")
            {
                var receiver = new ReceiveStoreMaster();
                receiver.Execute();

                Console.WriteLine("商品マスタの受信が完了しました。");
                Environment.Exit(0);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Environment.Exit(1);
        }
        
    }
}