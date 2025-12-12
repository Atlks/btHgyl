 public class Transactions
    {
        public static async Task<string> BroadcastTransactionAsync(object signedTransaction)
        {
            throw new NotImplementedException();
        }

        public static async Task<string?> CreateTransactionAsync(string v1, string v2, decimal v3, bool v4)
        {
                                 // 初始化 DI
        var services2 = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
        services2.AddTronNet(options =>
        {
            options.Network = TronNetwork.MainNet;  // 或 TronNetwork.Shasta
          //todo
          //  options.FullNode = "https://api.trongrid.io";
          //  options.SolidityNode = "https://api.trongrid.io";
          //  options.EventServer = "https://api.trongrid.io";
        });

        var provider3 = services2.BuildServiceProvider();

        var walletClient = provider3.GetRequiredService<IWalletClient>();

        // 发送 TRX 转账的 TronNet 版本
        string from = "TTTTTX8kc1f12HexiiEWabE8u5fjhC62TT";
        string to = "TTTC6FqoMWFwzk7mVrwwfBcUB1mDhYdTTT";

        // 金额：0.000001 TRX = 1 SUN
        long amountInSun = TronNetConvert.ToSun(0.000001M);

        // 创建交易
        TransactionExtention tx = await walletClient.CreateTransactionAsync(from, to, amountInSun);

        Console.WriteLine("Transaction Created:");
        Console.WriteLine(tx);


        }

        public static object SignTransaction(string v, string tronPrivateKey)
        {
            throw new NotImplementedException();
        }
    }